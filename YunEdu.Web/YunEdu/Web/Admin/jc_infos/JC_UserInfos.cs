using System;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001B3 RID: 435
	public class JC_UserInfos : AdminCommonJC
	{
		// Token: 0x06000C99 RID: 3225 RVA: 0x00115098 File Offset: 0x00113298
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.lblUserName.Text = base.UserName;
				string text = string.Empty;
				if (this.HasBindMobilePhone(base.MyUser, out text))
				{
					text = text.Substring(0, 3) + "****" + text.Substring(7);
					this.lblMobilePhone.Text = text;
					this._strText = "更换手机";
					return;
				}
				this.lblMobilePhone.Text = "未绑定";
			}
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x00115118 File Offset: 0x00113318
		private bool HasBindMobilePhone(MembershipUser user, out string mobilePhone)
		{
			mobilePhone = string.Empty;
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(user.ProviderUserKey.ToString()));
			bool result = false;
			if (!string.IsNullOrEmpty(model.MobilePhone))
			{
				string text = DESEncrypt.Decrypt(model.MobilePhone);
				if (!string.IsNullOrEmpty(text))
				{
					result = true;
					mobilePhone = text;
				}
			}
			return result;
		}

		// Token: 0x04001AFE RID: 6910
		public string _strText = "绑定手机";

		// Token: 0x04001AFF RID: 6911
		protected HtmlForm form1;

		// Token: 0x04001B00 RID: 6912
		protected Label lblUserName;

		// Token: 0x04001B01 RID: 6913
		protected Label lblMobilePhone;
	}
}
