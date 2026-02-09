using System;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using OA.Common;
using OA.Modules;
using OA.SSO;

namespace OA.Web.oa
{
	// Token: 0x020000FB RID: 251
	public class LogOut : Page
	{
		// Token: 0x060005D5 RID: 1493 RVA: 0x000738D4 File Offset: 0x00071AD4
		protected void Page_Load(object sender, EventArgs e)
		{
			try
			{
				if (base.User.Identity.IsAuthenticated)
				{
					string userId = Membership.GetUser(base.User.Identity.Name).ProviderUserKey.ToString();
					OA.Modules.LogApp.addLogs(userId, OA.Modules.LogApp.LogType.Login, "退出登录", DateTime.Now.ToString(), DateTime.Now.ToString());
				}
				FormsAuthentication.SignOut();
				this.Session.Clear();
				int count = base.Request.Cookies.Count;
				for (int i = 0; i < count; i++)
				{
					string name = base.Request.Cookies[i].Name;
					HttpCookie httpCookie = new HttpCookie(name);
					httpCookie.Expires = DateTime.Now.AddDays(-1.0);
					base.Response.Cookies.Add(httpCookie);
				}
				bool isOpenSSO = AppConnection.GetOauth(base.Request.Url.Authority.ToLower()).IsOpenSSO;
				if (isOpenSSO)
				{
					if (string.IsNullOrEmpty(base.Request.QueryString["z"]))
					{
						string ssologoutPath = AppConnection.GetOauth(base.Request.Url.Authority.ToLower()).SSOLogoutPath;
						string s = ConfigurationManager.AppSettings["MasterDomain"];
						string text = base.Request.QueryString["e"];
						string text2 = ssologoutPath + "?ReturnUrl=" + base.Server.UrlEncode(s) + "/oa/";
						if (!string.IsNullOrWhiteSpace(text))
						{
							text2 = text2 + "&e=" + text;
						}
						base.Response.Redirect(text2, false);
						base.Response.End();
					}
				}
				else
				{
					base.Response.Redirect("~/login.html", false);
					base.Response.End();
				}
			}
			catch (Exception ex)
			{
				MessageBox.ShowAndRedirect(this, "非法的退出请求：" + ex.Message, "login.aspx");
			}
		}

		// Token: 0x04000B04 RID: 2820
		protected HtmlForm form1;
	}
}
