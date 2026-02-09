using System;
using System.Data;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.SchoolQuery
{
	// Token: 0x02000012 RID: 18
	public class School_Subjects : AdminCommonJC
	{
		// Token: 0x06000068 RID: 104 RVA: 0x0000B2B4 File Offset: 0x000094B4
		protected void Page_Load(object sender, EventArgs e)
		{
			int columnID = 0;
			int.TryParse(base.Request.QueryString["id"], out columnID);
			this.modelArea = this.bllArea.GetModel(columnID);
			if (this.modelArea != null)
			{
				if (!base.IsPostBack)
				{
					this.Area_Class1.DefaultColumnPath = this.modelArea.ColumnPath;
					this.BindData();
				}
				return;
			}
			throw new Exception("参数错误！");
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000B33A File Offset: 0x0000953A
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000B348 File Offset: 0x00009548
		private void BindData()
		{
			string classId = this.Area_Class1.ClassId;
			if (string.IsNullOrEmpty(classId))
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择班级')");
			}
			else
			{
				DataSet model = GetRecordByPageOrder.GetModel("JC_Subjects a inner join site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue inner join UserInfos c on a.TeacherNo=c.UserNo", "a.SubjectCode,b.DictText SubjectName,c.TName,a.TeacherNo,c.UserPhoto,c.UserID", string.Format("a.ClassID='{0}' and StatusCode=1", classId), null);
				DataSet model2 = GetRecordByPageOrder.GetModel("JC_ClassInfos a INNER JOIN UserInfos b ON a.TeacherNo=b.UserNo", "'' SubjectCode,'班主任' SubjectName,b.TName,a.TeacherNo,b.UserPhoto,b.UserID", string.Format("a.ID='{0}'", classId), null);
				if (model.Tables.Count <= 0 || model.Tables[0].Rows.Count <= 0)
				{
					this.lblMessage.Text = "未找到信息,请前往班级管理添加任课老师、班主任！";
				}
				else
				{
					if (model2 != null && model2.Tables.Count > 0 && model2.Tables[0].Rows.Count > 0)
					{
						DataRow dataRow = model.Tables[0].NewRow();
						dataRow.ItemArray = model2.Tables[0].Rows[0].ItemArray;
						model.Tables[0].Rows.InsertAt(dataRow, 0);
					}
					this.lblMessage.Text = "";
				}
				if (model != null && model.Tables.Count > 0 && model.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in model.Tables[0].Rows)
					{
						DataRow dataRow2 = (DataRow)obj;
						if (dataRow2["UserPhoto"] == null || string.IsNullOrEmpty(dataRow2["UserPhoto"].ToString()))
						{
							dataRow2["UserPhoto"] = "/Images/photo_default.gif";
						}
						else if (!File.Exists(base.Server.MapPath(dataRow2["UserPhoto"].ToString())))
						{
							dataRow2["UserPhoto"] = "/Images/photo_default.gif";
						}
					}
				}
				this.rptTeachers.DataSource = model;
				this.rptTeachers.DataBind();
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000B5E8 File Offset: 0x000097E8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x04000093 RID: 147
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000094 RID: 148
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000095 RID: 149
		protected HtmlForm form1;

		// Token: 0x04000096 RID: 150
		protected Panel pnlButtons;

		// Token: 0x04000097 RID: 151
		protected Area_Class Area_Class1;

		// Token: 0x04000098 RID: 152
		protected Button btnSearch;

		// Token: 0x04000099 RID: 153
		protected HtmlGenericControl empty_msg;

		// Token: 0x0400009A RID: 154
		protected Repeater rptTeachers;

		// Token: 0x0400009B RID: 155
		protected Panel PnlOrg;

		// Token: 0x0400009C RID: 156
		protected Label lblMessage;
	}
}
