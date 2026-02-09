using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.help
{
	// Token: 0x02000129 RID: 297
	public class help_edit : AdminCommonJC
	{
		// Token: 0x060007FE RID: 2046 RVA: 0x000B2814 File Offset: 0x000B0A14
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["purl"] != null)
			{
				this._purl = base.Request.QueryString["purl"];
			}
			if (base.Request.QueryString["MenuId"] != null)
			{
				this._MenuId = base.Request.QueryString["MenuId"];
			}
			if (base.Request.QueryString["AppId"] != null)
			{
				this._AppId = new Guid(base.Request.QueryString["AppId"]);
			}
			if (base.Request.QueryString["moduleId"] != null)
			{
				this._ModuleId = base.Request.QueryString["moduleId"];
				this._AppCode = this._ModuleId.Substring(0, 2);
			}
			if (!base.IsPostBack)
			{
				if (base.Request.QueryString["action"] == "setSession")
				{
					this.SetSession();
				}
				else if (base.Request.QueryString["action"] == "restoreSession")
				{
					this.RestoreSession();
				}
				else
				{
					this.Session["path"] = string.Format("/UserFiles/help/image/{0}/", this._AppCode);
				}
				if (this._ModuleId != "")
				{
					this.InitData();
				}
			}
			this.Session["path"] = "/admin/images/icons/Helps/";
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x000B29AC File Offset: 0x000B0BAC
		private void SetSession()
		{
			string value = base.Request.Form["path"];
			this.Session["path"] = value;
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x000B29E0 File Offset: 0x000B0BE0
		private void RestoreSession()
		{
			this.Session["path"] = string.Format("/UserFiles/help/image/{0}/", this._AppCode);
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x000B2A04 File Offset: 0x000B0C04
		private void InitData()
		{
			this.model_modules = this.bll_modules.GetModel(this._AppId, this._ModuleId, this._cloumnId, 1);
			if (this.model_modules != null)
			{
				this.lblModelName.Text = this.model_modules.ModuleName;
				this.txtContent.Text = this.model_modules.HelpContent;
				if (!string.IsNullOrWhiteSpace(this.model_modules.HelpImg))
				{
					this.img_HelpImg.ImageUrl = this.model_modules.HelpImg;
					this.hid_HelpImg.Value = this.model_modules.HelpImg;
				}
				this.txtHelpVideo.Text = this.model_modules.HelpVideo;
				this.hid_HelpVideo.Value = this.model_modules.HelpVideo;
				this.hid_HelpMemo.Value = this.model_modules.HelpMemo;
				return;
			}
			throw new Exception("数据错误！");
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x000B2AF8 File Offset: 0x000B0CF8
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			try
			{
				string text = this.txtContent.Text;
				string helpUrl = "";
				string value = this.hid_HelpImg.Value;
				string helpVideo = this.txtHelpVideo.Text.Trim();
				string value2 = this.hid_HelpMemo.Value;
				DateTime now = DateTime.Now;
				Guid userId = base.modelAreaUser.UserId;
				this.model_modules = this.bll_modules.GetModel(this._AppId, this._ModuleId, this._cloumnId, 1);
				this.model_modules.HelpContent = text;
				this.model_modules.HelpUrl = helpUrl;
				this.model_modules.HelpImg = value;
				this.model_modules.HelpVideo = helpVideo;
				this.model_modules.HelpMemo = value2;
				this.model_modules.LastEditBy = userId;
				this.model_modules.LastEditDate = new DateTime?(now);
				if (this.bll_modules.Update(this.model_modules))
				{
					MessageBox.Show(this, "保存成功！");
					MessageBox.ResponseScript(this, "CloseBox(true);");
				}
				else
				{
					MessageBox.Show(this, "保存失败！");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message);
			}
		}

		// Token: 0x04000F21 RID: 3873
		private YunEdu.BLL.aspnet_Modules bll_modules = new YunEdu.BLL.aspnet_Modules();

		// Token: 0x04000F22 RID: 3874
		private YunEdu.Model.aspnet_Modules model_modules = new YunEdu.Model.aspnet_Modules();

		// Token: 0x04000F23 RID: 3875
		public string _purl = "";

		// Token: 0x04000F24 RID: 3876
		public string _MenuId = "";

		// Token: 0x04000F25 RID: 3877
		public string _ModuleId = "";

		// Token: 0x04000F26 RID: 3878
		public string _AppCode = "";

		// Token: 0x04000F27 RID: 3879
		private Guid _AppId;

		// Token: 0x04000F28 RID: 3880
		private int _cloumnId;

		// Token: 0x04000F29 RID: 3881
		protected HtmlForm form1;

		// Token: 0x04000F2A RID: 3882
		protected Label lblModelName;

		// Token: 0x04000F2B RID: 3883
		protected TextBox txtContent;

		// Token: 0x04000F2C RID: 3884
		protected Image img_HelpImg;

		// Token: 0x04000F2D RID: 3885
		protected HiddenField hid_HelpImg;

		// Token: 0x04000F2E RID: 3886
		protected TextBox txtHelpVideo;

		// Token: 0x04000F2F RID: 3887
		protected HiddenField hid_HelpVideo;

		// Token: 0x04000F30 RID: 3888
		protected HiddenField hid_HelpMemo;

		// Token: 0x04000F31 RID: 3889
		protected Button btnSubmit;
	}
}
