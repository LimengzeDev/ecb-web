using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200006E RID: 110
	public class ecb_teacher_works_edit : AdminCommonJC
	{
		// Token: 0x060002B0 RID: 688 RVA: 0x00032B64 File Offset: 0x00030D64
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

		// Token: 0x060002B1 RID: 689 RVA: 0x00032BCC File Offset: 0x00030DCC
		private void show()
		{
			this.txtTeacher.Text = new aspnet_Users().GetCName(new Guid(base.UserId));
			this.model_teacher_works = this.bll_teacher_works.GetModel(this.Id);
			bool flag = this.model_teacher_works != null;
			if (flag)
			{
				this.txtDate.Text = (string.Format("{0:yyyy-MM-dd }", this.model_teacher_works.UploadTime) ?? "");
				this.txtTitle.Text = this.model_teacher_works.Title;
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

		// Token: 0x060002B2 RID: 690 RVA: 0x00032EA4 File Offset: 0x000310A4
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string text = "";
			string text2 = "";
			bool flag = this.Id != Guid.Empty;
			if (flag)
			{
				this.model_teacher_works = this.bll_teacher_works.GetModel(this.Id);
				bool flag2 = this.model_teacher_works != null;
				if (flag2)
				{
					this.model_teacher_works.Title = StringHelper.FilterIllegalWords(this.txtTitle.Text);
					this.model_teacher_works.UploadTime = new DateTime?(DateTime.Parse(this.txtDate.Text));
					this.model_teacher_works.WorksDesc = StringHelper.FilterIllegalWords(this.txtWorks.Text);
					List<WorksFileName> list = new JavaScriptSerializer().Deserialize<List<WorksFileName>>(this.hidUploadFile.Value);
					bool flag3 = list != null && list.Count > 0;
					if (flag3)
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
					bool flag4 = this.bll_teacher_works.Update(this.model_teacher_works);
					if (flag4)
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
				this.model_teacher_works = new ECB.PC.Model.ecb_teacher_works();
				this.model_teacher_works.Id = Guid.NewGuid();
				this.model_teacher_works.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_teacher_works.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_teacher_works.UserId = Guid.Parse(base.UserId);
				this.model_teacher_works.Title = StringHelper.FilterIllegalWords(this.txtTitle.Text);
				this.model_teacher_works.UploadTime = new DateTime?(DateTime.Parse(this.txtDate.Text));
				this.model_teacher_works.WorksDesc = StringHelper.FilterIllegalWords(this.txtWorks.Text);
				List<WorksFileName> list2 = new JavaScriptSerializer().Deserialize<List<WorksFileName>>(this.hidUploadFile.Value);
				bool flag5 = list2 != null && list2.Count > 0;
				if (flag5)
				{
					foreach (WorksFileName worksFileName2 in list2)
					{
						text = text + worksFileName2.Path + "|";
						text2 = text2 + worksFileName2.Name + "|";
					}
					this.model_teacher_works.UploadFilePath = text;
					this.model_teacher_works.UploadFileName = text2;
				}
				else
				{
					this.model_teacher_works.UploadFilePath = "";
					this.model_teacher_works.UploadFileName = "";
				}
				bool flag6 = this.bll_teacher_works.Add(this.model_teacher_works);
				if (flag6)
				{
					ECB.PC.Model.ecb_Active_School ecb_Active_School = new ECB.PC.Model.ecb_Active_School();
					ecb_Active_School.ColumnId = this.model_teacher_works.ColumnId;
					ecb_Active_School.ColumnPath = this.model_teacher_works.ColumnPath;
					ecb_Active_School.ScoreType = new int?(3);
					ecb_Active_School.Score = new decimal?(1);
					ecb_Active_School.ContinueDays = new int?(0);
					ecb_Active_School.RecordDate = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
					ECB.PC.BLL.ecb_Active_School ecb_Active_School2 = new ECB.PC.BLL.ecb_Active_School();
					ecb_Active_School2.addActiveScore(ecb_Active_School);
					MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
				}
			}
		}

		// Token: 0x040005A7 RID: 1447
		private ECB.PC.Model.ecb_teacher_works model_teacher_works = new ECB.PC.Model.ecb_teacher_works();

		// Token: 0x040005A8 RID: 1448
		private ECB.PC.BLL.ecb_teacher_works bll_teacher_works = new ECB.PC.BLL.ecb_teacher_works();

		// Token: 0x040005A9 RID: 1449
		private Guid Id = Guid.Empty;

		// Token: 0x040005AA RID: 1450
		public string ImgName = "";

		// Token: 0x040005AB RID: 1451
		protected HtmlForm form1;

		// Token: 0x040005AC RID: 1452
		protected TextBox txtTeacher;

		// Token: 0x040005AD RID: 1453
		protected TextBox txtTitle;

		// Token: 0x040005AE RID: 1454
		protected TextBox txtDate;

		// Token: 0x040005AF RID: 1455
		protected HiddenField hidUploadFile;

		// Token: 0x040005B0 RID: 1456
		protected TextBox txtWorks;

		// Token: 0x040005B1 RID: 1457
		protected Button btnSubmit;

		// Token: 0x040005B2 RID: 1458
		protected Button btncancel;
	}
}
