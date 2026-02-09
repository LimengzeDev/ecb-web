using System;
using System.Web;
using System.Web.Http;
using System.Web.Security;
using OA.BLL;
using OA.Common;
using OA.Common.DEncrypt;
using OA.Model;
using OA.Modules;

namespace OA.WebApi
{
	// Token: 0x0200000F RID: 15
	public class LoginController : ApiController
	{
		// Token: 0x06000091 RID: 145 RVA: 0x00003D54 File Offset: 0x00001F54
		[HttpGet]
		public LoginModel GetLoginStatus()
		{
			if (base.User.Identity.IsAuthenticated && HttpContext.Current.Request.Cookies["AdminUName"] != null)
			{
				this.lm.Status = 1;
				this.lm.Message = "";
				this.lm.ReturnUri = "/admin/index.aspx";
			}
			else
			{
				this.lm.Status = 0;
				this.lm.Message = "";
				this.lm.ReturnUri = "";
			}
			return this.lm;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00003DF0 File Offset: 0x00001FF0
		[HttpPost]
		public LoginModel Login(UserLogin u)
		{
			this.lm = new LoginModel();
			try
			{
				string text = DataSecurity.FilterSqlKeyword(u.logonId);
				string text2 = DataSecurity.FilterSqlKeyword(u.password_rsainput);
				if (text == "" || text2 == "")
				{
					this.lm.Message = "消息：用户名和密码不能为空！";
					this.lm.Status = 0;
				}
				else if (!base.User.Identity.IsAuthenticated)
				{
					MembershipUser user = Membership.GetUser(text);
					if (user == null)
					{
						this.lm.Message = "消息：无效的登录名！";
						this.lm.Status = 0;
					}
					else if (user.IsLockedOut)
					{
						this.lm.Message = "消息：此用户因为错误登录次数过多已被系统锁定！";
						this.lm.Status = 0;
					}
					else if (Membership.ValidateUser(text, text2))
					{
						string userId = user.ProviderUserKey.ToString();
						LogApp.addLogs(userId, LogApp.LogType.Login, text + " 登录系统", DateTime.Now.ToString(), DateTime.Now.ToString());
						this.blluser.AddLoginCount(userId, HttpContext.Current);
						DateTime expires = default(DateTime);
						if (u.remember_password)
						{
							expires = DateTime.Now.AddDays(14.0);
						}
						else
						{
							expires = DateTime.Now.AddHours(5.0);
						}
						FormsAuthentication.SetAuthCookie(text, true, FormsAuthentication.FormsCookiePath);
						FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1, text, DateTime.Now, expires.AddMinutes(-10.0), true, HttpContext.Current.Request.UserHostAddress, FormsAuthentication.FormsCookiePath);
						string value = FormsAuthentication.Encrypt(ticket);
						HttpCookie httpCookie = new HttpCookie(FormsAuthentication.FormsCookieName, value);
						httpCookie.HttpOnly = true;
						httpCookie.Path = FormsAuthentication.FormsCookiePath;
						httpCookie.Expires = expires;
						HttpContext.Current.Response.Cookies.Add(httpCookie);
						HttpCookie httpCookie2 = new HttpCookie("AdminUName");
						httpCookie2.Value = DESEncrypt.Encrypt(text);
						httpCookie2.Expires = expires;
						HttpContext.Current.Response.Cookies.Add(httpCookie2);
						this.lm.Status = 1;
						this.lm.Message = "";
						this.lm.ReturnUri = "/admin/index.aspx";
					}
					else
					{
						this.lm.Message = "消息：登录验证失败，请确定用户名和密码是否正确！";
					}
				}
			}
			catch (Exception ex)
			{
				this.lm.Message = "登录失败：" + ex.Message;
			}
			return this.lm;
		}

		// Token: 0x04000049 RID: 73
		private OA.BLL.OA_UserInfo blluser = new OA.BLL.OA_UserInfo();

		// Token: 0x0400004A RID: 74
		private OA.Model.OA_UserInfo modeluser = new OA.Model.OA_UserInfo();

		// Token: 0x0400004B RID: 75
		private LoginModel lm = new LoginModel();
	}
}
