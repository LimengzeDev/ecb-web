using System;
using System.Drawing;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000023 RID: 35
	public class user_upd_password : AdminCommonJC
	{
		// Token: 0x060000C1 RID: 193 RVA: 0x0000B3D8 File Offset: 0x000095D8
		protected void Page_Load(object sender, EventArgs e)
		{
			string domainName = DESEncrypt.Encrypt(base.Request.Url.Authority.ToLower(), "Xue@Yun%66");
			YunEdu.BLL.JC_Config jc_Config = new YunEdu.BLL.JC_Config();
			YunEdu.Model.JC_Config model = jc_Config.GetModel(base.modelAreaUser.ColumnID, domainName);
			if (model != null)
			{
				if (!model.IsEnabledModifyPwd)
				{
					throw new Exception("系统设置不允许修改密码！");
				}
			}
			else
			{
				model = jc_Config.GetModel(base.modelAreaUser.ColumnPath, domainName);
				if (model != null && !model.IsEnabledModifyPwd)
				{
					throw new Exception("系统设置不允许修改密码！");
				}
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000B460 File Offset: 0x00009660
		protected void Button1_Click(object sender, EventArgs e)
		{
			try
			{
				this.lblMsg.ForeColor = Color.Red;
				string text = this.TextBox1.Text.Trim();
				string text2 = this.TextBox2.Text.Trim();
				string b = this.TextBox3.Text.Trim();
				if (text2 != b)
				{
					this.lblMsg.Text = "两次输入的密码必须一致！";
				}
				else if (text2 == text)
				{
					this.lblMsg.Text = "新密码不能和旧密码相同！";
				}
				else
				{
					MembershipUser user = Membership.GetUser(base.User.Identity.Name);
					if (user == null)
					{
						throw new Exception("登录超时，请重新登录！");
					}
					if (user.IsLockedOut)
					{
						this.lblMsg.Text = "您帐户已被系统锁定！";
					}
					else if (user.ChangePassword(text, text2))
					{
						YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
						YunEdu.Model.aspnet_Membership aspnet_Membership2 = new YunEdu.Model.aspnet_Membership();
						aspnet_Membership2 = aspnet_Membership.GetModel(new Guid(base.UserId));
						aspnet_Membership2.DPassword = DESEncrypt.Encrypt(text2, "t@oZh1#888~");
						aspnet_Membership.Update(aspnet_Membership2);
						this.lblMsg.ForeColor = Color.Green;
						this.lblMsg.Text = "密码修改成功！";
						this.btnColse.Visible = true;
						this.btnColse.Enabled = true;
					}
					else
					{
						this.lblMsg.Text = "密码修改失败：请确定您的旧密码输入无误！";
					}
				}
			}
			catch (Exception ex)
			{
				this.lblMsg.Text = "密码修改失败：" + ex.Message;
			}
		}

		// Token: 0x04000212 RID: 530
		protected HtmlForm form1;

		// Token: 0x04000213 RID: 531
		protected TextBox TextBox1;

		// Token: 0x04000214 RID: 532
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000215 RID: 533
		protected TextBox TextBox2;

		// Token: 0x04000216 RID: 534
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04000217 RID: 535
		protected RegularExpressionValidator RegularExpressionValidator1;

		// Token: 0x04000218 RID: 536
		protected CompareValidator CompareValidator2;

		// Token: 0x04000219 RID: 537
		protected TextBox TextBox3;

		// Token: 0x0400021A RID: 538
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x0400021B RID: 539
		protected CompareValidator CompareValidator1;

		// Token: 0x0400021C RID: 540
		protected Button Button1;

		// Token: 0x0400021D RID: 541
		protected Button btnColse;

		// Token: 0x0400021E RID: 542
		protected Label lblMsg;
	}
}
