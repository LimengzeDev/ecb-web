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
	// Token: 0x0200001C RID: 28
	public class user_email_bind : AdminCommonJC
	{
		// Token: 0x06000091 RID: 145 RVA: 0x00007D79 File Offset: 0x00005F79
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.InitPages();
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00007D8C File Offset: 0x00005F8C
		private void InitPages()
		{
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(base.UserId));
			if (model != null)
			{
				if (!string.IsNullOrEmpty(model.Email))
				{
					string email = model.Email;
					if (!string.IsNullOrEmpty(email) && PageValidate.IsEmail(email))
					{
						this.pnlCheck.CssClass = "";
						this.pnlBind.CssClass = "hide";
						this.ddlCheckType.Items.Clear();
						if (!string.IsNullOrEmpty(model.MobilePhone))
						{
							string text = DESEncrypt.Decrypt(model.MobilePhone);
							if (!string.IsNullOrEmpty(text) && PageValidate.IsMobilePhone(text))
							{
								this.ddlCheckType.Items.Add(new ListItem("手机" + text.Substring(0, 3) + "*****" + text.Substring(text.Length - 3), "1"));
							}
						}
						this.ddlCheckType.Items.Add(new ListItem("邮箱" + email.Substring(0, 3) + "*****" + email.Substring(model.Email.LastIndexOf('@') - 1), "2"));
						return;
					}
					this.pnlCheck.CssClass = "hide";
					this.pnlBind.CssClass = "";
					return;
				}
				else
				{
					this.pnlCheck.CssClass = "hide";
					this.pnlBind.CssClass = "";
					this.ddlCheckType.Items.Add(new ListItem("新邮箱", "2"));
				}
			}
		}

		// Token: 0x04000185 RID: 389
		protected HtmlForm form1;

		// Token: 0x04000186 RID: 390
		protected Panel pnlCheck;

		// Token: 0x04000187 RID: 391
		protected DropDownList ddlCheckType;

		// Token: 0x04000188 RID: 392
		protected TextBox txtCheckCode;

		// Token: 0x04000189 RID: 393
		protected HtmlGenericControl lblCheckCode;

		// Token: 0x0400018A RID: 394
		protected Button btnCheck;

		// Token: 0x0400018B RID: 395
		protected Panel pnlBind;

		// Token: 0x0400018C RID: 396
		protected TextBox txtNewEmail;

		// Token: 0x0400018D RID: 397
		protected HtmlGenericControl lblNewEmail;

		// Token: 0x0400018E RID: 398
		protected TextBox txtNewCode;

		// Token: 0x0400018F RID: 399
		protected HtmlGenericControl lblNewCode;

		// Token: 0x04000190 RID: 400
		protected Button btnModify;

		// Token: 0x04000191 RID: 401
		protected Panel pnlResult;
	}
}
