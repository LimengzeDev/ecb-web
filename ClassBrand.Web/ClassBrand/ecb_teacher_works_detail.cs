using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using YunEdu.Authority;
using YunEdu.BLL;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000023 RID: 35
	public class ecb_teacher_works_detail : AdminCommonJC
	{
		// Token: 0x060000E1 RID: 225 RVA: 0x0000CEAC File Offset: 0x0000B0AC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.Id);
			}
			if (!base.IsPostBack)
			{
				this.show();
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000CF0C File Offset: 0x0000B10C
		private void show()
		{
			this.lblTeacher.Text = new aspnet_Users().GetCName(new Guid(base.UserId));
			this.model_teacher_works = this.bll_teacher_works.GetModel(this.Id);
			if (this.model_teacher_works != null)
			{
				this.lblUploadTime.Text = (string.Format("{0:yyyy-MM-dd }", this.model_teacher_works.UploadTime) ?? "");
				this.lblTitle.Text = this.model_teacher_works.Title;
				this.txtWorks.Text = this.model_teacher_works.WorksDesc;
				DataTable dataTable = this.bll_teacher_works.GetList("Id='" + this.Id + "'").Tables[0];
				string[] array = new string[0];
				string[] array2 = new string[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					if (dataTable.Rows[0]["UploadFilePath"].ToString() != "" && dataTable.Rows[0]["UploadFilePath"].ToString() != null)
					{
						string text = dataTable.Rows[0]["UploadFilePath"].ToString();
						text = text.Substring(0, text.Length - 1);
						array = text.Split(new char[]
						{
							'|'
						});
						string text2 = dataTable.Rows[0]["UploadFileName"].ToString();
						text2 = text2.Substring(0, text2.Length - 1);
						array2 = text2.Split(new char[]
						{
							'|'
						});
						StringBuilder stringBuilder = new StringBuilder("[");
						for (int i = 0; i < array.Length; i++)
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"{\"Path\":\"",
								array[i],
								"\",\"Name\":\"",
								array2[i],
								"\"},"
							}));
							this.ImgName = this.ImgName + array2[i].ToString() + "|";
						}
						if (array.Length > 0)
						{
							stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
						}
						stringBuilder.Append("]");
						base.ClientScript.RegisterStartupScript(base.GetType(), "uploadFile_List", "<script>$.uploadFile_List=JSON.parse('" + stringBuilder.ToString() + "');</script>");
					}
				}
			}
		}

		// Token: 0x0400018B RID: 395
		private ClassBrand.Model.ecb_teacher_works model_teacher_works = new ClassBrand.Model.ecb_teacher_works();

		// Token: 0x0400018C RID: 396
		private ClassBrand.BLL.ecb_teacher_works bll_teacher_works = new ClassBrand.BLL.ecb_teacher_works();

		// Token: 0x0400018D RID: 397
		private Guid Id = Guid.Empty;

		// Token: 0x0400018E RID: 398
		public string ImgName = "";

		// Token: 0x0400018F RID: 399
		protected HtmlForm form1;

		// Token: 0x04000190 RID: 400
		protected Label lblTeacher;

		// Token: 0x04000191 RID: 401
		protected Label lblTitle;

		// Token: 0x04000192 RID: 402
		protected Label lblUploadTime;

		// Token: 0x04000193 RID: 403
		protected HiddenField hidUploadFile;

		// Token: 0x04000194 RID: 404
		protected TextBox txtWorks;
	}
}
