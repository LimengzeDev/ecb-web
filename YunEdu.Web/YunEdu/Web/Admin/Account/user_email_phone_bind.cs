using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x0200001D RID: 29
	public class user_email_phone_bind : AdminCommonJC
	{
		// Token: 0x06000094 RID: 148 RVA: 0x00007F2B File Offset: 0x0000612B
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.InitPages();
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00007F3C File Offset: 0x0000613C
		private void InitPages()
		{
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(base.UserId));
			if (model != null)
			{
				if (!string.IsNullOrEmpty(model.MobilePhone))
				{
					string text = DESEncrypt.Decrypt(model.MobilePhone);
					if (!string.IsNullOrEmpty(text) && PageValidate.IsMobilePhone(text))
					{
						this.aPhoneBind.Visible = false;
						this.aPhoneModify.Visible = true;
						this.lblPhone.Text = "已绑定：" + text.Substring(0, 3) + "*****" + text.Substring(text.Length - 3);
					}
					else
					{
						this.aPhoneBind.Visible = true;
						this.aPhoneModify.Visible = false;
						this.lblPhone.Text = "未设置";
					}
				}
				else
				{
					this.aPhoneBind.Visible = true;
					this.aPhoneModify.Visible = false;
					this.lblPhone.Text = "未设置";
				}
				if (!string.IsNullOrEmpty(model.Email) && PageValidate.IsEmail(model.Email))
				{
					this.aEmailBind.Visible = false;
					this.aEmailModify.Visible = true;
					this.lblEmail.Text = "已绑定：" + model.Email.Substring(0, 3) + "*****" + model.Email.Substring(model.Email.LastIndexOf('@') - 1);
				}
				else
				{
					this.aEmailBind.Visible = true;
					this.aEmailModify.Visible = false;
					this.lblEmail.Text = "未设置";
				}
				if (!string.IsNullOrEmpty(model.AliasAccount))
				{
					this.aShortAccount.Visible = false;
					this.lblShortAccount.Text = "已绑定：" + model.AliasAccount;
					return;
				}
				this.aShortAccount.Visible = true;
				this.lblShortAccount.Text = "未设置";
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000811D File Offset: 0x0000631D
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitPages();
		}

		// Token: 0x04000192 RID: 402
		protected HtmlForm form1;

		// Token: 0x04000193 RID: 403
		protected Label lblPhone;

		// Token: 0x04000194 RID: 404
		protected HtmlAnchor aPhoneBind;

		// Token: 0x04000195 RID: 405
		protected HtmlAnchor aPhoneModify;

		// Token: 0x04000196 RID: 406
		protected Label lblEmail;

		// Token: 0x04000197 RID: 407
		protected HtmlAnchor aEmailBind;

		// Token: 0x04000198 RID: 408
		protected HtmlAnchor aEmailModify;

		// Token: 0x04000199 RID: 409
		protected Label lblShortAccount;

		// Token: 0x0400019A RID: 410
		protected HtmlAnchor aShortAccount;

		// Token: 0x0400019B RID: 411
		protected Button btnSearch;
	}
}
