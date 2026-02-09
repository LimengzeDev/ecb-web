using System;
using System.Data;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace DataAnalysis.Web.Analysis.StudentQuery
{
	// Token: 0x02000026 RID: 38
	public class Student_TeacherList : AdminCommonJC
	{
		// Token: 0x060000CD RID: 205 RVA: 0x0000FBFC File Offset: 0x0000DDFC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				string text = base.Request.QueryString["id"];
				if (string.IsNullOrEmpty(text))
				{
					throw new Exception("参数错误!");
				}
				this.BindData(new Guid(text));
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000FC52 File Offset: 0x0000DE52
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000FC60 File Offset: 0x0000DE60
		private void BindData(Guid studentId)
		{
			YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
			YunEdu.Model.JC_StudentInfos model = jc_StudentInfos.GetModel(studentId);
			if (model != null)
			{
				DataSet model2 = GetRecordByPageOrder.GetModel("JC_Subjects a inner join site_Dictionary b on b.DictTypeId=28 and a.SubjectCode=b.DictValue inner join UserInfos c on a.TeacherNo=c.UserNo", "a.SubjectCode,b.DictText SubjectName,c.TName,a.TeacherNo,c.UserPhoto,c.UserID", string.Format("a.ClassID='{0}' and StatusCode=1", model.ClassID), null);
				DataSet model3 = GetRecordByPageOrder.GetModel("JC_ClassInfos a INNER JOIN UserInfos b ON a.TeacherNo=b.UserNo", "'' SubjectCode,'班主任' SubjectName,b.TName,a.TeacherNo,b.UserPhoto,b.UserID", string.Format("a.ID='{0}'", model.ClassID), null);
				if (model2.Tables.Count <= 0 || model2.Tables[0].Rows.Count <= 0)
				{
					this.lblMessage.Text = "未找到信息,请前往班级管理添加任课老师、班主任！";
				}
				else
				{
					if (model3 != null && model3.Tables.Count > 0 && model3.Tables[0].Rows.Count > 0)
					{
						DataRow dataRow = model2.Tables[0].NewRow();
						dataRow.ItemArray = model3.Tables[0].Rows[0].ItemArray;
						model2.Tables[0].Rows.InsertAt(dataRow, 0);
					}
					this.lblMessage.Text = "";
				}
				if (model2 != null && model2.Tables.Count > 0 && model2.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in model2.Tables[0].Rows)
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
				this.rptTeachers.DataSource = model2;
				this.rptTeachers.DataBind();
			}
		}

		// Token: 0x040001A8 RID: 424
		protected HtmlForm form1;

		// Token: 0x040001A9 RID: 425
		protected HtmlGenericControl empty_msg;

		// Token: 0x040001AA RID: 426
		protected Repeater rptTeachers;

		// Token: 0x040001AB RID: 427
		protected Panel PnlOrg;

		// Token: 0x040001AC RID: 428
		protected Label lblMessage;
	}
}
