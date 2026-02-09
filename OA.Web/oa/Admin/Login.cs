using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common.DEncrypt;
using OA.Model;
using OA.Modules;
using OA.SSO;

namespace OA.Web.oa.Admin
{
	// Token: 0x02000073 RID: 115
	public class Login : Page
	{
		// Token: 0x060002A3 RID: 675 RVA: 0x0003564C File Offset: 0x0003384C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.is_use_sso = AppConnection.GetOauth(base.Request.Url.Authority.ToLower()).IsOpenSSO;
				if (base.User.Identity.IsAuthenticated && base.Request.Cookies["AdminUName"] != null)
				{
					base.Response.Redirect("/oa/Admin/index.aspx");
					return;
				}
				if (this.is_use_sso)
				{
					base.Response.Redirect("~/AuthorizeLogin.aspx", true);
				}
			}
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x000356DC File Offset: 0x000338DC
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string text = "";
			bool flag = false;
			try
			{
				string text2 = this.loginName.Value.Trim();
				string text3 = this.loginPwd.Value.Trim();
				if (text2 == "" || text3 == "")
				{
					text = "消息：用户名和密码不能为空！";
				}
				else if (!base.User.Identity.IsAuthenticated)
				{
					MembershipUser user = Membership.GetUser(text2);
					if (user == null)
					{
						text = "消息：无效的登录名！";
					}
					else if (user.IsLockedOut)
					{
						text = "消息：此用户因为错误登录次数过多已被系统锁定！";
					}
					else if (Membership.ValidateUser(text2, text3))
					{
						flag = true;
						string userId = user.ProviderUserKey.ToString();
						OA.Modules.LogApp.addLogs(userId, OA.Modules.LogApp.LogType.Login, text2 + " 登录系统", DateTime.Now.ToString(), DateTime.Now.ToString());
						this.blluser.AddLoginCount(userId, this);
						DateTime expires = default(DateTime);
						if (base.Request.Form["remember"] == "true")
						{
							expires = DateTime.Now.AddDays(14.0);
						}
						else
						{
							expires = DateTime.Now.AddHours(5.0);
						}
						FormsAuthentication.SetAuthCookie(text2, true, FormsAuthentication.FormsCookiePath);
						FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1, text2, DateTime.Now, expires.AddMinutes(-10.0), true, base.Request.UserHostAddress, FormsAuthentication.FormsCookiePath);
						string value = FormsAuthentication.Encrypt(ticket);
						HttpCookie httpCookie = new HttpCookie(FormsAuthentication.FormsCookieName, value);
						httpCookie.HttpOnly = true;
						httpCookie.Path = FormsAuthentication.FormsCookiePath;
						httpCookie.Expires = expires;
						base.Response.Cookies.Add(httpCookie);
						HttpCookie httpCookie2 = new HttpCookie("AdminUName");
						httpCookie2.Value = DESEncrypt.Encrypt(text2);
						httpCookie2.Expires = expires;
						base.Response.Cookies.Add(httpCookie2);
						this.Session["AdminUName"] = text2;
					}
					else
					{
						text = "消息：登录验证失败，请确定用户名和密码是否正确！";
					}
				}
			}
			catch (Exception ex)
			{
				text = "登录失败：" + ex.Message;
			}
			finally
			{
				if (!flag)
				{
					this.lblText.Text = text;
				}
				else
				{
					base.Response.Redirect("index.aspx");
				}
			}
		}

		// Token: 0x040005CD RID: 1485
		private bool is_use_sso;

		// Token: 0x040005CE RID: 1486
		private OA.BLL.OA_UserInfo blluser = new OA.BLL.OA_UserInfo();

		// Token: 0x040005CF RID: 1487
		private OA.Model.OA_UserInfo modeluser = new OA.Model.OA_UserInfo();

		// Token: 0x040005D0 RID: 1488
		protected HtmlForm form1;

		// Token: 0x040005D1 RID: 1489
		protected HtmlInputText loginName;

		// Token: 0x040005D2 RID: 1490
		protected HtmlInputPassword loginPwd;

		// Token: 0x040005D3 RID: 1491
		protected HtmlInputCheckBox remember;

		// Token: 0x040005D4 RID: 1492
		protected Label lblText;

		// Token: 0x040005D5 RID: 1493
		protected Button btnSubmit;
	}
}
