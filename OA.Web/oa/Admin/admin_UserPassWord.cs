using System;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Common.DEncrypt;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin
{
	// Token: 0x0200001D RID: 29
	public class admin_UserPassWord : AdminCommonJC
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x00017603 File Offset: 0x00015803
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00017608 File Offset: 0x00015808
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string value = this.txtOldPwd.Value;
			string value2 = this.txtNewPwd.Value;
			string value3 = this.txtRePwd.Value;
			try
			{
				if (string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace(value2) || string.IsNullOrWhiteSpace(value3))
				{
					MessageBox.Show(this, "密码必须输入");
				}
				else if (value2 != value3)
				{
					MessageBox.Show(this, "两次输入的密码必须一致");
				}
				else
				{
					MembershipUser user = Membership.GetUser(base.User.Identity.Name);
					if (user == null)
					{
						MessageBox.ShowAndRedirect(this, "登录超时", "login.aspx");
					}
					else if (user.IsLockedOut)
					{
						MessageBox.Show(this, "您帐户已被系统锁定！");
					}
					else if (user.ChangePassword(value, value2))
					{
						this.modeluserinfo = this.blluserinfo.GetModel(new Guid(user.ProviderUserKey.ToString()));
						this.modeluserinfo.UserPwd = DESEncrypt.Encrypt(value2);
						this.blluserinfo.Update(this.modeluserinfo);
						MessageBox.Show(this, "密码修改成功！");
					}
					else
					{
						MessageBox.Show(this, "密码修改失败，请确定您的旧密码输入无误！");
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this.Page, ex.Message);
			}
		}

		// Token: 0x0400009D RID: 157
		private OA.BLL.OA_UserInfo blluserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x0400009E RID: 158
		private OA.Model.OA_UserInfo modeluserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x0400009F RID: 159
		protected HtmlForm form1;

		// Token: 0x040000A0 RID: 160
		protected Literal Literal1;

		// Token: 0x040000A1 RID: 161
		protected HtmlInputPassword txtOldPwd;

		// Token: 0x040000A2 RID: 162
		protected HtmlInputPassword txtNewPwd;

		// Token: 0x040000A3 RID: 163
		protected HtmlInputPassword txtRePwd;

		// Token: 0x040000A4 RID: 164
		protected Button btnSubmit;
	}
}
