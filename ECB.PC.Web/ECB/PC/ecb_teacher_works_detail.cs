using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200006D RID: 109
	public class ecb_teacher_works_detail : AdminCommonJC
	{
		// Token: 0x060002AD RID: 685 RVA: 0x000327F0 File Offset: 0x000309F0
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["Id"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.Id);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.show();
			}
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00032858 File Offset: 0x00030A58
		private void show()
		{
			this.lblTeacher.Text = new aspnet_Users().GetCName(new Guid(base.UserId));
			this.model_teacher_works = this.bll_teacher_works.GetModel(this.Id);
			bool flag = this.model_teacher_works != null;
			if (flag)
			{
				this.lblUploadTime.Text = (string.Format("{0:yyyy-MM-dd }", this.model_teacher_works.UploadTime) ?? "");
				this.lblTitle.Text = this.model_teacher_works.Title;
				this.txtWorks.Text = this.model_teacher_works.WorksDesc;
				ECB.PC.BLL.ecb_teacher_works ecb_teacher_works = this.bll_teacher_works;
				string str = "Id='";
				Guid id = this.Id;
				DataTable dataTable = ecb_teacher_works.GetList(str + id.ToString() + "'").Tables[0];
				string[] array = new string[0];
				string[] array2 = new string[0];
				bool flag2 = dataTable != null && dataTable.Rows.Count > 0;
				if (flag2)
				{
					bool flag3 = dataTable.Rows[0]["UploadFilePath"].ToString() != "" && dataTable.Rows[0]["UploadFilePath"].ToString() != null;
					if (flag3)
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
						bool flag4 = array.Length != 0;
						if (flag4)
						{
							stringBuilder.Remove(stringBuilder.ToString().LastIndexOf(","), 1);
						}
						stringBuilder.Append("]");
						base.ClientScript.RegisterStartupScript(base.GetType(), "uploadFile_List", "<script>$.uploadFile_List=JSON.parse('" + stringBuilder.ToString() + "');</script>");
					}
				}
			}
		}

		// Token: 0x0400059D RID: 1437
		private ECB.PC.Model.ecb_teacher_works model_teacher_works = new ECB.PC.Model.ecb_teacher_works();

		// Token: 0x0400059E RID: 1438
		private ECB.PC.BLL.ecb_teacher_works bll_teacher_works = new ECB.PC.BLL.ecb_teacher_works();

		// Token: 0x0400059F RID: 1439
		private Guid Id = Guid.Empty;

		// Token: 0x040005A0 RID: 1440
		public string ImgName = "";

		// Token: 0x040005A1 RID: 1441
		protected HtmlForm form1;

		// Token: 0x040005A2 RID: 1442
		protected Label lblTeacher;

		// Token: 0x040005A3 RID: 1443
		protected Label lblTitle;

		// Token: 0x040005A4 RID: 1444
		protected Label lblUploadTime;

		// Token: 0x040005A5 RID: 1445
		protected HiddenField hidUploadFile;

		// Token: 0x040005A6 RID: 1446
		protected TextBox txtWorks;
	}
}
