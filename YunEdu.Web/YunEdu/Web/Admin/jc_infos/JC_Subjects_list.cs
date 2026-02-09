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

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000195 RID: 405
	public class JC_Subjects_list : AdminCommonJC
	{
		// Token: 0x06000B9C RID: 2972 RVA: 0x000FE0EC File Offset: 0x000FC2EC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				try
				{
					this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
					this.Area_Class1.UserName = base.UserName;
					this.Area_Class1.UserId = base.UserId;
					this.Area_Class1.RoleLevel = base.RoleLevel;
					if (!string.IsNullOrEmpty(base.Request.QueryString["gradeId"]))
					{
						this.Area_Class1.GradeId = base.Request.QueryString["gradeId"];
					}
					if (!string.IsNullOrEmpty(base.Request.QueryString["classId"]))
					{
						this.Area_Class1.ClassId = base.Request.QueryString["classId"];
					}
					this.BindData();
				}
				catch (Exception)
				{
					this.lblMessage.Text = "未找到信息,请前往班级管理添加任课老师、班主任！";
				}
			}
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x000FE1F0 File Offset: 0x000FC3F0
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x000FE1FC File Offset: 0x000FC3FC
		private void BindData()
		{
			new YunEdu.BLL.JC_StudentInfos();
			new YunEdu.BLL.JC_FamilyInfos();
			string text = string.Empty;
			text = this.Area_Class1.ClassId;
			this.rptTeachers.Visible = false;
			this.lblMessage.Visible = false;
			if (string.IsNullOrEmpty(text))
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择班级')");
				return;
			}
			DataSet model = GetRecordByPageOrder.GetModel("JC_Subjects a inner join site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue inner join UserInfos c on a.TeacherNo=c.UserNo", "a.SubjectCode,b.DictText SubjectName,c.TName,a.TeacherNo,c.UserPhoto,c.UserID", string.Format("a.ClassID='{0}' and StatusCode=1", text), null);
			DataSet model2 = GetRecordByPageOrder.GetModel("JC_ClassInfos a INNER JOIN UserInfos b ON a.TeacherNo=b.UserNo", "'' SubjectCode,'班主任' SubjectName,b.TName,a.TeacherNo,b.UserPhoto,b.UserID", string.Format("a.ID='{0}'", text), null);
			if (model == null || model.Tables.Count <= 0 || model.Tables[0].Rows.Count <= 0)
			{
				this.lblMessage.Text = "未找到信息,请前往班级管理添加任课老师、班主任！";
				this.lblMessage.Visible = true;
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
				this.rptTeachers.DataSource = model;
				this.rptTeachers.DataBind();
				this.rptTeachers.Visible = true;
			}
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x000FE47C File Offset: 0x000FC67C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x04001888 RID: 6280
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001889 RID: 6281
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400188A RID: 6282
		protected HtmlForm form1;

		// Token: 0x0400188B RID: 6283
		protected Panel pnlButtons;

		// Token: 0x0400188C RID: 6284
		protected Area_Class Area_Class1;

		// Token: 0x0400188D RID: 6285
		protected TextBox txtAreaName;

		// Token: 0x0400188E RID: 6286
		protected Button btnSearch;

		// Token: 0x0400188F RID: 6287
		protected HtmlGenericControl empty_msg;

		// Token: 0x04001890 RID: 6288
		protected Repeater rptTeachers;

		// Token: 0x04001891 RID: 6289
		protected Panel PnlOrg;

		// Token: 0x04001892 RID: 6290
		protected Label lblMessage;
	}
}
