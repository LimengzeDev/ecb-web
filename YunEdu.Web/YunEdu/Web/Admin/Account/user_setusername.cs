using System;
using System.Drawing;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000022 RID: 34
	public class user_setusername : AdminCommonJC
	{
		// Token: 0x060000BE RID: 190 RVA: 0x0000B22C File Offset: 0x0000942C
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000B230 File Offset: 0x00009430
		protected void btnSet_Click(object sender, EventArgs e)
		{
			try
			{
				YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
				YunEdu.Model.aspnet_Membership aspnet_Membership2 = new YunEdu.Model.aspnet_Membership();
				Guid userId = new Guid(base.UserId);
				this.lblMsg.ForeColor = Color.Red;
				string text = this.txtShortUserName.Text.Trim();
				string text2 = this.txtVerify.Text.Trim().ToLower();
				if (string.IsNullOrEmpty(text))
				{
					this.lblMsg.Text = "请输入个性化登录名！";
				}
				else if (text.Length < 6 || text.Length > 16)
				{
					this.lblMsg.Text = "个性化登录名长度为6-16位！";
				}
				else if (string.IsNullOrEmpty(text2))
				{
					this.lblMsg.Text = "请输入验证码！";
				}
				else if (text2 != DESEncrypt.Decrypt(base.Request.Cookies["ckcode"].Value))
				{
					this.lblMsg.Text = "验证码不正确！";
				}
				else if (aspnet_Membership.Exists(userId, text))
				{
					this.lblMsg.Text = string.Format("个性化登录名：{0} 已使用，请重新输入！", text);
				}
				else
				{
					aspnet_Membership2 = aspnet_Membership.GetModel(userId);
					aspnet_Membership2.AliasAccount = text;
					if (aspnet_Membership.Update(aspnet_Membership2))
					{
						this.lblMsg.Text = "个性化登录名设置成功!";
						MessageBox.ResponseScript(this, "alert(\"个性化登录名设置成功，您可以使用它登录系统！\");parent.layer.close(parent.layer_index);");
					}
					else
					{
						this.lblMsg.Text = "个性化登录名设置失败!";
					}
				}
			}
			catch (Exception ex)
			{
				this.lblMsg.Text = "个性化登录名设置失败：" + ex.Message;
			}
		}

		// Token: 0x0400020D RID: 525
		protected HtmlForm form1;

		// Token: 0x0400020E RID: 526
		protected TextBox txtShortUserName;

		// Token: 0x0400020F RID: 527
		protected TextBox txtVerify;

		// Token: 0x04000210 RID: 528
		protected Button btnSet;

		// Token: 0x04000211 RID: 529
		protected Label lblMsg;
	}
}
