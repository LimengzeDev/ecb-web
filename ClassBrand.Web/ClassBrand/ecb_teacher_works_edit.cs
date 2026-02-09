using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000024 RID: 36
	public class ecb_teacher_works_edit : AdminCommonJC
	{
		// Token: 0x060000E4 RID: 228 RVA: 0x0000D228 File Offset: 0x0000B428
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

		// Token: 0x060000E5 RID: 229 RVA: 0x0000D288 File Offset: 0x0000B488
		private void show()
		{
			this.txtTeacher.Text = new aspnet_Users().GetCName(new Guid(base.UserId));
			this.model_teacher_works = this.bll_teacher_works.GetModel(this.Id);
			if (this.model_teacher_works != null)
			{
				this.txtDate.Text = (string.Format("{0:yyyy-MM-dd }", this.model_teacher_works.UploadTime) ?? "");
				this.txtTitle.Text = this.model_teacher_works.Title;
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

		// Token: 0x060000E6 RID: 230 RVA: 0x0000D56C File Offset: 0x0000B76C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string text = "";
			string text2 = "";
			if (this.Id != Guid.Empty)
			{
				this.model_teacher_works = this.bll_teacher_works.GetModel(this.Id);
				if (this.model_teacher_works != null)
				{
					this.model_teacher_works.Title = this.txtTitle.Text;
					this.model_teacher_works.UploadTime = new DateTime?(DateTime.Parse(this.txtDate.Text));
					this.model_teacher_works.WorksDesc = this.txtWorks.Text;
					List<WorksFileName> list = new JavaScriptSerializer().Deserialize<List<WorksFileName>>(this.hidUploadFile.Value);
					if (list.Count > 0)
					{
						foreach (WorksFileName worksFileName in list)
						{
							text = text + worksFileName.Path + "|";
							text2 = text2 + worksFileName.Name + "|";
						}
						this.model_teacher_works.UploadFilePath = text;
						this.model_teacher_works.UploadFileName = text2;
					}
					else
					{
						this.model_teacher_works.UploadFilePath = "";
						this.model_teacher_works.UploadFileName = "";
					}
					if (this.bll_teacher_works.Update(this.model_teacher_works))
					{
						MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
					}
				}
			}
			else
			{
				this.model_teacher_works = new ClassBrand.Model.ecb_teacher_works();
				this.model_teacher_works.Id = Guid.NewGuid();
				this.model_teacher_works.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_teacher_works.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_teacher_works.UserId = Guid.Parse(base.UserId);
				this.model_teacher_works.Title = this.txtTitle.Text;
				this.model_teacher_works.UploadTime = new DateTime?(DateTime.Parse(this.txtDate.Text));
				this.model_teacher_works.WorksDesc = this.txtWorks.Text;
				List<WorksFileName> list = new JavaScriptSerializer().Deserialize<List<WorksFileName>>(this.hidUploadFile.Value);
				if (list.Count > 0)
				{
					foreach (WorksFileName worksFileName in list)
					{
						text = text + worksFileName.Path + "|";
						text2 = text2 + worksFileName.Name + "|";
					}
					this.model_teacher_works.UploadFilePath = text;
					this.model_teacher_works.UploadFileName = text2;
				}
				else
				{
					this.model_teacher_works.UploadFilePath = "";
					this.model_teacher_works.UploadFileName = "";
				}
				if (this.bll_teacher_works.Add(this.model_teacher_works))
				{
					MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
				}
			}
		}

		// Token: 0x04000195 RID: 405
		private ClassBrand.Model.ecb_teacher_works model_teacher_works = new ClassBrand.Model.ecb_teacher_works();

		// Token: 0x04000196 RID: 406
		private ClassBrand.BLL.ecb_teacher_works bll_teacher_works = new ClassBrand.BLL.ecb_teacher_works();

		// Token: 0x04000197 RID: 407
		private Guid Id = Guid.Empty;

		// Token: 0x04000198 RID: 408
		public string ImgName = "";

		// Token: 0x04000199 RID: 409
		protected HtmlForm form1;

		// Token: 0x0400019A RID: 410
		protected TextBox txtTeacher;

		// Token: 0x0400019B RID: 411
		protected TextBox txtTitle;

		// Token: 0x0400019C RID: 412
		protected TextBox txtDate;

		// Token: 0x0400019D RID: 413
		protected HiddenField hidUploadFile;

		// Token: 0x0400019E RID: 414
		protected TextBox txtWorks;

		// Token: 0x0400019F RID: 415
		protected Button btnSubmit;

		// Token: 0x040001A0 RID: 416
		protected Button btncancel;
	}
}
