using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.SSO;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Web.ThirdParty
{
	// Token: 0x0200022D RID: 557
	public class jxeduLogin : Page
	{
		// Token: 0x0600105F RID: 4191 RVA: 0x0014FFB8 File Offset: 0x0014E1B8
		protected void Page_Load(object sender, EventArgs e)
		{
			this._getTokenUrl = string.Concat(new string[]
			{
				"http://open.jxeduyun.com/authorization-token-server/oauth/token?client_id=",
				this._app_key,
				"&client_secret=",
				this._app_secret,
				"&grant_type=client_credentials"
			});
			if (!base.IsPostBack)
			{
				if (!base.User.Identity.IsAuthenticated)
				{
					if (string.IsNullOrEmpty(base.Request.QueryString["openId"]))
					{
						string str = "http://" + base.Request.Url.Authority + "/ThirdParty/jxeduLogin.aspx";
						string url = "http://www.jxeduyun.com/App.ResourceCloud/Src/index.php?app=changyan&mod=UserInfo&act=" + this._action + "&redirectUrl=" + HttpUtility.UrlEncode(str);
						base.Response.Redirect(url);
						return;
					}
					bool flag = false;
					jxeduLogin.SGToken sgtoken = CommonHttpUtility.HttpGet<jxeduLogin.SGToken>(this._getTokenUrl, "");
					if (sgtoken != null && !string.IsNullOrEmpty(sgtoken.access_token))
					{
						string url2 = string.Concat(new object[]
						{
							"http://open.jxeduyun.com/api?method=core.user.get&format=json&version=1.0&appkey=",
							this._app_key,
							"&access_token=",
							sgtoken.access_token,
							"&key=openId&value=",
							base.Request.QueryString["openId"],
							"&tid=",
							Guid.NewGuid()
						});
						jxeduLogin.SGUserResult sguserResult = CommonHttpUtility.HttpGet<jxeduLogin.SGUserResult>(url2, "");
						if (sguserResult != null && sguserResult.code.Equals("0") && !string.IsNullOrEmpty(sguserResult.data.loginName))
						{
							YunEdu.Model.OAuth_WebSites webSite = this.GetWebSite();
							YunEdu.Model.UserMapping modelByMapUserName = new YunEdu.BLL.UserMapping().GetModelByMapUserName(sguserResult.data.loginName, webSite.WebSiteID);
							if (modelByMapUserName != null)
							{
								flag = this.AutoLogin(modelByMapUserName.UserId);
							}
							else
							{
								this.litMessage.Text = "未绑定赣教云账号！<a href=\"http://" + base.Request.Url.Authority + "/login.aspx\">返回登录页</a>";
							}
						}
					}
					if (flag)
					{
						string str2 = string.Empty;
						HttpCookie httpCookie = base.Request.Cookies["tokenCookie"];
						if (httpCookie != null && !string.IsNullOrEmpty(httpCookie.Value))
						{
							str2 = this.ReturnToSite(httpCookie.Value, (this.Session["LoginServer"] == null) ? "1" : this.Session["LoginServer"].ToString());
						}
						else
						{
							str2 = this.GetGuidePage();
						}
						this.litMessage.Text = "登录成功！正在跳转...<a href=\"" + str2 + "\">立即跳转</a>";
						MessageBox.ResponseScript(this, "setTimeout(\"location.href='" + str2 + "'\",2000);");
						return;
					}
				}
				else if (base.User.Identity.IsAuthenticated)
				{
					this.ValidateMap();
				}
			}
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x00150298 File Offset: 0x0014E498
		private void ValidateMap()
		{
			string value = base.Request.QueryString["openId"];
			YunEdu.Model.OAuth_WebSites webSite = this.GetWebSite();
			if (webSite != null)
			{
				YunEdu.Model.UserMapping modelByUserId = this.bll_userMapping.GetModelByUserId(new Guid(this._ac.UserId), webSite.WebSiteID);
				if (modelByUserId == null && !string.IsNullOrEmpty(value))
				{
					jxeduLogin.SGToken sgtoken = CommonHttpUtility.HttpGet<jxeduLogin.SGToken>(this._getTokenUrl, "");
					if (sgtoken != null && !string.IsNullOrEmpty(sgtoken.access_token))
					{
						string url = string.Concat(new object[]
						{
							"http://open.jxeduyun.com/api?method=core.user.get&format=json&version=1.0&appkey=",
							this._app_key,
							"&access_token=",
							sgtoken.access_token,
							"&key=openId&value=",
							base.Request.QueryString["openId"],
							"&tid=",
							Guid.NewGuid()
						});
						jxeduLogin.SGUserResult sguserResult = CommonHttpUtility.HttpGet<jxeduLogin.SGUserResult>(url, "");
						if (sguserResult != null && sguserResult.code.Equals("0") && !string.IsNullOrEmpty(sguserResult.data.loginName))
						{
							this.AddUserMapping(sguserResult.data, webSite.WebSiteID);
							return;
						}
					}
				}
				else
				{
					string url2 = string.Empty;
					if (modelByUserId != null)
					{
						url2 = "http://www.jxeduyun.com/App.ResourceCloud/Src/index.php?app=changyan&mod=Index";
					}
					else
					{
						string str = "http://" + base.Request.Url.Authority + "/ThirdParty/jxeduLogin.aspx";
						url2 = "http://www.jxeduyun.com/App.ResourceCloud/Src/index.php?app=changyan&mod=UserInfo&act=" + this._action + "&redirectUrl=" + HttpUtility.UrlEncode(str);
					}
					base.Response.Redirect(url2);
				}
			}
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x00150444 File Offset: 0x0014E644
		private YunEdu.Model.OAuth_WebSites GetWebSite()
		{
			YunEdu.Model.OAuth_WebSites result = null;
			YunEdu.BLL.OAuth_Config oauth_Config = new YunEdu.BLL.OAuth_Config();
			YunEdu.Model.OAuth_Config modelByDomain = oauth_Config.GetModelByDomain(base.Request.Url.Authority.ToLower());
			if (modelByDomain != null)
			{
				YunEdu.BLL.OAuth_WebSites oauth_WebSites = new YunEdu.BLL.OAuth_WebSites();
				DataSet list = oauth_WebSites.GetList("ConfigID='" + modelByDomain.ConfigID + "' and SiteName='gjy'");
				if (list.Tables[0].Rows.Count > 0)
				{
					result = oauth_WebSites.DataTableToList(list.Tables[0]).First<YunEdu.Model.OAuth_WebSites>();
				}
			}
			return result;
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x001504D4 File Offset: 0x0014E6D4
		private void AddUserMapping(jxeduLogin.SGUser user, int websiteId)
		{
			if (this.bll_userMapping.GetModelByUserId(new Guid(this._ac.UserId), websiteId) == null)
			{
				YunEdu.Model.UserMapping userMapping = new YunEdu.Model.UserMapping();
				userMapping.UserId = new Guid(this._ac.UserId);
				userMapping.MapUserId = user.id;
				userMapping.MapUserName = user.loginName;
				userMapping.MapPassword = string.Empty;
				userMapping.CreateTime = new DateTime?(DateTime.Now);
				userMapping.WebSiteID = websiteId;
				if (this.bll_userMapping.Add(userMapping))
				{
					string str = "http://www.jxeduyun.com/App.ResourceCloud/Src/index.php?app=changyan&mod=Index";
					this.litMessage.Text = "绑定账号成功！正在跳转...<a href=\"" + str + "\">点击跳转</a>";
					MessageBox.ResponseScript(this, "setTimeout(\"location.href='" + str + "'\",2000);");
				}
			}
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x001505A0 File Offset: 0x0014E7A0
		private bool AutoLogin(object userId)
		{
			bool result = false;
			try
			{
				if (!base.User.Identity.IsAuthenticated)
				{
					MembershipUser user = Membership.GetUser(userId);
					if (user != null)
					{
						string userName = user.UserName;
						this.Session["AuthorityStr"] = null;
						this.Session.Clear();
						string text = user.ProviderUserKey.ToString();
						Guid guid = new Guid(text);
						YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
						YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(guid);
						YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
						aspnet_Applications.GetApplicationId();
						YunEdu.BLL.Site_Logs site_Logs = new YunEdu.BLL.Site_Logs();
						site_Logs.Add(new YunEdu.Model.Site_Logs
						{
							TbName = "aspnet_Membership;aspnet_Users",
							PrimaryKeyValue = text,
							OtherKeyValue = "",
							ModifyFields = "LastLoginDate;LastActivityDate",
							BeforeValue = user.LastLoginDate.ToString() + ";" + user.LastActivityDate.ToString(),
							ModifiedValue = DateTime.Now.ToString() + ";" + DateTime.Now.ToString(),
							UserID = guid,
							Module = "用户登录",
							UserIP = base.Request.UserHostAddress
						});
						DateTime expires = default(DateTime);
						if (base.Request.Form["chkRemeber"] == "true")
						{
							expires = DateTime.Now.AddDays(14.0);
						}
						else
						{
							expires = DateTime.Now.AddHours(20.0);
						}
						FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1, userName, DateTime.Now, expires.AddMinutes(-10.0), true, base.Request.UserHostAddress, FormsAuthentication.FormsCookiePath);
						string value = FormsAuthentication.Encrypt(ticket);
						HttpCookie httpCookie = new HttpCookie(FormsAuthentication.FormsCookieName, value);
						httpCookie.HttpOnly = true;
						httpCookie.Path = FormsAuthentication.FormsCookiePath;
						httpCookie.Expires = expires;
						base.Response.Cookies.Add(httpCookie);
						HttpCookie httpCookie2 = new HttpCookie("IsEnableWelcome");
						httpCookie2.Value = this._IsEnableWelcome.ToString();
						httpCookie2.Expires = expires;
						base.Response.Cookies.Add(httpCookie2);
						HttpCookie httpCookie3 = new HttpCookie("UseVersion");
						httpCookie3.Value = this._UseVersion.ToString();
						httpCookie3.Expires = expires;
						base.Response.Cookies.Add(httpCookie3);
						HttpCookie httpCookie4 = new HttpCookie("UserId");
						httpCookie4.Value = DESEncrypt.Encrypt(text);
						httpCookie4.Expires = expires;
						base.Response.Cookies.Add(httpCookie4);
						HttpCookie httpCookie5 = new HttpCookie("UserName");
						httpCookie5.Value = DESEncrypt.Encrypt(userName);
						httpCookie5.Expires = expires;
						base.Response.Cookies.Add(httpCookie5);
						string text2 = model.CName;
						if (string.IsNullOrEmpty(text2))
						{
							text2 = userName;
						}
						HttpCookie httpCookie6 = new HttpCookie("UserCName");
						httpCookie6.Value = DESEncrypt.Encrypt(text2);
						httpCookie6.Expires = expires;
						base.Response.Cookies.Add(httpCookie6);
						string text3 = "/admin/images/photo_default.png";
						if (!string.IsNullOrWhiteSpace(model.Photo) && File.Exists(base.Server.MapPath(model.Photo)))
						{
							text3 = model.Photo;
						}
						HttpCookie httpCookie7 = new HttpCookie("UserPhoto");
						httpCookie7.Value = DESEncrypt.Encrypt(text3);
						httpCookie7.Expires = expires;
						base.Response.Cookies.Add(httpCookie7);
						YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
						new YunEdu.BLL.aspnet_UsersAuthority();
						string roleAuthorityByUser = aspnet_RolesAuthority.GetRoleAuthorityByUser(guid, model.ColumnPath, 3);
						this.Session["AuthorityStr"] = DESEncrypt.Encrypt(roleAuthorityByUser);
						HttpCookie httpCookie8 = new HttpCookie("RolesName");
						string[] rolesForUser = Roles.GetRolesForUser(userName);
						if (rolesForUser == null || rolesForUser.Length == 0)
						{
							throw new Exception("当前用户没有配置角色！");
						}
						string text4 = "";
						foreach (string str in rolesForUser)
						{
							text4 = text4 + str + ",";
						}
						httpCookie8.Value = DESEncrypt.Encrypt(text4);
						httpCookie8.Expires = expires;
						base.Response.Cookies.Add(httpCookie8);
						YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
						string roleDesciption = aspnet_Roles.GetRoleDesciption(guid);
						if (string.IsNullOrEmpty(roleDesciption))
						{
							throw new Exception("当前用户没有配置角色！");
						}
						HttpCookie httpCookie9 = new HttpCookie("RolesDescription");
						httpCookie9.Value = DESEncrypt.Encrypt(roleDesciption);
						httpCookie9.Expires = expires;
						base.Response.Cookies.Add(httpCookie9);
						string text5 = aspnet_Roles.GetRoleLevel(guid);
						if (text5 == null)
						{
							text5 = "";
						}
						HttpCookie httpCookie10 = new HttpCookie("RoleLevel");
						httpCookie10.Value = DESEncrypt.Encrypt(text5);
						httpCookie10.Expires = expires;
						base.Response.Cookies.Add(httpCookie10);
						if (rolesForUser.Contains("Parents"))
						{
							YunEdu.BLL.JC_StudentFamily jc_StudentFamily = new YunEdu.BLL.JC_StudentFamily();
							DataSet childs = jc_StudentFamily.GetChilds(new Guid(text));
							if (childs != null && childs.Tables[0].Rows.Count == 1)
							{
								HttpCookie httpCookie11 = new HttpCookie("StudentId");
								httpCookie11.Value = DESEncrypt.Encrypt(childs.Tables[0].Rows[0]["StudentId"].ToString());
								httpCookie11.Expires = expires;
								base.Response.Cookies.Add(httpCookie11);
							}
						}
						string guidHash = AppConstants.GetGuidHash();
						string text6 = "1";
						HttpCookie httpCookie12 = new HttpCookie("tokenCookie", guidHash);
						httpCookie12.HttpOnly = true;
						httpCookie12.Expires = expires;
						base.Response.Cookies.Add(httpCookie12);
						HttpCookie httpCookie13 = new HttpCookie("refreshTime");
						httpCookie12.HttpOnly = true;
						httpCookie13.Value = DateTime.Now.ToString();
						httpCookie13.Expires = expires;
						this.Context.Response.Cookies.Add(httpCookie13);
						MembershipUser user2 = Membership.GetUser(userName);
						new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(user.ProviderUserKey.ToString()));
						this.bllArea.GetModelByUserName(userName);
						this.bllteacher.GetModel(new Guid(user2.ProviderUserKey.ToString()));
						string[] rolesForUser2 = Roles.GetRolesForUser(userName);
						string role = "";
						if (rolesForUser2.Length > 0)
						{
							role = rolesForUser2[0].ToString();
						}
						DataSet areaInfo = this.bllArea.GetAreaInfo(new Guid(user2.ProviderUserKey.ToString()));
						int columnId = 0;
						string columnPath = "";
						if (areaInfo.Tables[0].Rows.Count > 0)
						{
							int.TryParse(areaInfo.Tables[0].Rows[0]["ColumnID"].ToString(), out columnId);
							columnPath = areaInfo.Tables[0].Rows[0]["ColumnPath"].ToString();
						}
						LoginApp.SetUserOnline(user2.ProviderUserKey.ToString(), userName, guidHash, LoginApp.GetUserFrom(base.Request.QueryString["ReturnUrl"]), role, user2.Email, columnId, columnPath, HttpContext.Current, text6);
						this.Session["LoginServer"] = text6;
						result = true;
					}
					else
					{
						result = true;
					}
				}
			}
			catch (Exception)
			{
				FormsAuthentication.SignOut();
				int count = base.Request.Cookies.Count;
				for (int j = 0; j < count; j++)
				{
					string name = base.Request.Cookies[j].Name;
					HttpCookie httpCookie14 = new HttpCookie(name);
					httpCookie14.Value = "";
					httpCookie14.Expires = DateTime.Now.AddDays(-1.0);
					base.Response.Cookies.Add(httpCookie14);
				}
				this.Session["AuthorityStr"] = null;
				this.Session.Clear();
				this.Session.Abandon();
			}
			return result;
		}

		// Token: 0x06001064 RID: 4196 RVA: 0x00150E48 File Offset: 0x0014F048
		private string ReturnToSite(string token, string server)
		{
			string text = this.Context.Request.QueryString["ReturnUrl"];
			server = (server ?? "1");
			string result;
			if (string.IsNullOrWhiteSpace(text))
			{
				result = this.GetGuidePage();
			}
			else
			{
				string arg = text.Contains("?") ? "&" : "?";
				string format = "{0}{1}token={2}&server=" + server;
				LoginApp.RefreshTokenTime(token);
				result = string.Format(format, text, arg, token);
			}
			return result;
		}

		// Token: 0x06001065 RID: 4197 RVA: 0x00150ED0 File Offset: 0x0014F0D0
		private string GetGuidePage()
		{
			string result = "/Admin/index.aspx";
			string value = base.Request.Cookies["UseVersion"].Value;
			if (value == "3.0")
			{
				result = "/Admin/home_school.aspx";
				if (this._IsEnableWelcome)
				{
					string[] rolesForUser = Roles.GetRolesForUser(DESEncrypt.Decrypt(base.Request.Cookies["UserName"].Value));
					if (rolesForUser.Contains("admin") || rolesForUser.Contains("ProvinceAdmin") || rolesForUser.Contains("CityAdmin") || rolesForUser.Contains("CountyAdmin"))
					{
						result = "/Admin/home.aspx";
					}
				}
				else
				{
					result = "/Admin/main.aspx";
				}
			}
			return result;
		}

		// Token: 0x04002005 RID: 8197
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04002006 RID: 8198
		private YunEdu.BLL.UserMapping bll_userMapping = new YunEdu.BLL.UserMapping();

		// Token: 0x04002007 RID: 8199
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04002008 RID: 8200
		private YunEdu.BLL.UserInfos_Teacher bllteacher = new YunEdu.BLL.UserInfos_Teacher();

		// Token: 0x04002009 RID: 8201
		private string _app_key = "fc3396a294a94d83aff2b8ffdf11ce0b";

		// Token: 0x0400200A RID: 8202
		private string _app_secret = "5c3cde403424fdc4dbb418bcbcacf643";

		// Token: 0x0400200B RID: 8203
		private string _action = "xykj";

		// Token: 0x0400200C RID: 8204
		private string _getTokenUrl = string.Empty;

		// Token: 0x0400200D RID: 8205
		private bool _IsEnableWelcome = true;

		// Token: 0x0400200E RID: 8206
		private string _UseVersion = "4.0";

		// Token: 0x0400200F RID: 8207
		protected HtmlForm form1;

		// Token: 0x04002010 RID: 8208
		protected Literal litMessage;

		// Token: 0x0200022E RID: 558
		public class SGJsonResult
		{
			// Token: 0x170000F3 RID: 243
			// (get) Token: 0x06001067 RID: 4199 RVA: 0x00151001 File Offset: 0x0014F201
			// (set) Token: 0x06001068 RID: 4200 RVA: 0x00151009 File Offset: 0x0014F209
			public string code { get; set; }
		}

		// Token: 0x0200022F RID: 559
		public class SGUserResult : jxeduLogin.SGJsonResult
		{
			// Token: 0x04002012 RID: 8210
			public jxeduLogin.SGUser data = new jxeduLogin.SGUser();
		}

		// Token: 0x02000230 RID: 560
		public class SGUser
		{
			// Token: 0x170000F4 RID: 244
			// (get) Token: 0x0600106B RID: 4203 RVA: 0x0015102D File Offset: 0x0014F22D
			// (set) Token: 0x0600106C RID: 4204 RVA: 0x00151035 File Offset: 0x0014F235
			public string id { get; set; }

			// Token: 0x170000F5 RID: 245
			// (get) Token: 0x0600106D RID: 4205 RVA: 0x0015103E File Offset: 0x0014F23E
			// (set) Token: 0x0600106E RID: 4206 RVA: 0x00151046 File Offset: 0x0014F246
			public string loginName { get; set; }
		}

		// Token: 0x02000231 RID: 561
		public class SGToken
		{
			// Token: 0x170000F6 RID: 246
			// (get) Token: 0x06001070 RID: 4208 RVA: 0x00151057 File Offset: 0x0014F257
			// (set) Token: 0x06001071 RID: 4209 RVA: 0x0015105F File Offset: 0x0014F25F
			public string access_token { get; set; }

			// Token: 0x170000F7 RID: 247
			// (get) Token: 0x06001072 RID: 4210 RVA: 0x00151068 File Offset: 0x0014F268
			// (set) Token: 0x06001073 RID: 4211 RVA: 0x00151070 File Offset: 0x0014F270
			public int expires_in { get; set; }

			// Token: 0x170000F8 RID: 248
			// (get) Token: 0x06001074 RID: 4212 RVA: 0x00151079 File Offset: 0x0014F279
			// (set) Token: 0x06001075 RID: 4213 RVA: 0x00151081 File Offset: 0x0014F281
			public string token_type { get; set; }

			// Token: 0x170000F9 RID: 249
			// (get) Token: 0x06001076 RID: 4214 RVA: 0x0015108A File Offset: 0x0014F28A
			// (set) Token: 0x06001077 RID: 4215 RVA: 0x00151092 File Offset: 0x0014F292
			public string scope { get; set; }
		}
	}
}
