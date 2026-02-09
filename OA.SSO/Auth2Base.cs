using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Principal;
using System.Threading;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Common.DEncrypt;

namespace OA.SSO
{
	// Token: 0x02000004 RID: 4
	public class Auth2Base : Page
	{
		// Token: 0x06000014 RID: 20 RVA: 0x000022D0 File Offset: 0x000004D0
		public Auth2Base()
		{
			base.PreInit += this.AuthBase_PreInit;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002334 File Offset: 0x00000534
		protected override void OnLoadComplete(EventArgs e)
		{
			if (base.User.Identity.IsAuthenticated)
			{
				HttpCookie httpCookie = base.Request.Cookies["tokenCookie"];
				HttpCookie httpCookie2 = base.Request.Cookies["refreshTime"];
				int num = 1;
				int.TryParse(ConfigurationManager.AppSettings["RefreshInterval"], out num);
				if (httpCookie != null && !string.IsNullOrWhiteSpace(httpCookie.Value) && httpCookie2 != null && !string.IsNullOrWhiteSpace(httpCookie2.Value) && DateTime.Parse(httpCookie2.Value).AddMinutes((double)num) < DateTime.Now)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					AppConnection.AppModel oauth = AppConnection.GetOauth(base.Request.Url.Authority.ToLower());
					this.sso_service_path = oauth.SSOServicePath;
					dictionary.Add("appKey", oauth.AppKey);
					dictionary.Add("appSecret", oauth.AppSecret);
					dictionary.Add("token", httpCookie.Value);
					HttpResponseMessage result = new System.Net.Http.HttpClient
					{
						BaseAddress = new Uri(this.sso_service_path),
						DefaultRequestHeaders = 
						{
							Accept = 
							{
								new MediaTypeWithQualityHeaderValue("application/json")
							}
						}
					}.PostAsJsonAsync("api/Refresh", dictionary).Result;
					if (result.IsSuccessStatusCode)
					{
						bool flag = false;
						string result2 = result.Content.ReadAsStringAsync().Result;
						bool.TryParse(result2, out flag);
						if (flag)
						{
							httpCookie2.Value = DateTime.Now.ToString();
							base.Response.Cookies.Add(httpCookie2);
						}
						else
						{
							base.Response.Redirect("~/logout.aspx", true);
						}
					}
				}
			}
			base.OnLoadComplete(e);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002510 File Offset: 0x00000710
		private void AuthBase_PreInit(object sender, EventArgs e)
		{
			if (!base.User.Identity.IsAuthenticated)
			{
				string text = this.Context.Request.QueryString["token"];
				if (string.IsNullOrEmpty(text))
				{
					string value = this.Context.Request.QueryString["errormsg"];
					AppConnection.AppModel oauth = AppConnection.GetOauth(base.Request.Url.Authority.ToLower());
					string ssologinPath = oauth.SSOLoginPath;
					if (string.IsNullOrEmpty(ssologinPath))
					{
						this.Session["SiteError"] = "登录错误：未找到教育云站点配置，请联系管理员。";
						base.Response.Redirect("/error.aspx", true);
						return;
					}
					if (string.IsNullOrWhiteSpace(value))
					{
						base.Response.Redirect(ssologinPath + "?ReturnUrl=" + base.Request.Url.AbsoluteUri, false);
						return;
					}
					base.Response.Redirect("/logout.aspx?e=error01", false);
					return;
				}
				else
				{
					string str = "";
					string server = string.IsNullOrEmpty(this.Context.Request.QueryString["server"]) ? "1" : this.Context.Request.QueryString["server"];
					bool flag = this.SignLogin(ref str, text, server);
					if (flag)
					{
						this.Session["SiteError"] = "登录错误：" + str;
						base.Response.Redirect("/error.aspx?id=-1", true);
						return;
					}
					if (!string.IsNullOrEmpty(base.Request.QueryString["return_url"]))
					{
						string url = base.Server.UrlDecode(base.Request.QueryString["return_url"]);
						base.Response.Redirect(url);
						return;
					}
					if (base.Request.Cookies["backUrl"] != null)
					{
						string value2 = base.Request.Cookies["backUrl"].Value;
						base.Response.Redirect(value2);
						return;
					}
					base.Response.Redirect("/oa/admin/index.aspx");
				}
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002730 File Offset: 0x00000930
		public bool SignLogin(ref string errorMsg, string token, string server)
		{
			AppConnection.AppModel oauth = AppConnection.GetOauth(base.Request.Url.Authority.ToLower());
			this.sso_service_path = oauth.SSOServicePath;
			bool result = false;
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("appKey", oauth.AppKey);
			dictionary.Add("appSecret", oauth.AppSecret);
			dictionary.Add("token", token);
			HttpResponseMessage result2 = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this.sso_service_path),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/Validate", dictionary).Result;
			if (result2.IsSuccessStatusCode)
			{
				string result3 = result2.Content.ReadAsStringAsync().Result;
				AuthResult authResult = JsonConvert.DeserializeObject<AuthResult>(result3);
				if (!string.IsNullOrWhiteSpace(authResult.ErrorMsg))
				{
					result = true;
					errorMsg = authResult.ErrorMsg;
				}
				else
				{
					if (string.IsNullOrEmpty(authResult.User.UserName))
					{
						result = true;
						errorMsg = "登录对象不存在";
						return result;
					}
					this.AddSiteCookies(new AuthUserModel
					{
						UserName = DataSecurity.ParseToBanJiao(authResult.User.UserName),
						Ticket = authResult.User.Ticket,
						Email = authResult.User.Email,
						RoleName = authResult.User.RoleName,
						TName = authResult.User.TName,
						Telephone = authResult.User.Telephone,
						UserPhoto = authResult.User.UserPhoto,
						ColumnID = authResult.User.ColumnID,
						ColumnPath = authResult.User.ColumnPath,
						TeachingSubject = authResult.User.TeachingSubject,
						IdCard = authResult.User.IdCard,
						XueDuan = authResult.User.XueDuan
					}, server);
				}
				return result;
			}
			result = true;
			errorMsg = "登录验证响应超时，请重试。";
			return result;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000294C File Offset: 0x00000B4C
		private void AddSiteCookies(AuthUserModel aum, string server)
		{
			DateTime dateTime = DateTime.Now.AddHours(20.0);
			FormsAuthentication.SetAuthCookie(aum.UserName, true, FormsAuthentication.FormsCookiePath);
			FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1, aum.UserName, DateTime.Now, dateTime, false, aum.UserName);
			new FormsIdentity(ticket);
			HttpCookie httpCookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket));
			httpCookie.HttpOnly = true;
			httpCookie.Path = FormsAuthentication.FormsCookiePath;
			this.Context.Response.Cookies.Add(httpCookie);
			HttpCookie httpCookie2 = new HttpCookie("tokenCookie");
			httpCookie2.Value = aum.Ticket;
			httpCookie2.Expires = dateTime;
			httpCookie.HttpOnly = true;
			this.Context.Response.Cookies.Add(httpCookie2);
			HttpCookie httpCookie3 = new HttpCookie("refreshTime");
			httpCookie3.Value = DateTime.Now.ToString();
			httpCookie3.Expires = dateTime;
			this.Context.Response.Cookies.Add(httpCookie3);
			HttpCookie httpCookie4 = new HttpCookie("AdminUName");
			httpCookie4.Value = aum.UserName;
			httpCookie4.Expires = dateTime;
			this.Context.Response.Cookies.Add(httpCookie4);
			HttpCookie httpCookie5 = new HttpCookie("LoginServer");
			httpCookie5.Value = server;
			httpCookie5.Expires = dateTime;
			this.Context.Response.Cookies.Add(httpCookie5);
			aspnet_RolesAuthority aspnet_RolesAuthority = new aspnet_RolesAuthority();
			aspnet_UsersAuthority aspnet_UsersAuthority = new aspnet_UsersAuthority();
			MembershipUser user = Membership.GetUser(aum.UserName);
			aspnet_Applications aspnet_Applications = new aspnet_Applications();
			Guid applicationId = aspnet_Applications.GetApplicationId();
			string text = user.ProviderUserKey.ToString();
			Guid userId = new Guid(text);
			HttpCookie httpCookie6 = new HttpCookie("UserId");
			httpCookie6.Value = DESEncrypt.Encrypt(text);
			httpCookie6.Expires = dateTime;
			base.Response.Cookies.Add(httpCookie6);
			string text2;
			if (aspnet_UsersAuthority.Exists(applicationId, userId))
			{
				text2 = aspnet_UsersAuthority.GetModel(applicationId, userId).ModuleStr;
			}
			else
			{
				text2 = aspnet_RolesAuthority.GetRoleAuthorityByUser(applicationId.ToString(), userId.ToString());
			}
			HttpCookie httpCookie7 = new HttpCookie("AuthorityStr");
			httpCookie7.Value = DESEncrypt.Encrypt(text2);
			httpCookie7.Expires = dateTime;
			base.Response.Cookies.Add(httpCookie7);
			if (this.Context.Session != null)
			{
				this.Context.Session.Add("UserName", aum.UserName);
				this.Context.Session.Add("AuthorityStr", DESEncrypt.Encrypt(text2));
			}
			aspnet_Roles aspnet_Roles = new aspnet_Roles();
			HttpCookie httpCookie8 = new HttpCookie("RolesName");
			DataSet roleList = aspnet_Roles.GetRoleList(applicationId.ToString(), userId.ToString(), aum.ColumnID.ToString());
			string text3 = "";
			string[] array = new string[roleList.Tables[0].Rows.Count];
			int num = 0;
			foreach (object obj in roleList.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				text3 = text3 + dataRow["RoleName"].ToString() + ",";
				array[num] = dataRow["RoleName"].ToString();
			}
			httpCookie8.Value = DESEncrypt.Encrypt(text3);
			httpCookie8.Expires = dateTime;
			base.Response.Cookies.Add(httpCookie8);
			string roleDesciption = aspnet_Roles.GetRoleDesciption(userId);
			if (string.IsNullOrEmpty(text3) && string.IsNullOrEmpty(roleDesciption))
			{
				this.Session["SiteError"] = "登录错误：该用户尚未配置OA系统角色，请联系管理员";
				base.Response.Redirect("/error.aspx?id=-1", true);
			}
			HttpCookie httpCookie9 = new HttpCookie("RolesDescription");
			httpCookie9.Value = DESEncrypt.Encrypt(roleDesciption);
			httpCookie9.Expires = dateTime;
			base.Response.Cookies.Add(httpCookie9);
			string text4 = aspnet_Roles.GetRoleLevel(applicationId, userId);
			if (text4 == null)
			{
				text4 = "";
			}
			HttpCookie httpCookie10 = new HttpCookie("RoleLevel");
			httpCookie10.Value = DESEncrypt.Encrypt(text4);
			httpCookie10.Expires = dateTime;
			base.Response.Cookies.Add(httpCookie10);
			GenericIdentity identity = new GenericIdentity(text, "Basic");
			GenericPrincipal genericPrincipal = new GenericPrincipal(identity, array);
			Thread.CurrentPrincipal = genericPrincipal;
			if (HttpContext.Current != null)
			{
				HttpContext.Current.User = genericPrincipal;
			}
			LogApp.addLogs(aum.UserName, LogApp.LogType.Login, aum.UserName + " 登录系统", DateTime.Now.ToString(), DateTime.Now.ToString());
		}

		// Token: 0x04000009 RID: 9
		private string AppKey = ConfigurationManager.AppSettings["AppKey"].ToLower();

		// Token: 0x0400000A RID: 10
		private string AppSecret = ConfigurationManager.AppSettings["AppSecret"].ToLower();

		// Token: 0x0400000B RID: 11
		private string sso_service_path = "";
	}
}
