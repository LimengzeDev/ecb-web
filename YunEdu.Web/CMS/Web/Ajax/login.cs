using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace CMS.Web.Ajax
{
	// Token: 0x020001EA RID: 490
	public class login : Page
	{
		// Token: 0x06000E3D RID: 3645 RVA: 0x0012BED0 File Offset: 0x0012A0D0
		protected void Page_Load(object sender, EventArgs e)
		{
			string s;
			if (!string.IsNullOrEmpty(HttpContext.Current.Request["username"]))
			{
				string text = HttpContext.Current.Request["username"].ToString().Trim();
				string password = HttpContext.Current.Request["userpwd"].ToString().Trim();
				string text2 = HttpContext.Current.Request["LoginStyle"].ToString().Trim();
				if (text2.Equals("1") || text2.Equals("3"))
				{
					if (Membership.ValidateUser(text, password))
					{
						MembershipUser user = Membership.GetUser(text);
						if (GetRecordByPageOrder.GetCount("train_newusers", "userid='" + user.ProviderUserKey.ToString() + "'", null) > 0 || user.UserName.Contains("t"))
						{
							FormsAuthentication.SetAuthCookie(text, true, FormsAuthentication.FormsCookiePath);
							FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1, text, DateTime.Now, DateTime.Now.AddDays(7.0), false, text);
							new FormsIdentity(ticket);
							HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket));
							base.Response.Cookies.Add(cookie);
							if (user != null)
							{
								this.Session["UserId"] = user.ProviderUserKey.ToString();
								this.Session["UserName"] = text;
								HttpCookie httpCookie = new HttpCookie("UserId", user.ProviderUserKey.ToString());
								httpCookie.Expires = DateTime.MaxValue;
								base.Response.Cookies.Add(httpCookie);
								HttpCookie httpCookie2 = new HttpCookie("UserName", text);
								httpCookie2.Expires = DateTime.MaxValue;
								base.Response.Cookies.Add(httpCookie2);
								FormsAuthentication.SetAuthCookie(text, true);
								s = "[{'Login':'1','UserName':'" + user.UserName + "','ErrCode':'0'}]";
							}
							else
							{
								s = "[{'Login':'1','UserName':'" + user.UserName + "','ErrCode':'2'}]";
							}
						}
						else
						{
							s = "[{'Login':'-3','UserName':'','ErrCode':'1'}]";
						}
					}
					else
					{
						s = "[{'Login':'0','UserName':'','ErrCode':'1'}]";
					}
				}
				else
				{
					YunEdu.Model.UserInfos userInfos = new YunEdu.Model.UserInfos();
					YunEdu.BLL.UserInfos userInfos2 = new YunEdu.BLL.UserInfos();
					userInfos = userInfos2.GetModelByIdCard(DESEncrypt.Encrypt(text.ToUpper()));
					if (userInfos != null)
					{
						if (Membership.ValidateUser(userInfos.UserNo, password))
						{
							MembershipUser user2 = Membership.GetUser(userInfos.UserNo);
							if (GetRecordByPageOrder.GetCount("train_newusers", "userid='" + user2.ProviderUserKey.ToString() + "'", null) > 0 || base.User.IsInRole("Admin") || base.User.IsInRole("Administrator") || base.User.IsInRole("Visitors"))
							{
								FormsAuthentication.SetAuthCookie(userInfos.UserNo, true, FormsAuthentication.FormsCookiePath);
								FormsAuthenticationTicket ticket2 = new FormsAuthenticationTicket(1, userInfos.UserNo, DateTime.Now, DateTime.Now.AddMinutes(60.0), false, userInfos.UserNo);
								new FormsIdentity(ticket2);
								HttpCookie cookie2 = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket2));
								base.Response.Cookies.Add(cookie2);
								if (user2 != null)
								{
									this.Session["UserId"] = user2.ProviderUserKey.ToString();
									this.Session["UserName"] = userInfos.UserNo;
									HttpCookie httpCookie3 = new HttpCookie("UserId", user2.ProviderUserKey.ToString());
									httpCookie3.Expires = DateTime.MaxValue;
									base.Response.Cookies.Add(httpCookie3);
									HttpCookie httpCookie4 = new HttpCookie("UserName", userInfos.UserNo);
									httpCookie4.Expires = DateTime.MaxValue;
									base.Response.Cookies.Add(httpCookie4);
									FormsAuthentication.SetAuthCookie(userInfos.UserNo, true);
									s = "[{'Login':'1','UserName':'" + userInfos.UserNo + "','ErrCode':'0'}]";
								}
								else
								{
									s = "[{'Login':'1','UserName':'" + userInfos.UserNo + "','ErrCode':'2'}]";
								}
							}
							else
							{
								s = "[{'Login':'-3','UserName':'','ErrCode':'1'}]";
							}
						}
						else
						{
							s = "[{'Login':'0','UserName':'','ErrCode':'1'}]";
						}
					}
					else
					{
						s = "[{'Login':'0','UserName':'','ErrCode':'1'}]";
					}
				}
			}
			else
			{
				s = "[{'Login':'0','UserName':'','ErrCode':'0'}]";
			}
			base.Response.Clear();
			base.Response.Write(s);
			base.Response.End();
		}

		// Token: 0x04001E36 RID: 7734
		protected HtmlForm form1;
	}
}
