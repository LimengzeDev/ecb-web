using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.UI;
using Newtonsoft.Json;
using RestSharp;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;
using YunEdu.Model;
using YunEdu.SSO;

namespace YunEdu.Common
{
	// Token: 0x02000235 RID: 565
	public class OtherLoginUtil
	{
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600108C RID: 4236 RVA: 0x00151639 File Offset: 0x0014F839
		// (set) Token: 0x0600108D RID: 4237 RVA: 0x00151641 File Offset: 0x0014F841
		private HttpContext context { get; set; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600108E RID: 4238 RVA: 0x0015164A File Offset: 0x0014F84A
		// (set) Token: 0x0600108F RID: 4239 RVA: 0x00151652 File Offset: 0x0014F852
		private Page CurrentPage { get; set; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06001090 RID: 4240 RVA: 0x0015165B File Offset: 0x0014F85B
		private HttpResponse Response
		{
			get
			{
				return this.context.Response;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06001091 RID: 4241 RVA: 0x00151668 File Offset: 0x0014F868
		private HttpRequest Request
		{
			get
			{
				return this.context.Request;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x00151675 File Offset: 0x0014F875
		private IPrincipal User
		{
			get
			{
				return this.context.User;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06001093 RID: 4243 RVA: 0x00151682 File Offset: 0x0014F882
		private HttpSessionState Session
		{
			get
			{
				return this.context.Session;
			}
		}

		// Token: 0x06001094 RID: 4244 RVA: 0x00151690 File Offset: 0x0014F890
		public OtherLoginUtil(Page page)
		{
			this.CurrentPage = page;
			this.context = HttpContext.Current;
		}

		// Token: 0x06001095 RID: 4245 RVA: 0x001516E8 File Offset: 0x0014F8E8
		public void Login()
		{
			string configString = ConfigHelper.GetConfigString("SSOLoginUrl");
			bool flag = false;
			if (!this.User.Identity.IsAuthenticated)
			{
				string text = this.Request.QueryString["accessToken"];
				if (!string.IsNullOrEmpty(text))
				{
					if (text.IndexOf(",") >= 0)
					{
						text = text.Split(new char[]
						{
							','
						}).First<string>();
					}
					OtherLoginUtil.AuthenticationUser authenticationUser = null;
					try
					{
						authenticationUser = this.GetUserInfo(text);
					}
					catch (Exception ex)
					{
						this.Response.Write(ex.Message);
						this.Response.End();
					}
					if (authenticationUser != null && !string.IsNullOrEmpty(authenticationUser.userId))
					{
						string empty = string.Empty;
						Interface_User interface_User = new Interface_User();
						Guid yunEduTableID = interface_User.GetYunEduTableID(authenticationUser.userId, "");
						MembershipUser user = Membership.GetUser(yunEduTableID);
						if (user != null)
						{
							flag = this.AutoLogin(user, text);
						}
					}
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				this.Response.Redirect(this.GetGuidePage());
				return;
			}
			this.Response.Redirect(configString);
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x00151814 File Offset: 0x0014FA14
		public void Loginout()
		{
			string configString = ConfigHelper.GetConfigString("SSOUrl");
			try
			{
				if (this.User.Identity.IsAuthenticated)
				{
					string g = Membership.GetUser(this.User.Identity.Name).ProviderUserKey.ToString();
					YunEdu.BLL.Site_Logs site_Logs = new YunEdu.BLL.Site_Logs();
					site_Logs.Add(new YunEdu.Model.Site_Logs
					{
						TbName = "无",
						PrimaryKeyValue = "无",
						OtherKeyValue = "无",
						ModifyFields = "无",
						BeforeValue = "无",
						ModifiedValue = "无",
						UserID = new Guid(g),
						Module = "退出登录",
						UserIP = this.Request.UserHostAddress
					});
				}
				string url = configString + "/logout";
				FormsAuthentication.SignOut();
				this.Session["AuthorityStr"] = null;
				this.Session.Clear();
				this.Session.Abandon();
				this.Response.Redirect(url);
			}
			catch (Exception ex)
			{
				MessageBox.ShowAndRedirect(this.CurrentPage, "非法的退出请求：" + ex.Message, configString + "/logout");
			}
			finally
			{
				FormsAuthentication.SignOut();
				this.Session["AuthorityStr"] = null;
				this.Session.Clear();
				this.Session.Abandon();
				int count = this.Request.Cookies.Count;
				for (int i = 0; i < count; i++)
				{
					string name = this.Request.Cookies[i].Name;
					HttpCookie httpCookie = new HttpCookie(name);
					httpCookie.Value = "";
					httpCookie.Expires = DateTime.Now.AddDays(-1.0);
					this.Response.Cookies.Add(httpCookie);
				}
			}
		}

		// Token: 0x06001097 RID: 4247 RVA: 0x00151A3C File Offset: 0x0014FC3C
		private bool AutoLogin(MembershipUser user, string authentication)
		{
			bool result = false;
			try
			{
				string text = user.ProviderUserKey.ToString();
				string userName = user.UserName;
				Guid guid = new Guid(text);
				YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
				YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(guid);
				this.Session["AuthorityStr"] = null;
				this.Session.Clear();
				try
				{
					bool flag = false;
					string text2 = DESEncrypt.Encrypt(this.Request.Url.Authority.ToLower(), "Xue@Yun%66");
					YunEdu.BLL.JC_Config jc_Config = new YunEdu.BLL.JC_Config();
					YunEdu.Model.JC_Config model2 = jc_Config.GetModel(model.ColumnID, text2);
					string text3;
					if (model2 != null)
					{
						this._IsEnableWelcome = model2.IsEnableWelcome;
						if (string.IsNullOrWhiteSpace(model2.AuthResult))
						{
							flag = true;
						}
						else
						{
							text3 = DESEncrypt.Decrypt(model2.AuthResult, "Xue@Yun%66");
							if (string.IsNullOrWhiteSpace(text3))
							{
								flag = true;
							}
							else
							{
								JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
								YunEdu.Model.AuthResult authResult = javaScriptSerializer.Deserialize<YunEdu.Model.AuthResult>(text3);
								if (DateTime.Now > authResult.NextAuthTime)
								{
									flag = true;
								}
							}
						}
					}
					else
					{
						model2 = jc_Config.GetModel(model.ColumnPath, text2);
						if (model2 == null)
						{
							throw new Exception("配置信息不存在或错误");
						}
						this._IsEnableWelcome = model2.IsEnableWelcome;
						if (string.IsNullOrWhiteSpace(model2.AuthResult))
						{
							flag = true;
						}
						else
						{
							text3 = DESEncrypt.Decrypt(model2.AuthResult, "Xue@Yun%66");
							if (string.IsNullOrWhiteSpace(text3))
							{
								flag = true;
							}
							else
							{
								JavaScriptSerializer javaScriptSerializer2 = new JavaScriptSerializer();
								YunEdu.Model.AuthResult authResult2 = javaScriptSerializer2.Deserialize<YunEdu.Model.AuthResult>(text3);
								if (DateTime.Now > authResult2.NextAuthTime)
								{
									flag = true;
								}
							}
						}
					}
					try
					{
						if (model2.RegisterCode.Length != 80)
						{
							throw new Exception("授权码不合法！");
						}
						DESEncrypt.Decrypt(model2.RegisterCode, "Xue@Yun%66*taozhi");
					}
					catch
					{
						throw new Exception("授权码不合法！");
					}
					if (flag)
					{
						RequestHelper requestHelper = new RequestHelper();
						string url = "http://api.jxncxy.com/api/auth.ashx";
						string transData = string.Format("action=AuthLicense&DomainName={0}&LicenseKey={1}&UserIP={2}&UserName={3}&Remarks={4}", new object[]
						{
							text2,
							model2.RegisterCode,
							this.Request.UserHostAddress,
							user.UserName,
							""
						});
						string authResult3 = requestHelper.RequestWithPost(url, transData, "application/x-www-form-urlencoded");
						model2.AuthResult = authResult3;
						jc_Config.Update(model2);
					}
					text3 = DESEncrypt.Decrypt(model2.AuthResult, "Xue@Yun%66");
					if (!string.IsNullOrWhiteSpace(text3))
					{
						JavaScriptSerializer javaScriptSerializer3 = new JavaScriptSerializer();
						YunEdu.Model.AuthResult authResult4 = javaScriptSerializer3.Deserialize<YunEdu.Model.AuthResult>(text3);
						string status;
						if ((status = authResult4.status) != null)
						{
							if (status == "1")
							{
								goto IL_30D;
							}
							if (status == "2")
							{
								throw new Exception("已暂停服务");
							}
							if (status == "3")
							{
								throw new Exception(authResult4.Remarks);
							}
						}
						throw new Exception(authResult4.msg);
					}
					throw new Exception("获取LicenseKey认证失败");
				}
				catch (Exception ex)
				{
					throw new Exception("LicenseKey认证出现错误：" + ex.Message);
				}
				IL_30D:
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
					UserIP = this.Request.UserHostAddress
				});
				DateTime expires = default(DateTime);
				if (this.Request.Form["chkRemeber"] == "true")
				{
					expires = DateTime.Now.AddDays(14.0);
				}
				else
				{
					expires = DateTime.Now.AddHours(20.0);
				}
				FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1, userName, DateTime.Now, expires.AddMinutes(-10.0), true, this.Request.UserHostAddress, FormsAuthentication.FormsCookiePath);
				string value = FormsAuthentication.Encrypt(ticket);
				HttpCookie httpCookie = new HttpCookie(FormsAuthentication.FormsCookieName, value);
				httpCookie.HttpOnly = true;
				httpCookie.Path = FormsAuthentication.FormsCookiePath;
				httpCookie.Expires = expires;
				this.Response.Cookies.Add(httpCookie);
				HttpCookie httpCookie2 = new HttpCookie("IsEnableWelcome");
				httpCookie2.Value = this._IsEnableWelcome.ToString();
				httpCookie2.Expires = expires;
				this.Response.Cookies.Add(httpCookie2);
				HttpCookie httpCookie3 = new HttpCookie("UseVersion");
				httpCookie3.Value = this._UseVersion.ToString();
				httpCookie3.Expires = expires;
				this.Response.Cookies.Add(httpCookie3);
				HttpCookie httpCookie4 = new HttpCookie("UserId");
				httpCookie4.Value = DESEncrypt.Encrypt(text);
				httpCookie4.Expires = expires;
				this.Response.Cookies.Add(httpCookie4);
				HttpCookie httpCookie5 = new HttpCookie("UserName");
				httpCookie5.Value = DESEncrypt.Encrypt(userName);
				httpCookie5.Expires = expires;
				this.Response.Cookies.Add(httpCookie5);
				string text4 = model.CName;
				if (string.IsNullOrEmpty(text4))
				{
					text4 = userName;
				}
				HttpCookie httpCookie6 = new HttpCookie("UserCName");
				httpCookie6.Value = DESEncrypt.Encrypt(text4);
				httpCookie6.Expires = expires;
				this.Response.Cookies.Add(httpCookie6);
				string text5 = "/admin/images/photo_default.png";
				if (!string.IsNullOrWhiteSpace(model.Photo) && File.Exists(this.context.Server.MapPath(model.Photo)))
				{
					text5 = model.Photo;
				}
				HttpCookie httpCookie7 = new HttpCookie("UserPhoto");
				httpCookie7.Value = DESEncrypt.Encrypt(text5);
				httpCookie7.Expires = expires;
				this.Response.Cookies.Add(httpCookie7);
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
				string text6 = "";
				foreach (string str in rolesForUser)
				{
					text6 = text6 + str + ",";
				}
				httpCookie8.Value = DESEncrypt.Encrypt(text6);
				httpCookie8.Expires = expires;
				this.Response.Cookies.Add(httpCookie8);
				YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
				string roleDesciption = aspnet_Roles.GetRoleDesciption(guid);
				if (string.IsNullOrEmpty(roleDesciption))
				{
					throw new Exception("当前用户没有配置角色！");
				}
				HttpCookie httpCookie9 = new HttpCookie("RolesDescription");
				httpCookie9.Value = DESEncrypt.Encrypt(roleDesciption);
				httpCookie9.Expires = expires;
				this.Response.Cookies.Add(httpCookie9);
				string text7 = aspnet_Roles.GetRoleLevel(guid);
				if (text7 == null)
				{
					text7 = "";
				}
				HttpCookie httpCookie10 = new HttpCookie("RoleLevel");
				httpCookie10.Value = DESEncrypt.Encrypt(text7);
				httpCookie10.Expires = expires;
				this.Response.Cookies.Add(httpCookie10);
				if (rolesForUser.Contains("Parents"))
				{
					YunEdu.BLL.JC_StudentFamily jc_StudentFamily = new YunEdu.BLL.JC_StudentFamily();
					DataSet childs = jc_StudentFamily.GetChilds(new Guid(text));
					if (childs != null && childs.Tables[0].Rows.Count == 1)
					{
						HttpCookie httpCookie11 = new HttpCookie("StudentId");
						httpCookie11.Value = DESEncrypt.Encrypt(childs.Tables[0].Rows[0]["StudentId"].ToString());
						httpCookie11.Expires = expires;
						this.Response.Cookies.Add(httpCookie11);
					}
				}
				string guidHash = AppConstants.GetGuidHash();
				string text8 = "1";
				HttpCookie httpCookie12 = new HttpCookie("tokenCookie", guidHash);
				httpCookie12.HttpOnly = true;
				httpCookie12.Expires = expires;
				this.Response.Cookies.Add(httpCookie12);
				HttpCookie httpCookie13 = new HttpCookie("refreshTime");
				httpCookie12.HttpOnly = true;
				httpCookie13.Value = DateTime.Now.ToString();
				httpCookie13.Expires = expires;
				this.Response.Cookies.Add(httpCookie13);
				MembershipUser user2 = Membership.GetUser(userName);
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
				LoginApp.SetUserOnline(user2.ProviderUserKey.ToString(), userName, guidHash, LoginApp.GetUserFrom(this.Request.QueryString["ReturnUrl"]), role, user2.Email, columnId, columnPath, HttpContext.Current, text8);
				this.Session["LoginServer"] = text8;
				this.Session["authentication"] = authentication;
				result = true;
			}
			catch (Exception)
			{
				FormsAuthentication.SignOut();
				int count = this.Request.Cookies.Count;
				for (int j = 0; j < count; j++)
				{
					string name = this.Request.Cookies[j].Name;
					HttpCookie httpCookie14 = new HttpCookie(name);
					httpCookie14.Value = "";
					httpCookie14.Expires = DateTime.Now.AddDays(-1.0);
					this.Response.Cookies.Add(httpCookie14);
				}
				this.Session["AuthorityStr"] = null;
				this.Session.Clear();
				this.Session.Abandon();
			}
			return result;
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x00152578 File Offset: 0x00150778
		private string GetGuidePage()
		{
			string result = "/Admin/index.aspx";
			this._UseVersion = this.Request.Cookies["UseVersion"].Value;
			this._IsEnableWelcome = (this.Request.Cookies["IsEnableWelcome"].Value.ToLower() == "true");
			if (this._UseVersion == "3.0")
			{
				result = "/Admin/home_school.aspx";
				if (this._IsEnableWelcome)
				{
					string[] rolesForUser = Roles.GetRolesForUser(DESEncrypt.Decrypt(this.Request.Cookies["UserName"].Value));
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

		// Token: 0x06001099 RID: 4249 RVA: 0x00152668 File Offset: 0x00150868
		private OtherLoginUtil.AuthenticationUser GetUserInfo(string accessToken)
		{
			string url = "http://222.85.231.197:8096/v1/user/info";
			SortedDictionary<string, string> sortedDictionary = new SortedDictionary<string, string>
			{
				{
					"appKey",
					this.AppKey
				},
				{
					"timestamp",
					this.GetTimestamp()
				},
				{
					"accessToken",
					accessToken
				}
			};
			sortedDictionary.Add("sign", this.GetSign(sortedDictionary));
			OtherLoginUtil.AuthenticationInfo authenticationInfo = this.HttpPost<OtherLoginUtil.AuthenticationInfo>(url, sortedDictionary);
			if (authenticationInfo != null && authenticationInfo.code.Equals("2000"))
			{
				return authenticationInfo.user;
			}
			return null;
		}

		// Token: 0x0600109A RID: 4250 RVA: 0x001526EC File Offset: 0x001508EC
		private string GetTimestamp()
		{
			return DateTime.Now.ToString("yyyyMMddHHmmssfff");
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x0015270C File Offset: 0x0015090C
		private string GetSign(SortedDictionary<string, string> paramData)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<string, string> keyValuePair in paramData)
			{
				stringBuilder.Append(keyValuePair.Key + keyValuePair.Value);
			}
			return this.GetStrMd5_32D(this.AppSecret + stringBuilder.ToString());
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x0015278C File Offset: 0x0015098C
		private string GetStrMd5_32D(string ConvertString)
		{
			MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
			string text = BitConverter.ToString(md5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(ConvertString)));
			return text.Replace("-", "");
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x001527C8 File Offset: 0x001509C8
		private T HttpPost<T>(string Url, SortedDictionary<string, string> paramData)
		{
			RestClient restClient = new RestClient(Url);
			RestRequest restRequest = new RestRequest(1);
			restRequest.AddHeader("Accept", "application/json");
			foreach (KeyValuePair<string, string> keyValuePair in paramData)
			{
				restRequest.AddParameter(keyValuePair.Key, keyValuePair.Value);
			}
			string text = string.Empty;
			IRestResponse restResponse = restClient.Execute(restRequest);
			if (restResponse != null)
			{
				text = restResponse.Content;
			}
			LogHelper.AddInfoLog("获取第三方用户信息，accessToken：" + paramData["accessToken"] + "，调用结果：" + text);
			T result = default(T);
			if (!string.IsNullOrEmpty(text))
			{
				if (typeof(T) == typeof(string))
				{
					result = (T)((object)text);
				}
				else
				{
					result = JsonConvert.DeserializeObject<T>(text);
				}
			}
			return result;
		}

		// Token: 0x0400201D RID: 8221
		private string AppKey = "sundata.test";

		// Token: 0x0400201E RID: 8222
		private string AppSecret = "5810B50A084419630624EF74643D1A0D";

		// Token: 0x0400201F RID: 8223
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04002020 RID: 8224
		private bool _IsEnableWelcome = true;

		// Token: 0x04002021 RID: 8225
		private string _UseVersion = "4.0";

		// Token: 0x02000236 RID: 566
		[Serializable]
		private class AuthenticationUser
		{
			// Token: 0x17000103 RID: 259
			// (get) Token: 0x0600109E RID: 4254 RVA: 0x001528C0 File Offset: 0x00150AC0
			// (set) Token: 0x0600109F RID: 4255 RVA: 0x001528C8 File Offset: 0x00150AC8
			public string userId { get; set; }

			// Token: 0x17000104 RID: 260
			// (get) Token: 0x060010A0 RID: 4256 RVA: 0x001528D1 File Offset: 0x00150AD1
			// (set) Token: 0x060010A1 RID: 4257 RVA: 0x001528D9 File Offset: 0x00150AD9
			public string userNo { get; set; }

			// Token: 0x17000105 RID: 261
			// (get) Token: 0x060010A2 RID: 4258 RVA: 0x001528E2 File Offset: 0x00150AE2
			// (set) Token: 0x060010A3 RID: 4259 RVA: 0x001528EA File Offset: 0x00150AEA
			public string username { get; set; }
		}

		// Token: 0x02000237 RID: 567
		[Serializable]
		private class BaseResult
		{
			// Token: 0x17000106 RID: 262
			// (get) Token: 0x060010A5 RID: 4261 RVA: 0x001528FB File Offset: 0x00150AFB
			// (set) Token: 0x060010A6 RID: 4262 RVA: 0x00152903 File Offset: 0x00150B03
			public string code { get; set; }

			// Token: 0x17000107 RID: 263
			// (get) Token: 0x060010A7 RID: 4263 RVA: 0x0015290C File Offset: 0x00150B0C
			// (set) Token: 0x060010A8 RID: 4264 RVA: 0x00152914 File Offset: 0x00150B14
			public string msg { get; set; }
		}

		// Token: 0x02000238 RID: 568
		[Serializable]
		private class AuthenticationInfo : OtherLoginUtil.BaseResult
		{
			// Token: 0x04002029 RID: 8233
			[JsonProperty(PropertyName = "data", NullValueHandling = NullValueHandling.Ignore)]
			public OtherLoginUtil.AuthenticationUser user = new OtherLoginUtil.AuthenticationUser();
		}
	}
}
