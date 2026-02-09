using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Web.Admin.sms;

namespace YunEdu.Web
{
	// Token: 0x020000E4 RID: 228
	public class findAccount : Page
	{
		// Token: 0x06000637 RID: 1591 RVA: 0x000884E0 File Offset: 0x000866E0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["forget_category"] != null)
			{
				this.forget_category = base.Request.QueryString["forget_category"];
			}
			if (base.Request.QueryString["VerifyObj"] != null)
			{
				this.VerifyObj = base.Request.QueryString["VerifyObj"];
			}
			if (base.Request.QueryString["Category"] != null)
			{
				this.ddlCategory.SelectedValue = base.Request.QueryString["Category"];
			}
			if (base.Request.QueryString["CategoryValue"] != null)
			{
				this.txtNo.Text = base.Request.QueryString["CategoryValue"];
			}
			if (base.Request.QueryString["Information"] != null)
			{
				this.ddlInformation.SelectedValue = base.Request.QueryString["Information"];
			}
			if (base.Request.QueryString["InformationValue"] != null)
			{
				this.txtInformation.Text = base.Request.QueryString["InformationValue"];
			}
			if (base.Request.QueryString["VerificationCode"] != null)
			{
				this.txtVerifyKey.Text = base.Request.QueryString["VerificationCode"];
			}
			if (!base.IsPostBack)
			{
				this.Verify();
			}
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00088672 File Offset: 0x00086872
		private void Verify()
		{
			if (!string.IsNullOrEmpty(this.VerifyObj))
			{
				base.Response.Write(this.Validation());
				base.Response.End();
			}
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x000886A0 File Offset: 0x000868A0
		private string Validation()
		{
			string text = this._fail;
			string text2 = this.txtNo.Text.Trim();
			string b = this.txtInformation.Text.Trim();
			if (this.ddlCategory.SelectedValue == "username")
			{
				if (string.IsNullOrEmpty(text2))
				{
					text = string.Format(this._fail, "请输入用户名");
				}
				else if (!this.bllAspnet_Users.ExistsByUserName(text2))
				{
					text = string.Format(this._fail, "用户名不存在");
				}
				else
				{
					text = this._success;
					this.modelMembership = this.bllAspnet_Membership.GetModel(new Guid(this.bllAspnet_Users.GetUserId(text2)));
				}
			}
			else if (this.ddlCategory.SelectedValue == "cardid")
			{
				if (string.IsNullOrEmpty(text2))
				{
					text = string.Format(this._fail, "请输入身份证");
				}
				else if (!DataValidator.CheckIDCard(text2))
				{
					text = string.Format(this._fail, "身份证格式错误");
				}
				else if (this.bllAspnet_Membership.ExistsByIdCardNo(text2))
				{
					text = string.Format(this._fail, "身份证不存在");
				}
				else
				{
					text = this._success;
					this.modelMembership = this.bllAspnet_Membership.GetModelByIdCardNo(text2);
				}
			}
			if (text == this._success)
			{
				if (this.ddlInformation.SelectedValue == "iphone")
				{
					if (string.IsNullOrEmpty(text2))
					{
						text = string.Format(this._fail, "请输入手机号");
					}
					else if (this.modelMembership.MobilePhone != DESEncrypt.Encrypt(this.txtInformation.Text))
					{
						text = string.Format(this._fail, "手机号不正确");
					}
					else
					{
						text = this._success;
					}
				}
				else if (this.ddlInformation.SelectedValue == "email")
				{
					if (string.IsNullOrEmpty(text2))
					{
						text = string.Format(this._fail, "请输入邮箱");
					}
					else if (!DataValidator.IsEmail(this.txtInformation.Text))
					{
						text = string.Format(this._fail, "邮箱格式错误");
					}
					else if (this.modelMembership.Email != b)
					{
						text = string.Format(this._fail, "邮箱不正确");
					}
					else
					{
						text = this._success;
					}
				}
			}
			if (text == this._success && this.VerifyObj == "SendVerificationcode" && this.Session[this.FIND_ACCOUNT_CODE + this.txtInformation.Text] == null)
			{
				bool flag = false;
				this.Session.Timeout = 10;
				string text3 = new Random().Next(100000, 999999).ToString();
				if (this.modelMembership != null)
				{
					string description = string.Empty;
					string text4 = "您在教育云平台请求的验证码是：{0}，" + this.Session.Timeout + "分钟内有效。";
					if (this.forget_category == "forgetUsername")
					{
						description = "忘记短号，发送验证码";
						text4 = string.Format(text4, text3);
					}
					else if (this.forget_category == "forgetPwd")
					{
						description = "忘记密码，发送验证码";
						text4 = string.Format(text4, text3);
					}
					if (this.ddlInformation.SelectedValue == "iphone")
					{
						flag = sms_send.SendNoValidate(CodeTable.PaymentModule.Free, description, new YunEdu.BLL.BM_Areas().GetModel(this.modelMembership.ColumnID), this.modelMembership.UserId.ToString(), this.modelMembership.UserId.ToString(), this.modelMembership.CName, this.txtInformation.Text, text4);
					}
					else if (this.ddlInformation.SelectedValue == "email")
					{
						flag = MailSender.SendForQQ("service@jxncxy.com", "Abwgowcpqzcqechj1", "学云教育官方客服", this.txtInformation.Text, "教育云平台身份校验码", text4, false, null);
					}
				}
				if (flag)
				{
					this.Session[this.FIND_ACCOUNT_CODE + this.txtInformation.Text] = text3;
					text = "{\"flag\":true,\"msg\":\"\",\"time\":" + 180 + "}";
				}
				else
				{
					text = string.Format(this._fail, "系统异常，请稍后...");
				}
			}
			else if (text == this._success)
			{
				if (string.IsNullOrEmpty(this.txtVerifyKey.Text.Trim()))
				{
					text = string.Format(this._fail, "请输入验证码");
				}
				else if (this.Session[this.FIND_ACCOUNT_CODE + this.txtInformation.Text] != null && this.Session[this.FIND_ACCOUNT_CODE + this.txtInformation.Text].ToString() == this.txtVerifyKey.Text)
				{
					text = this._success;
				}
				else
				{
					text = string.Format(this._fail, "验证码错误");
				}
			}
			return text;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00088BB8 File Offset: 0x00086DB8
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.VerifyObj = "Verificationcode";
			if (this.Validation() == this._success && this.modelMembership != null)
			{
				string description = string.Empty;
				string text = "尊敬的{0}您好：您在教育云平台{1}是：{2}";
				if (this.forget_category == "forgetUsername")
				{
					description = "忘记短号,验证成功发送短号";
					text = string.Format(text, this.modelMembership.CName, "短号", this.modelMembership.AliasAccount);
				}
				else if (this.forget_category == "forgetPwd")
				{
					description = "忘记密码，验证成功发送密码";
					text = string.Format(text, this.modelMembership.CName, "密码", DESEncrypt.Decrypt(this.modelMembership.DPassword, "t@oZh1#888~"));
				}
				if (this.ddlInformation.SelectedValue == "iphone")
				{
					this.lblMsg.Text = "短信发送成功";
					sms_send.SendNoValidate(CodeTable.PaymentModule.Free, description, new YunEdu.BLL.BM_Areas().GetModel(this.modelMembership.ColumnID), this.modelMembership.UserId.ToString(), this.modelMembership.UserId.ToString(), this.modelMembership.CName, this.txtInformation.Text, text);
				}
				else if (this.ddlInformation.SelectedValue == "email")
				{
					this.lblMsg.Text = "邮箱发送成功";
					MailSender.SendForQQ("service@jxncxy.com", "Abwgowcpqzcqechj1", "学云教育官方客服", this.txtInformation.Text, "教育云平台找回帐号密码", text, false, null);
				}
			}
			this.Session.Remove(this.FIND_ACCOUNT_CODE + this.txtInformation.Text);
			this.container.Visible = false;
			this.pnlTips.Visible = true;
			MessageBox.ResponseScript(this, "closeTime(document.getElementById(\"divTipsclose\"), 10);");
		}

		// Token: 0x04000C88 RID: 3208
		private string forget_category = string.Empty;

		// Token: 0x04000C89 RID: 3209
		private string VerifyObj = string.Empty;

		// Token: 0x04000C8A RID: 3210
		private string FIND_ACCOUNT_CODE = "findAccount_VerifyKey_";

		// Token: 0x04000C8B RID: 3211
		private string _success = "{\"flag\":true,\"msg\":\"\"}";

		// Token: 0x04000C8C RID: 3212
		private string _fail = "{{\"flag\":false,\"msg\":\"{0}\",\"time\":\"0\"}}";

		// Token: 0x04000C8D RID: 3213
		private YunEdu.BLL.aspnet_Users bllAspnet_Users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000C8E RID: 3214
		private YunEdu.Model.aspnet_Membership modelMembership;

		// Token: 0x04000C8F RID: 3215
		private YunEdu.BLL.aspnet_Membership bllAspnet_Membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000C90 RID: 3216
		protected HtmlForm form1;

		// Token: 0x04000C91 RID: 3217
		protected Panel container;

		// Token: 0x04000C92 RID: 3218
		protected DropDownList ddlCategory;

		// Token: 0x04000C93 RID: 3219
		protected TextBox txtNo;

		// Token: 0x04000C94 RID: 3220
		protected DropDownList ddlInformation;

		// Token: 0x04000C95 RID: 3221
		protected TextBox txtInformation;

		// Token: 0x04000C96 RID: 3222
		protected CustomValidator CustomValidator2;

		// Token: 0x04000C97 RID: 3223
		protected TextBox txtVerifyKey;

		// Token: 0x04000C98 RID: 3224
		protected Button btnVerifyKey;

		// Token: 0x04000C99 RID: 3225
		protected Label lblVerifyKey;

		// Token: 0x04000C9A RID: 3226
		protected Button btnSubmit;

		// Token: 0x04000C9B RID: 3227
		protected Panel pnlTips;

		// Token: 0x04000C9C RID: 3228
		protected Label lblMsg;
	}
}
