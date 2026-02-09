using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x02000028 RID: 40
	public class AdminCommon : Page
	{
		// Token: 0x060000D6 RID: 214 RVA: 0x0000C180 File Offset: 0x0000A380
		public AdminCommon()
		{
			base.PreInit += this.AdminCommon_PreInit;
			base.Error += this.AdminCommon_Error;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000C1E3 File Offset: 0x0000A3E3
		private void AdminCommon_Error(object sender, EventArgs e)
		{
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000C1E8 File Offset: 0x0000A3E8
		private void AdminCommon_PreInit(object sender, EventArgs e)
		{
			if (base.Request.QueryString["userno"] != null)
			{
				this._userNo = base.Request.QueryString["userno"].ToString();
			}
			if (base.Request.QueryString["pwd"] != null)
			{
				this._pwd = base.Request.QueryString["pwd"].ToString();
			}
			if (!this._userNo.Equals("") && !this._pwd.Equals(""))
			{
				string userNo = this._userNo;
				string password = "";
				try
				{
					password = DESEncrypt.Decrypt(this._pwd);
				}
				catch (Exception)
				{
					base.Response.Redirect("/error.aspx?id=701");
				}
				if (Membership.ValidateUser(userNo, password))
				{
					this._users = Membership.GetUser(userNo);
					FormsAuthentication.SetAuthCookie(userNo, true, FormsAuthentication.FormsCookiePath);
					FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1, userNo, DateTime.Now, DateTime.Now.AddDays(14.0), false, userNo);
					new FormsIdentity(ticket);
					HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket));
					base.Response.Cookies.Add(cookie);
					this.Session["UserId"] = this._users.ProviderUserKey.ToString();
					this.Session["UserName"] = userNo;
					HttpCookie httpCookie = new HttpCookie("UserId", this._users.ProviderUserKey.ToString());
					httpCookie.Expires = DateTime.MaxValue;
					base.Response.Cookies.Add(httpCookie);
					HttpCookie httpCookie2 = new HttpCookie("UserName", userNo);
					httpCookie2.Expires = DateTime.MaxValue;
					base.Response.Cookies.Add(httpCookie2);
					FormsAuthentication.SetAuthCookie(userNo, true);
					this._modelUserInfo = this.bllUserInfo.GetModelByUserId(new Guid(this._users.ProviderUserKey.ToString()));
					if (this._modelUserInfo != null)
					{
						this._modelAreaUser = this.bllArea.GetModel(this._modelUserInfo.ColumnId);
						return;
					}
				}
				else
				{
					base.Response.Redirect("/error.aspx?id=101");
				}
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x0000C438 File Offset: 0x0000A638
		// (set) Token: 0x060000DA RID: 218 RVA: 0x0000C440 File Offset: 0x0000A640
		public YunEdu.Model.UserInfos MyModelUserInfo
		{
			get
			{
				return this._modelUserInfo;
			}
			set
			{
				this._modelUserInfo = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x060000DB RID: 219 RVA: 0x0000C44C File Offset: 0x0000A64C
		// (set) Token: 0x060000DC RID: 220 RVA: 0x0000C579 File Offset: 0x0000A779
		public YunEdu.Model.BM_Areas modelAreaUser
		{
			get
			{
				if (this._modelAreaUser != null)
				{
					return this._modelAreaUser;
				}
				if (!base.User.Identity.IsAuthenticated)
				{
					return null;
				}
				if (!base.User.IsInRole("Organizations"))
				{
					if (base.User.IsInRole("Teacher"))
					{
						this._modelUserInfo = this.bllUserInfo.GetModelByUserId(new Guid(this.MyUser.ProviderUserKey.ToString()));
						if (this._modelUserInfo != null)
						{
							this._modelAreaUser = this.bllArea.GetModel(this._modelUserInfo.ColumnId);
						}
					}
					else
					{
						this._modelAreaUser = this.bllArea.GetModelByUserName(this.MyUser.UserName.ToLower().Replace("t", ""));
					}
				}
				else
				{
					string text = this.MyUser.UserName.ToLower().Replace("jg", "");
					text = text.Substring(0, text.IndexOf('-'));
					this._modelAreaUser = this.bllArea.GetModelByUserName(text);
				}
				if (this._modelAreaUser != null)
				{
					return this._modelAreaUser;
				}
				return null;
			}
			set
			{
				this._modelAreaUser = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x060000DD RID: 221 RVA: 0x0000C584 File Offset: 0x0000A784
		public MembershipUser MyUser
		{
			get
			{
				if (this._users != null)
				{
					return this._users;
				}
				if (base.User.Identity.IsAuthenticated)
				{
					this._users = Membership.GetUser();
					return this._users;
				}
				if (this.Session["UserId"] != null)
				{
					if (this.Session["UserId"].ToString().Equals(""))
					{
						return null;
					}
					this._users = Membership.GetUser(new Guid(this.Session["UserId"].ToString()));
					return this._users;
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
					this._users = Membership.GetUser(new Guid(base.Request.Cookies["UserId"].Value.ToString()));
					return this._users;
				}
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x060000DE RID: 222 RVA: 0x0000C6AC File Offset: 0x0000A8AC
		public string UserId
		{
			get
			{
				if (this.MyUser != null)
				{
					return this.MyUser.ProviderUserKey.ToString();
				}
				return Guid.Empty.ToString();
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060000DF RID: 223 RVA: 0x0000C6E5 File Offset: 0x0000A8E5
		public string UserName
		{
			get
			{
				if (this.MyUser != null)
				{
					return this.MyUser.UserName;
				}
				return "";
			}
		}

		// Token: 0x04000251 RID: 593
		public string _userNo = "";

		// Token: 0x04000252 RID: 594
		public string _pwd = "";

		// Token: 0x04000253 RID: 595
		private YunEdu.Model.BM_Areas _modelAreaUser;

		// Token: 0x04000254 RID: 596
		private MembershipUser _users;

		// Token: 0x04000255 RID: 597
		private YunEdu.Model.UserInfos _modelUserInfo;

		// Token: 0x04000256 RID: 598
		private YunEdu.BLL.UserInfos bllUserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000257 RID: 599
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();
	}
}
