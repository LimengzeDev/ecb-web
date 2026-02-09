using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200005E RID: 94
	public class ecb_SchoolVideo_edit : AdminCommonJC
	{
		// Token: 0x06000267 RID: 615 RVA: 0x0002DC30 File Offset: 0x0002BE30
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["id"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.Id);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this._videoCount = this.blllSchoolVideo.GetRecordCount("ColumnId='" + base.modelAreaUser.ColumnID.ToString() + "'");
				YunEdu.Model.JC_Config model = new YunEdu.BLL.JC_Config().GetModel(base.modelAreaUser.ColumnPath, DESEncrypt.Encrypt(base.Request.Url.Authority, "Xue@Yun%66"));
				bool flag3 = model != null;
				if (flag3)
				{
					this.pcServiceApiUrl = model.ApiUrl;
					bool flag4 = !this.pcServiceApiUrl.Contains("http");
					if (flag4)
					{
						this.pcServiceApiUrl = "http://" + this.pcServiceApiUrl;
					}
				}
				this.Show();
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0002DD48 File Offset: 0x0002BF48
		public void Show()
		{
			this.modelSchoolVideo = this.blllSchoolVideo.GetModel(this.Id);
			bool flag = this.modelSchoolVideo != null;
			if (flag)
			{
				this.txtName.Text = this.modelSchoolVideo.Name;
				this.txtSort.Text = this.modelSchoolVideo.Sort.ToString();
				bool flag2 = this.modelSchoolVideo.IsTop == 1;
				if (flag2)
				{
					this.chkIsTop.Checked = true;
				}
				this.hidUploadFile.Value = this.modelSchoolVideo.Path;
			}
			else
			{
				ECB.PC.Model.ecb_config model = new ECB.PC.BLL.ecb_config().GetModel(base.modelAreaUser.ColumnPath);
				bool flag3 = model != null && model.VideoType == 1;
				if (flag3)
				{
					this.trQiniu.Style.Add("display", "table-row");
				}
				else
				{
					this.trBendi.Style.Add("display", "table-row");
				}
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0002DE5C File Offset: 0x0002C05C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			bool flag = this.Id != Guid.Empty;
			if (flag)
			{
				this.modelSchoolVideo = this.blllSchoolVideo.GetModel(this.Id);
				bool flag2 = this.modelSchoolVideo != null;
				if (flag2)
				{
					this.modelSchoolVideo.Name = StringHelper.FilterIllegalWords(this.txtName.Text.Trim());
					this.modelSchoolVideo.Sort = new int?(int.Parse(this.txtSort.Text));
					bool @checked = this.chkIsTop.Checked;
					if (@checked)
					{
						this.modelSchoolVideo.IsTop = 1;
					}
					else
					{
						this.modelSchoolVideo.IsTop = 0;
					}
					bool flag3 = this.blllSchoolVideo.Update(this.modelSchoolVideo);
					if (flag3)
					{
						MessageBox.ResponseScript(this, "showMessage('true','编辑成功！',1)");
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','编辑失败！',0)");
					}
				}
			}
			else
			{
				try
				{
					List<FileName> list = new JavaScriptSerializer().Deserialize<List<FileName>>(this.hidUploadFile.Value);
					bool flag4 = list != null && list.Count > 0;
					if (flag4)
					{
						bool flag5 = this._videoCount + list.Count > 3;
						if (flag5)
						{
							MessageBox.ResponseScript(this, "showMessage('true','视频总数量已达到上限(三个)！请先删除多余视频',0)");
						}
						else
						{
							foreach (FileName fileName in list)
							{
								this.modelSchoolVideo = new ECB.PC.Model.ecb_SchoolVideo();
								this.modelSchoolVideo.Name = StringHelper.FilterIllegalWords(this.txtName.Text.Trim());
								this.modelSchoolVideo.Sort = new int?(int.Parse(this.txtSort.Text));
								this.modelSchoolVideo.ColumnId = base.modelAreaUser.ColumnID;
								this.modelSchoolVideo.ColumnPath = base.modelAreaUser.ColumnPath;
								this.modelSchoolVideo.CreateDate = DateTime.Now;
								this.modelSchoolVideo.CreateUserId = new Guid(base.UserId);
								this.modelSchoolVideo.Path = fileName.Path;
								bool checked2 = this.chkIsTop.Checked;
								if (checked2)
								{
									this.modelSchoolVideo.IsTop = 1;
								}
								else
								{
									this.modelSchoolVideo.IsTop = 0;
								}
								ECB.PC.Model.ecb_config model = new ECB.PC.BLL.ecb_config().GetModel(base.modelAreaUser.ColumnPath);
								bool flag6 = model != null && model.VideoType == 1;
								if (flag6)
								{
									this.modelSchoolVideo.Type = new int?(1);
								}
								else
								{
									this.modelSchoolVideo.Type = new int?(0);
								}
								this.blllSchoolVideo.Add(this.modelSchoolVideo);
							}
							MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
						}
					}
				}
				catch (Exception)
				{
					MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
				}
			}
		}

		// Token: 0x0400051C RID: 1308
		public int _videoCount = 0;

		// Token: 0x0400051D RID: 1309
		public Guid Id = Guid.Empty;

		// Token: 0x0400051E RID: 1310
		private ECB.PC.Model.ecb_SchoolVideo modelSchoolVideo = new ECB.PC.Model.ecb_SchoolVideo();

		// Token: 0x0400051F RID: 1311
		private ECB.PC.BLL.ecb_SchoolVideo blllSchoolVideo = new ECB.PC.BLL.ecb_SchoolVideo();

		// Token: 0x04000520 RID: 1312
		public string pcServiceApiUrl = "";

		// Token: 0x04000521 RID: 1313
		protected HtmlForm form1;

		// Token: 0x04000522 RID: 1314
		protected TextBox txtName;

		// Token: 0x04000523 RID: 1315
		protected CheckBox chkIsTop;

		// Token: 0x04000524 RID: 1316
		protected HtmlTableRow trQiniu;

		// Token: 0x04000525 RID: 1317
		protected HtmlTableRow trBendi;

		// Token: 0x04000526 RID: 1318
		protected TextBox txtSort;

		// Token: 0x04000527 RID: 1319
		protected RegularExpressionValidator RegularExpressionValidator2;

		// Token: 0x04000528 RID: 1320
		protected HiddenField hidUploadFile;

		// Token: 0x04000529 RID: 1321
		protected Button btnSubmit;
	}
}
