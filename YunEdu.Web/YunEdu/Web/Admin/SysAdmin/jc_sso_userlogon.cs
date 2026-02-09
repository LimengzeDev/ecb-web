using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common;
using YunEdu.SSO;

namespace YunEdu.Web.Admin.SysAdmin
{
	// Token: 0x020001D8 RID: 472
	public class jc_sso_userlogon : AdminCommonJC
	{
		// Token: 0x06000DA8 RID: 3496 RVA: 0x00126E59 File Offset: 0x00125059
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x00126E6C File Offset: 0x0012506C
		private void DefaultDataBound()
		{
			string text = base.Request.QueryString["token"];
			if (!string.IsNullOrEmpty(text))
			{
				WebLoginUser webLoginUser = new WebLoginUser();
				webLoginUser = webLoginUser.GetByToken(text);
				this.lblUser.Text = webLoginUser.UserName;
				this.lblLoginTime.Text = webLoginUser.LoginTime.Value.ToString();
				this.lblActiveTime.Text = webLoginUser.RefreshTime.Value.ToString();
				this.lblIP.Text = webLoginUser.LoginIP;
				MessageBox.ResponseScript(this, "var _token='" + text + "';");
			}
		}

		// Token: 0x04001D9A RID: 7578
		public string token = "";

		// Token: 0x04001D9B RID: 7579
		protected HtmlForm form1;

		// Token: 0x04001D9C RID: 7580
		protected HiddenField hdTokenID;

		// Token: 0x04001D9D RID: 7581
		protected Label lblUser;

		// Token: 0x04001D9E RID: 7582
		protected Label lblLoginTime;

		// Token: 0x04001D9F RID: 7583
		protected Label lblActiveTime;

		// Token: 0x04001DA0 RID: 7584
		protected Label lblIP;
	}
}
