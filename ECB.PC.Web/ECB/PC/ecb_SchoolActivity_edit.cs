using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000054 RID: 84
	public class ecb_SchoolActivity_edit : AdminCommonJC
	{
		// Token: 0x06000223 RID: 547 RVA: 0x00028834 File Offset: 0x00026A34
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
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(base.modelAreaUser.ColumnID);
				bool flag3 = model != null;
				if (flag3)
				{
					this.lblSchoolName.Text = model.AreaName;
				}
				this.show();
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x000288CC File Offset: 0x00026ACC
		private void show()
		{
			this.modelSchoolActivity = this.bllSchoolActivity.GetModel(this.Id);
			bool flag = this.Id != Guid.Empty && this.modelSchoolActivity != null;
			if (flag)
			{
				this.IsAdd = "0";
				this.txtTitle.Text = this.modelSchoolActivity.Title;
				StringBuilder stringBuilder = new StringBuilder("[");
				stringBuilder.Append(string.Concat(new string[]
				{
					"{\"Path\":\"",
					this.modelSchoolActivity.ImgPath,
					"\",\"Name\":\"",
					Regex.Split(this.modelSchoolActivity.ImgPath, "//", RegexOptions.IgnoreCase)[0],
					"\"}"
				}));
				this.ImgName = Regex.Split(this.modelSchoolActivity.ImgPath, "//", RegexOptions.IgnoreCase)[0] + "|";
				stringBuilder.Append("]");
				base.ClientScript.RegisterStartupScript(base.GetType(), "uploadFile_List", "<script>$.uploadFile_List=JSON.parse('" + stringBuilder.ToString() + "');</script>");
				bool flag2 = this.modelSchoolActivity.IsEnable == 1;
				if (flag2)
				{
					this.chkIsTop.Checked = true;
				}
				else
				{
					this.chkIsTop.Checked = false;
				}
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00028A2C File Offset: 0x00026C2C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = this.Id != Guid.Empty;
			if (flag)
			{
				this.modelSchoolActivity = this.bllSchoolActivity.GetModel(this.Id);
				this.modelSchoolActivity.Title = StringHelper.FilterIllegalWords(this.txtTitle.Text);
				bool @checked = this.chkIsTop.Checked;
				if (@checked)
				{
					this.modelSchoolActivity.IsEnable = 1;
				}
				else
				{
					this.modelSchoolActivity.IsEnable = 0;
				}
				bool flag2 = this.bllSchoolActivity.Update(this.modelSchoolActivity);
				if (flag2)
				{
					MessageBox.ResponseScript(this, "showMessage('true','编辑成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','编辑失败！',0)");
				}
			}
			else
			{
				try
				{
					DateTime now = DateTime.Now;
					List<WorksFileName> list = new JavaScriptSerializer().Deserialize<List<WorksFileName>>(this.hidUploadFile.Value);
					bool flag3 = list != null && list.Count > 0;
					if (flag3)
					{
						foreach (WorksFileName worksFileName in list)
						{
							this.modelSchoolActivity = new ECB.PC.Model.ecb_SchoolActivity();
							this.modelSchoolActivity.Title = StringHelper.FilterIllegalWords(this.txtTitle.Text);
							this.modelSchoolActivity.ImgPath = worksFileName.Path;
							this.modelSchoolActivity.ColumnId = base.modelAreaUser.ColumnID;
							this.modelSchoolActivity.ColumnPath = base.modelAreaUser.ColumnPath;
							this.modelSchoolActivity.CreateTime = now;
							this.modelSchoolActivity.CreateUserId = new Guid(base.UserId);
							bool checked2 = this.chkIsTop.Checked;
							if (checked2)
							{
								this.modelSchoolActivity.IsEnable = 1;
							}
							else
							{
								this.modelSchoolActivity.IsEnable = 0;
							}
							this.bllSchoolActivity.Add(this.modelSchoolActivity);
						}
						MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
						ECB.PC.Model.ecb_Active_School ecb_Active_School = new ECB.PC.Model.ecb_Active_School();
						ecb_Active_School.ColumnId = new int?(base.modelAreaUser.ColumnID);
						ecb_Active_School.ColumnPath = base.modelAreaUser.ColumnPath;
						ecb_Active_School.ScoreType = new int?(1);
						ecb_Active_School.Score = new decimal?(1);
						ecb_Active_School.ContinueDays = new int?(0);
						ecb_Active_School.RecordDate = new DateTime?(DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd")));
						ECB.PC.BLL.ecb_Active_School ecb_Active_School2 = new ECB.PC.BLL.ecb_Active_School();
						ecb_Active_School2.addActiveScore(ecb_Active_School);
					}
				}
				catch (Exception)
				{
					MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
				}
			}
		}

		// Token: 0x0400049C RID: 1180
		public string ImgName = "";

		// Token: 0x0400049D RID: 1181
		public string IsAdd = "1";

		// Token: 0x0400049E RID: 1182
		private Guid Id = Guid.Empty;

		// Token: 0x0400049F RID: 1183
		private ECB.PC.Model.ecb_SchoolActivity modelSchoolActivity = new ECB.PC.Model.ecb_SchoolActivity();

		// Token: 0x040004A0 RID: 1184
		private ECB.PC.BLL.ecb_SchoolActivity bllSchoolActivity = new ECB.PC.BLL.ecb_SchoolActivity();

		// Token: 0x040004A1 RID: 1185
		protected HtmlForm form1;

		// Token: 0x040004A2 RID: 1186
		protected Label lblSchoolName;

		// Token: 0x040004A3 RID: 1187
		protected TextBox txtTitle;

		// Token: 0x040004A4 RID: 1188
		protected HiddenField hidUploadFile;

		// Token: 0x040004A5 RID: 1189
		protected CheckBox chkIsTop;

		// Token: 0x040004A6 RID: 1190
		protected Button btnSubmit;
	}
}
