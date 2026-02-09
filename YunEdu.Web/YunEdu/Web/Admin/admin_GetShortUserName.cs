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
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x020000A9 RID: 169
	public class admin_GetShortUserName : Page
	{
		// Token: 0x0600041A RID: 1050 RVA: 0x000490EF File Offset: 0x000472EF
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (!string.IsNullOrEmpty(base.Request.QueryString["UserName"]))
				{
					return;
				}
				this.lblInfo.Text = "用户不存在！";
			}
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00049128 File Offset: 0x00047328
		private void GetShorUserName(string userName)
		{
			MembershipUser user = Membership.GetUser(userName);
			if (user == null)
			{
				this.lblInfo.Text = "用户不存在！";
				return;
			}
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			YunEdu.Model.aspnet_Users model = aspnet_Users.GetModel(new Guid(user.ProviderUserKey.ToString()));
			if (model != null)
			{
				if (string.IsNullOrEmpty(model.MobileAlias))
				{
					this.lblInfo.Text = "该用户未设置短号！";
				}
				else
				{
					this.lblInfo.Text = "用户短号为：" + model.MobileAlias;
				}
				admin_GetShortUserName.log.Info(string.Format("获取账号短号\r\nIP地址：{0}\r\n账号：{1}\r\n时间：{2}", this.GetHostAddress(), user.UserName, DateTime.Now.ToString()));
				return;
			}
			this.lblInfo.Text = "未找到该用户！";
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x000491F4 File Offset: 0x000473F4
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

		// Token: 0x0600041D RID: 1053 RVA: 0x0004924B File Offset: 0x0004744B
		public bool CheckIP(string ip)
		{
			return Regex.IsMatch(ip, "^((2[0-4]\\d|25[0-5]|[01]?\\d\\d?)\\.){3}(2[0-4]\\d|25[0-5]|[01]?\\d\\d?)$");
		}

		// Token: 0x0400083C RID: 2108
		private static ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

		// Token: 0x0400083D RID: 2109
		protected HtmlForm form1;

		// Token: 0x0400083E RID: 2110
		protected Label lblInfo;
	}
}
