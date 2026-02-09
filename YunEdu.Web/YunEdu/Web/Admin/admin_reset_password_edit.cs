using System;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using log4net;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin
{
	// Token: 0x020000AD RID: 173
	public class admin_reset_password_edit : Page
	{
		// Token: 0x06000446 RID: 1094 RVA: 0x0004EBE4 File Offset: 0x0004CDE4
		protected void Page_Load(object sender, EventArgs e)
		{
			this._strUserName = base.Request.QueryString["UserName"];
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0004EC04 File Offset: 0x0004CE04
		protected void btnConfirm_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this._strUserName))
			{
				MessageBox.Show(this, "修改失败，用户不存在！");
				return;
			}
			string text = DESEncrypt.Decrypt(this._strUserName);
			if (string.IsNullOrEmpty(text))
			{
				MessageBox.Show(this, "修改失败，用户不存在！");
				return;
			}
			MembershipUser user = Membership.GetUser(text);
			if (user == null)
			{
				MessageBox.Show(this, "修改失败，用户不存在！");
				return;
			}
			if (this.txtNewPwd.Text.Trim().Equals(this.txtNewPwdConfirm.Text.Trim()))
			{
				aspnet_Users aspnet_Users = new aspnet_Users();
				if (aspnet_Users.ResetPassword(user.UserName, this.txtNewPwdConfirm.Text.Trim()))
				{
					this.lblInfo.Text = "修改成功！";
				}
				else
				{
					this.lblInfo.Text = "修改失败！";
				}
				admin_reset_password_edit.log.Info(string.Format("重置账号密码" + this.lblInfo.Text + "\r\nIP地址：{0} 账号：{1}\r\n时间：{2}", this.GetHostAddress(), user.UserName, DateTime.Now.ToString()));
				this.success.Visible = true;
				this.resetPwd.Visible = false;
				return;
			}
			MessageBox.Show(this, "两次填写的密码不一样，请重新填写！");
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0004ED3C File Offset: 0x0004CF3C
		public string GetHostAddress()
		{
			string text = HttpContext.Current.Request.UserHostAddress;
			if (string.IsNullOrEmpty(text))
			{
				text = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
			}
			if (!string.IsNullOrEmpty(text) && this.CheckIP(text))
			{
				return text;
			}
			return "127.0.0.1";
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0004ED93 File Offset: 0x0004CF93
		public bool CheckIP(string ip)
		{
			return Regex.IsMatch(ip, "^((2[0-4]\\d|25[0-5]|[01]?\\d\\d?)\\.){3}(2[0-4]\\d|25[0-5]|[01]?\\d\\d?)$");
		}

		// Token: 0x0400087C RID: 2172
		private string _strUserName = string.Empty;

		// Token: 0x0400087D RID: 2173
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

		// Token: 0x0400087E RID: 2174
		protected HtmlForm form1;

		// Token: 0x0400087F RID: 2175
		protected HtmlGenericControl resetPwd;

		// Token: 0x04000880 RID: 2176
		protected TextBox txtNewPwd;

		// Token: 0x04000881 RID: 2177
		protected TextBox txtNewPwdConfirm;

		// Token: 0x04000882 RID: 2178
		protected Button btnConfirm;

		// Token: 0x04000883 RID: 2179
		protected HtmlGenericControl success;

		// Token: 0x04000884 RID: 2180
		protected Label lblInfo;
	}
}
