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
	// Token: 0x02000020 RID: 32
	public class user_phone_bind : AdminCommonJC
	{
		// Token: 0x060000B7 RID: 183 RVA: 0x0000A728 File Offset: 0x00008928
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.InitPages();
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000A738 File Offset: 0x00008938
		private void InitPages()
		{
			YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
			YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(base.UserId));
			if (model != null)
			{
				if (!string.IsNullOrEmpty(model.MobilePhone))
				{
					string text = DESEncrypt.Decrypt(model.MobilePhone);
					if (string.IsNullOrEmpty(text) || !PageValidate.IsMobilePhone(text))
					{
						this.pnlCheck.CssClass = "hide";
						this.pnlBind.CssClass = "";
						return;
					}
					this.pnlCheck.CssClass = "";
					this.pnlBind.CssClass = "hide";
					this.ddlCheckType.Items.Clear();
					this.ddlCheckType.Items.Add(new ListItem("手机" + text.Substring(0, 3) + "*****" + text.Substring(text.Length - 3), "1"));
					if (!string.IsNullOrEmpty(model.Email) && PageValidate.IsEmail(model.Email))
					{
						this.ddlCheckType.Items.Add(new ListItem("邮箱" + model.Email.Substring(0, 3) + "*****" + model.Email.Substring(model.Email.LastIndexOf('@') - 1), "2"));
						return;
					}
				}
				else
				{
					this.ddlCheckType.Items.Add(new ListItem("新手机", "1"));
					this.pnlCheck.CssClass = "hide";
					this.pnlBind.CssClass = "";
				}
			}
		}

		// Token: 0x040001EC RID: 492
		private const string CHECK_CODE = "USER_CHECK_CODE";

		// Token: 0x040001ED RID: 493
		private const string CHECK_PHONE = "USER_CHECK_PHONE";

		// Token: 0x040001EE RID: 494
		private const string NEW_CODE = "USER_NEW_CODE";

		// Token: 0x040001EF RID: 495
		private const string NEW_PHONE = "USER_NEW_PHONE";

		// Token: 0x040001F0 RID: 496
		protected HtmlForm form1;

		// Token: 0x040001F1 RID: 497
		protected Panel pnlCheck;

		// Token: 0x040001F2 RID: 498
		protected DropDownList ddlCheckType;

		// Token: 0x040001F3 RID: 499
		protected TextBox txtCheckCode;

		// Token: 0x040001F4 RID: 500
		protected HtmlGenericControl lblCheckCode;

		// Token: 0x040001F5 RID: 501
		protected Button btnCheck;

		// Token: 0x040001F6 RID: 502
		protected Panel pnlBind;

		// Token: 0x040001F7 RID: 503
		protected TextBox txtNewPhone;

		// Token: 0x040001F8 RID: 504
		protected HtmlGenericControl lblNewPhone;

		// Token: 0x040001F9 RID: 505
		protected TextBox txtNewCode;

		// Token: 0x040001FA RID: 506
		protected HtmlGenericControl lblNewCode;

		// Token: 0x040001FB RID: 507
		protected Button btnModify;

		// Token: 0x040001FC RID: 508
		protected Panel pnlResult;
	}
}
