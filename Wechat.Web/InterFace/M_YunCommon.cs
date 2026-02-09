using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using Newtonsoft.Json;
using WeiXin.BLL;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Utilities;

namespace Wechat.Web.InterFace
{
	// Token: 0x02000039 RID: 57
	public class M_YunCommon : IHttpHandler, IRequiresSessionState
	{
		// Token: 0x06000152 RID: 338 RVA: 0x0001CC60 File Offset: 0x0001AE60
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.Form["type"];
			string text2 = text;
			switch (text2)
			{
			case "IsStudentOrParent":
				this.IsStudentOrParent(context);
				break;
			case "validateLogin":
				this.ValidateLogin(context);
				break;
			case "ValidateAuthority":
				this.ValidateAuthority(context);
				break;
			case "getDMenuId":
				this.GetDMenuId(context);
				break;
			case "GetJsApiTicket":
				this.GetJsApiTicket(context);
				break;
			case "DownloadImg":
				this.DownloadImg(context);
				break;
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0001CD6C File Offset: 0x0001AF6C
		private void GetDMenuId(HttpContext context)
		{
			string text = context.Request.Form["MenuId"];
			try
			{
				if (!string.IsNullOrEmpty(text))
				{
					text = DESEncrypt.Decrypt(text);
				}
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
			string s = "{\"MenuId\":\"" + text + "\"}";
			context.Response.Write(s);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0001CDF0 File Offset: 0x0001AFF0
		private void IsStudentOrParent(HttpContext context)
		{
			string[] array = null;
			if (context.Request.Cookies["RoleLevel"] != null)
			{
				array = DESEncrypt.Decrypt(context.Request.Cookies["RoleLevel"].Value).Split(new char[]
				{
					','
				});
			}
			try
			{
				bool flag = false;
				YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
				YunEdu.Model.JC_StudentInfos jc_StudentInfos2 = null;
				if (array == null)
				{
					throw new Exception("登录超时，重新登录！");
				}
				if (array.Contains(7.ToString()))
				{
					string g = DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value);
					jc_StudentInfos2 = jc_StudentInfos.GetModel(new Guid(g));
					flag = true;
				}
				else if (array.Contains(8.ToString()))
				{
					string text = DESEncrypt.Decrypt(context.Request.Cookies["UserName"].Value);
					text = text.Substring(0, text.Length - 1);
					jc_StudentInfos2 = jc_StudentInfos.GetModelByUserName(text);
					flag = true;
				}
				string s = string.Empty;
				if (flag)
				{
					if (jc_StudentInfos2 != null)
					{
						s = string.Concat(new object[]
						{
							"{\"result\":\"",
							flag.ToString(),
							"\",\"UserId\":\"",
							jc_StudentInfos2.ID,
							"\"}"
						});
					}
					else
					{
						s = "{\"result\":\"" + flag.ToString() + "\",\"UserId\":\"\"}";
					}
				}
				else
				{
					s = "{\"result\":\"" + flag.ToString() + "\"}";
				}
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0001D004 File Offset: 0x0001B204
		private void ValidateLogin(HttpContext context)
		{
			string text = context.Request.Form["Url"];
			string text2 = context.Request.Form["code"];
			int num = 0;
			if (!string.IsNullOrEmpty(context.Request.Form["agentId"]))
			{
				int.TryParse(context.Request.Form["agentId"], out num);
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			bool flag = false;
			if (!context.User.Identity.IsAuthenticated || context.Request.Cookies["UserId"] == null)
			{
				if (!string.IsNullOrEmpty(text2))
				{
					try
					{
						QyUserApi qyUserApi = new QyUserApi();
						QyGetUserIdResult userInfo = qyUserApi.GetUserInfo(num, text2);
						dictionary.Add("msg", JsonConvert.SerializeObject(userInfo));
						if (userInfo != null && !string.IsNullOrEmpty(userInfo.UserId))
						{
							if (this.Login(context, userInfo.UserId, ref dictionary))
							{
								flag = true;
							}
						}
					}
					catch (Exception ex)
					{
						dictionary.Add("excptionMsg", ex.Message);
					}
				}
				else
				{
					YunEdu.BLL.wx_config wx_config = new YunEdu.BLL.wx_config();
					string str = string.Empty;
					string text3 = "http://" + HttpContext.Current.Request.Url.Authority;
					DataSet list = wx_config.GetList(string.Format("DomainName='{0}'", DESEncrypt.Encrypt(text3, "Xue@Yun%66")));
					if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
					{
						DataRow dataRow = list.Tables[0].Rows[0];
						if (dataRow["IsEnabled"] != null && (dataRow["IsEnabled"].ToString() == "1" || dataRow["IsEnabled"].ToString().ToLower() == "true"))
						{
							if (dataRow["Indate"] != null)
							{
								DateTime t = DateTime.Parse(DESEncrypt.Decrypt(dataRow["Indate"].ToString(), "Xue@Yun%66"));
								if (DateTime.Now <= t)
								{
									str = dataRow["CorpID"].ToString();
								}
							}
						}
					}
					string value = string.Format("https://open.weixin.qq.com/connect/oauth2/authorize?appid=" + str + "&redirect_uri={0}&response_type=code&scope=snsapi_base&state=#wechat_redirect", context.Server.UrlEncode(text));
					dictionary.Add("code", "error");
					dictionary.Add("url", value);
					context.Response.Write(JsonConvert.SerializeObject(dictionary));
					context.Response.End();
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				dictionary.Add("code", "ok");
			}
			else
			{
				dictionary.Add("code", "error");
				dictionary.Add("detail_error", "login_fault");
				dictionary.Add("url", text);
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0001D39C File Offset: 0x0001B59C
		private void ValidateAuthority(HttpContext context)
		{
			bool flag = false;
			bool flag2 = false;
			string text = string.Empty;
			string text2 = string.Empty;
			try
			{
				if (context.User.Identity.IsAuthenticated && context.Request.Cookies["UserName"] != null)
				{
					string text3 = context.Request.Form["request_url"];
					if (!string.IsNullOrEmpty(context.Request.Form["MenuId"]))
					{
						text2 = DESEncrypt.Decrypt(context.Request.Form["MenuId"]);
					}
					string text4 = context.Request.Form["ctlId"];
					string text5 = context.Request.Form["t"];
					string text6 = context.Request.Form["authorityStr"];
					if (!string.IsNullOrEmpty(text5))
					{
						text5 = DESEncrypt.Decrypt(text5);
					}
					text = text6;
					if (!string.IsNullOrEmpty(text6))
					{
						string text7 = DESEncrypt.Decrypt(text6);
						if (!string.IsNullOrEmpty(text3))
						{
							YunEdu.BLL.aspnet_Modules_m aspnet_Modules_m = new YunEdu.BLL.aspnet_Modules_m();
							if (!string.IsNullOrEmpty(text2))
							{
								DataSet list = aspnet_Modules_m.GetList(string.Format(" charindex(lower(ModuleUrl), '{0}')>0 and ModuleId='{1}' and IsButton=0 ", text3, text2));
								if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
								{
									flag2 = true;
								}
							}
							if (!string.IsNullOrEmpty(text4))
							{
								if (text3.IndexOf('?') > 0)
								{
									text3 = text3.Substring(0, text3.IndexOf('?'));
								}
								text3 = text3 + "?t=" + text5;
								DataSet list = aspnet_Modules_m.GetList(string.Format(" charindex(lower(ModuleUrl), '{0}')>0 and ButtonID='{1}' and IsButton=1 ", text3, text4));
								if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
								{
									flag2 = true;
									text2 = list.Tables[0].Rows[0]["ModuleId"].ToString();
								}
							}
						}
						if (flag2)
						{
							if (text7.Contains(string.Format("|{0}|", text2)))
							{
								flag = true;
							}
						}
					}
					else
					{
						FormsAuthentication.SignOut();
						flag = false;
					}
				}
				else
				{
					FormsAuthentication.SignOut();
					flag = false;
				}
			}
			catch (Exception ex)
			{
				flag = false;
			}
			string text8 = "http://" + context.Request.Url.Authority + "/m/m_AuthorityError.html";
			string s;
			if (flag)
			{
				s = "{\"code\":\"ok\"}";
			}
			else
			{
				s = string.Concat(new string[]
				{
					"{\"code\":\"error\",\"returnUrl\":\"",
					text8,
					"\",\"message\":\"",
					text,
					"\"}"
				});
			}
			context.Response.Write(s);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0001D6F8 File Offset: 0x0001B8F8
		public bool ValidateUserRight(CodeTable.PaymentModule module, string columnId, string userId)
		{
			bool result = false;
			DateTime now = DateTime.Now;
			YunEdu.BLL.Payment_Module payment_Module = new YunEdu.BLL.Payment_Module();
			string moduleCode = string.Format("{0:d2}", (int)module);
			YunEdu.Model.Payment_Module model = payment_Module.GetModel(moduleCode);
			if (model != null && model.IsEnable)
			{
				if (model.IsFree)
				{
					result = true;
				}
				else
				{
					YunEdu.BLL.SMS_BuyModule sms_BuyModule = new YunEdu.BLL.SMS_BuyModule();
					YunEdu.BLL.SMS_Records_Detail sms_Records_Detail = new YunEdu.BLL.SMS_Records_Detail();
					YunEdu.Model.SMS_BuyModule model2 = sms_BuyModule.GetModel(model.Id, new Guid(userId));
					if (model2 != null)
					{
						if (now >= model2.EffectiveStartTime.Value && now <= model2.EffectiveEndTime.Value)
						{
							result = true;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0001D7DC File Offset: 0x0001B9DC
		private bool Login(HttpContext context, string userName, ref Dictionary<string, string> _result)
		{
			bool result = false;
			try
			{
				string text = userName;
				if (context.User.Identity.IsAuthenticated)
				{
					if (context.Request.Cookies["UserId"] == null)
					{
						this.Loginout();
					}
				}
				if (!context.User.Identity.IsAuthenticated || context.Request.Cookies["UserId"] == null)
				{
					MembershipUser user = Membership.GetUser(text);
					if (user == null)
					{
						YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
						string text2 = aspnet_Users.GetUserNameByAliasAccount(text);
						if (!string.IsNullOrEmpty(text2))
						{
							text = text2;
							user = Membership.GetUser(text);
						}
					}
					if (user == null)
					{
						YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
						if (!jc_StudentInfos.Exists(text))
						{
							user = Membership.GetUser(text);
						}
					}
					if (user == null)
					{
						YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
						string text2 = userInfos.GetUserNameByIdCard(text);
						if (!string.IsNullOrEmpty(text2))
						{
							text = text2;
							user = Membership.GetUser(text);
						}
					}
					if (user != null)
					{
						if (!user.IsLockedOut)
						{
							string text3 = user.ProviderUserKey.ToString();
							Guid guid = new Guid(text3);
							YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
							YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(guid);
							YunEdu.BLL.JC_Config jc_Config = new YunEdu.BLL.JC_Config();
							YunEdu.Model.JC_Config model2 = jc_Config.GetModel(model.ColumnID);
							if (model2 != null)
							{
								if (!model2.IsEnabled)
								{
									throw new Exception("系统状态未启用！");
								}
							}
							YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
							Guid applicationId = aspnet_Applications.GetApplicationId();
							YunEdu.BLL.Site_Logs site_Logs = new YunEdu.BLL.Site_Logs();
							site_Logs.Add(new YunEdu.Model.Site_Logs
							{
								TbName = "aspnet_Membership;aspnet_Users",
								PrimaryKeyValue = text3,
								OtherKeyValue = "",
								ModifyFields = "LastLoginDate;LastActivityDate",
								BeforeValue = user.LastLoginDate.ToString() + ";" + user.LastActivityDate.ToString(),
								ModifiedValue = DateTime.Now.ToString() + ";" + DateTime.Now.ToString(),
								UserID = guid,
								Module = "用户登录",
								UserIP = context.Request.UserHostAddress
							});
							DateTime expires = default(DateTime);
							if (context.Request.Form["chkRemeber"] == "true")
							{
								expires = DateTime.Now.AddDays(14.0);
							}
							else
							{
								expires = DateTime.Now.AddHours(5.0);
							}
							FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1, text, DateTime.Now, expires.AddMinutes(-10.0), true, context.Request.UserHostAddress, FormsAuthentication.FormsCookiePath);
							string value = FormsAuthentication.Encrypt(ticket);
							HttpCookie httpCookie = new HttpCookie(FormsAuthentication.FormsCookieName, value);
							httpCookie.HttpOnly = true;
							httpCookie.Path = FormsAuthentication.FormsCookiePath;
							httpCookie.Expires = expires;
							context.Response.Cookies.Add(httpCookie);
							HttpCookie httpCookie2 = new HttpCookie("UserId");
							httpCookie2.Value = DESEncrypt.Encrypt(text3);
							httpCookie2.Expires = expires;
							context.Response.Cookies.Add(httpCookie2);
							HttpCookie httpCookie3 = new HttpCookie("UserName");
							httpCookie3.Value = DESEncrypt.Encrypt(text);
							httpCookie3.Expires = expires;
							context.Response.Cookies.Add(httpCookie3);
							YunEdu.BLL.aspnet_Users aspnet_Users2 = new YunEdu.BLL.aspnet_Users();
							string text4 = aspnet_Users2.GetCName(guid);
							if (string.IsNullOrEmpty(text4))
							{
								text4 = text;
							}
							HttpCookie httpCookie4 = new HttpCookie("UserCName");
							httpCookie4.Value = DESEncrypt.Encrypt(text4);
							httpCookie4.Expires = expires;
							context.Response.Cookies.Add(httpCookie4);
							WeiXin.BLL.aspnet_RolesAuthority_m aspnet_RolesAuthority_m = new WeiXin.BLL.aspnet_RolesAuthority_m();
							string roleAuthorityByUser = aspnet_RolesAuthority_m.GetRoleAuthorityByUser(guid, model.ColumnPath);
							string text5 = "";
							_result.Add("Wx_yun_AuthorityStr", DESEncrypt.Encrypt(roleAuthorityByUser));
							_result.Add("Wx_oa_AuthorityStr", DESEncrypt.Encrypt(text5));
							HttpCookie httpCookie5 = new HttpCookie("RolesName");
							string[] rolesForUser = Roles.GetRolesForUser(text);
							string text6 = "";
							foreach (string str in rolesForUser)
							{
								text6 = text6 + str + ",";
							}
							httpCookie5.Value = DESEncrypt.Encrypt(text6);
							httpCookie5.Expires = expires;
							context.Response.Cookies.Add(httpCookie5);
							YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
							string text7 = aspnet_Roles.GetRoleDesciption(applicationId, guid);
							if (text7 == null)
							{
								text7 = "";
							}
							HttpCookie httpCookie6 = new HttpCookie("RolesDescription");
							httpCookie6.Value = DESEncrypt.Encrypt(text7);
							httpCookie6.Expires = expires;
							context.Response.Cookies.Add(httpCookie6);
							string text8 = aspnet_Roles.GetRoleLevel(applicationId, guid);
							if (text8 == null)
							{
								text8 = "";
							}
							else
							{
								List<string> list = new List<string>();
								string[] array2 = text8.Split(new char[]
								{
									','
								});
								foreach (string text9 in array2)
								{
									list.Add(text9);
									if (text9.EndsWith(".0"))
									{
										list.Add(text9.Replace(".0", ""));
									}
								}
								text8 = string.Join(",", list);
							}
							HttpCookie httpCookie7 = new HttpCookie("RoleLevel");
							httpCookie7.Value = DESEncrypt.Encrypt(text8);
							httpCookie7.Expires = expires;
							context.Response.Cookies.Add(httpCookie7);
							string value2 = string.Empty;
							if (text8.Split(new char[]
							{
								','
							}).Contains(8.ToString()))
							{
								YunEdu.BLL.JC_StudentFamily jc_StudentFamily = new YunEdu.BLL.JC_StudentFamily();
								DataSet childs = jc_StudentFamily.GetChilds(guid);
								if (childs != null && childs.Tables.Count > 0 && childs.Tables[0].Rows.Count > 0)
								{
									value2 = JsonConvert.SerializeObject(childs.Tables[0]);
								}
							}
							_result.Add("wx_yun_childs", value2);
							result = true;
						}
					}
				}
				else
				{
					result = true;
				}
			}
			catch (Exception ex)
			{
				_result["message"] = ex.Message;
				result = false;
				this.Loginout();
			}
			return result;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0001DF80 File Offset: 0x0001C180
		private void GetJsApiTicket(HttpContext context)
		{
			string text = context.Request.Form["url"];
			string text2 = DateTime.Now.DateTimeToInt().ToString();
			string ticket = CommonApi.GetTicket();
			string text3 = "xueyun";
			string text4 = text;
			string text5 = string.Concat(new string[]
			{
				"jsapi_ticket=",
				ticket,
				"&noncestr=",
				text3,
				"&timestamp=",
				text2,
				"&url=",
				text4
			});
			text5 = M_YunCommon.SHA1Sign(text5);
			M_YunCommon.JsTicket jsTicket = new M_YunCommon.JsTicket();
			jsTicket.appId = CommonApi.GetCorpId("");
			jsTicket.timestamp = text2;
			jsTicket.nonceStr = text3;
			jsTicket.signature = text5;
			jsTicket.jsapi_ticket = ticket;
			jsTicket.url = text4;
			context.Response.Write(JsonConvert.SerializeObject(jsTicket));
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0001E078 File Offset: 0x0001C278
		private void DownloadImg(HttpContext context)
		{
			string s = "";
			string text = context.Request.Form["mediaId"];
			if (!string.IsNullOrEmpty(text))
			{
				string directory = CodeTable.GetDirectory(this._ac.modelAreaUser.ColumnPath, this._ac.UserName, CodeTable.FileType.images);
				QyUploadFileApi qyUploadFileApi = new QyUploadFileApi();
				s = qyUploadFileApi.DownLoadFile(directory, text);
			}
			context.Response.Write(s);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0001E0F0 File Offset: 0x0001C2F0
		private void Loginout()
		{
			FormsAuthentication.SignOut();
			HttpCookie httpCookie = HttpContext.Current.Request.Cookies["UserId"];
			if (httpCookie != null)
			{
				httpCookie.Expires = DateTime.Now.AddDays(-20.0);
				HttpContext.Current.Response.SetCookie(httpCookie);
			}
			if (HttpContext.Current.Request.Cookies["UserName"] != null)
			{
				HttpCookie httpCookie2 = HttpContext.Current.Request.Cookies["UserName"];
				if (httpCookie2 != null)
				{
					httpCookie2.Expires = DateTime.Now.AddDays(-20.0);
					HttpContext.Current.Response.SetCookie(httpCookie2);
				}
			}
			HttpContext.Current.Session["AuthorityStr"] = null;
			HttpContext.Current.Session.Clear();
			HttpContext.Current.Session.Abandon();
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0001E200 File Offset: 0x0001C400
		public static string SHA1Sign(string data)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(data);
			SHA1CryptoServiceProvider sha1CryptoServiceProvider = new SHA1CryptoServiceProvider();
			byte[] value = sha1CryptoServiceProvider.ComputeHash(bytes);
			sha1CryptoServiceProvider.Clear();
			string text = BitConverter.ToString(value);
			text = text.Replace("-", "");
			return text.ToLower();
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600015D RID: 349 RVA: 0x0001E258 File Offset: 0x0001C458
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000F8 RID: 248
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0200003A RID: 58
		private class JsTicket
		{
			// Token: 0x17000036 RID: 54
			// (get) Token: 0x0600015F RID: 351 RVA: 0x0001E280 File Offset: 0x0001C480
			// (set) Token: 0x06000160 RID: 352 RVA: 0x0001E297 File Offset: 0x0001C497
			public string appId { get; set; }

			// Token: 0x17000037 RID: 55
			// (get) Token: 0x06000161 RID: 353 RVA: 0x0001E2A0 File Offset: 0x0001C4A0
			// (set) Token: 0x06000162 RID: 354 RVA: 0x0001E2B7 File Offset: 0x0001C4B7
			public string timestamp { get; set; }

			// Token: 0x17000038 RID: 56
			// (get) Token: 0x06000163 RID: 355 RVA: 0x0001E2C0 File Offset: 0x0001C4C0
			// (set) Token: 0x06000164 RID: 356 RVA: 0x0001E2D7 File Offset: 0x0001C4D7
			public string nonceStr { get; set; }

			// Token: 0x17000039 RID: 57
			// (get) Token: 0x06000165 RID: 357 RVA: 0x0001E2E0 File Offset: 0x0001C4E0
			// (set) Token: 0x06000166 RID: 358 RVA: 0x0001E2F7 File Offset: 0x0001C4F7
			public string signature { get; set; }

			// Token: 0x1700003A RID: 58
			// (get) Token: 0x06000167 RID: 359 RVA: 0x0001E300 File Offset: 0x0001C500
			// (set) Token: 0x06000168 RID: 360 RVA: 0x0001E317 File Offset: 0x0001C517
			public string jsapi_ticket { get; set; }

			// Token: 0x1700003B RID: 59
			// (get) Token: 0x06000169 RID: 361 RVA: 0x0001E320 File Offset: 0x0001C520
			// (set) Token: 0x0600016A RID: 362 RVA: 0x0001E337 File Offset: 0x0001C537
			public string url { get; set; }
		}
	}
}
