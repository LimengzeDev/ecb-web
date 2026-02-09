using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Ajax
{
	// Token: 0x020001E5 RID: 485
	public class UserCommon : Page
	{
		// Token: 0x06000E31 RID: 3633 RVA: 0x0012A977 File Offset: 0x00128B77
		public UserCommon()
		{
			base.PreInit += this.UserCommon_PreInit;
			base.Error += this.UserCommon_Error;
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x0012A9A3 File Offset: 0x00128BA3
		private void UserCommon_Error(object sender, EventArgs e)
		{
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x0012A9A5 File Offset: 0x00128BA5
		private void UserCommon_PreInit(object sender, EventArgs e)
		{
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000E34 RID: 3636 RVA: 0x0012A9A8 File Offset: 0x00128BA8
		public MembershipUser MyUser
		{
			get
			{
				if (base.User.Identity.IsAuthenticated)
				{
					return Membership.GetUser();
				}
				if (this.Session["UserId"] != null)
				{
					if (this.Session["UserId"].ToString().Equals(""))
					{
						return null;
					}
					return Membership.GetUser(new Guid(this.Session["UserId"].ToString()));
				}
				else
				{
					if (base.Request.Cookies["UserId"] == null)
					{
						return null;
					}
					if (base.Request.Cookies["UserId"].Value.ToString().Equals(""))
					{
						return null;
					}
					MembershipUser user = Membership.GetUser(new Guid(base.Request.Cookies["UserId"].Value.ToString()));
					if (user != null)
					{
						YunEdu.Model.UserInfos userInfos = new YunEdu.Model.UserInfos();
						YunEdu.BLL.UserInfos userInfos2 = new YunEdu.BLL.UserInfos();
						userInfos = userInfos2.GetModelByUserId(new Guid(user.ProviderUserKey.ToString()));
						if (userInfos != null)
						{
							try
							{
								string password = DESEncrypt.Decrypt(userInfos.UserPwd);
								Membership.ValidateUser(userInfos.UserNo, password);
								FormsAuthentication.SetAuthCookie(userInfos.UserNo, true, FormsAuthentication.FormsCookiePath);
								FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1, userInfos.UserNo, DateTime.Now, DateTime.Now.AddDays(7.0), false, userInfos.UserNo);
								new FormsIdentity(ticket);
								HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket));
								base.Response.Cookies.Add(cookie);
							}
							catch (Exception)
							{
							}
						}
					}
					return user;
				}
			}
		}
	}
}
