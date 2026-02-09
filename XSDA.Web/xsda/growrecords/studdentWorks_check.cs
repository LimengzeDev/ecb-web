using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace XSDA.Web.xsda.growrecords
{
	// Token: 0x0200002C RID: 44
	public class studdentWorks_check : AdminCommonJC
	{
		// Token: 0x0600012A RID: 298 RVA: 0x000130F8 File Offset: 0x000112F8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.IsPostBack)
			{
				return;
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.id = base.Request.QueryString["id"].ToString();
				this.Show(this.id);
				return;
			}
			throw new Exception("数据“id”为空");
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00013164 File Offset: 0x00011364
		protected void Show(string id)
		{
			this.btnSave.Visible = false;
			this.txtTeacherComment.Visible = false;
			this._modelStudentWorks = this._bllStudentWorks.GetModel(new Guid(id));
			if (this._modelStudentWorks != null)
			{
				this.lblStudentName.Text = this._modelStudentWorks.StudentName.ToString();
				this.lblWorkName.Text = this._modelStudentWorks.WorkName.ToString();
				this.lblDescription.Text = this._modelStudentWorks.Description.ToString();
				this.lblTeacherComment.Text = this._modelStudentWorks.TeacherComment;
				StringBuilder stringBuilder = new StringBuilder("[");
				DataTable dataTable = this._bllGrow.GetList("RelationId='" + id + "'", "FileName,FilePath").Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append(string.Concat(new object[]
					{
						"{\"Name\":\"",
						dataRow["FileName"],
						"\",\"Path\":\"",
						dataRow["FilePath"],
						"\"},"
					}));
				}
				if (dataTable.Rows.Count > 0)
				{
					stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
				}
				stringBuilder.Append("]");
				base.ClientScript.RegisterStartupScript(base.GetType(), "uploadFile_List", "<script>$.uploadFile_List=JSON.parse('" + stringBuilder.ToString() + "');</script>");
			}
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00013340 File Offset: 0x00011540
		protected void btnSave_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0400023E RID: 574
		private XSDA.BLL.DA_XS_StudentWorks _bllStudentWorks = new XSDA.BLL.DA_XS_StudentWorks();

		// Token: 0x0400023F RID: 575
		private XSDA.Model.DA_XS_StudentWorks _modelStudentWorks = new XSDA.Model.DA_XS_StudentWorks();

		// Token: 0x04000240 RID: 576
		private YunEdu.BLL.UserInfos _bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000241 RID: 577
		private YunEdu.Model.UserInfos _modelUserInfos = new YunEdu.Model.UserInfos();

		// Token: 0x04000242 RID: 578
		private YunEdu.BLL.JC_ClassInfos _bllClassInfo = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000243 RID: 579
		private YunEdu.Model.JC_ClassInfos _modelClassInfos = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x04000244 RID: 580
		private XSDA.BLL.DA_XS_GrowAttachment _bllGrow = new XSDA.BLL.DA_XS_GrowAttachment();

		// Token: 0x04000245 RID: 581
		private XSDA.Model.DA_XS_GrowAttachment _modelGrow = new XSDA.Model.DA_XS_GrowAttachment();

		// Token: 0x04000246 RID: 582
		private string id = string.Empty;

		// Token: 0x04000247 RID: 583
		protected HtmlForm form1;

		// Token: 0x04000248 RID: 584
		protected Label lblStudentName;

		// Token: 0x04000249 RID: 585
		protected Label lblWorkName;

		// Token: 0x0400024A RID: 586
		protected Label lblDescription;

		// Token: 0x0400024B RID: 587
		protected HtmlTableRow teacherComment;

		// Token: 0x0400024C RID: 588
		protected TextBox txtTeacherComment;

		// Token: 0x0400024D RID: 589
		protected Label lblTeacherComment;

		// Token: 0x0400024E RID: 590
		protected Button btnSave;

		// Token: 0x0400024F RID: 591
		protected HiddenField hidCheckUserInfo;

		// Token: 0x04000250 RID: 592
		protected HiddenField hidUserLevel;

		// Token: 0x04000251 RID: 593
		protected HiddenField hidFilePath;

		// Token: 0x04000252 RID: 594
		protected HiddenField hidFileName;
	}
}
