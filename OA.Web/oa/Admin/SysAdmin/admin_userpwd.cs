using System;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Common.DEncrypt;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.SysAdmin
{
	// Token: 0x020000A7 RID: 167
	public class admin_userpwd : AdminCommonJC
	{
		// Token: 0x0600036C RID: 876 RVA: 0x00041822 File Offset: 0x0003FA22
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00041824 File Offset: 0x0003FA24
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

		// Token: 0x04000813 RID: 2067
		private OA.BLL.OA_UserInfo blluserinfo = new OA.BLL.OA_UserInfo();

		// Token: 0x04000814 RID: 2068
		private OA.Model.OA_UserInfo modeluserinfo = new OA.Model.OA_UserInfo();

		// Token: 0x04000815 RID: 2069
		protected HtmlForm form1;

		// Token: 0x04000816 RID: 2070
		protected Literal Literal1;

		// Token: 0x04000817 RID: 2071
		protected HtmlInputPassword txtOldPwd;

		// Token: 0x04000818 RID: 2072
		protected HtmlInputPassword txtNewPwd;

		// Token: 0x04000819 RID: 2073
		protected HtmlInputPassword txtRePwd;

		// Token: 0x0400081A RID: 2074
		protected Button btnSubmit;
	}
}
