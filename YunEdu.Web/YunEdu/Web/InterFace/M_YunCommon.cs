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
using WeiXin.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Web.InterFace
{
	// Token: 0x02000209 RID: 521
	public class M_YunCommon : IHttpHandler, IRequiresSessionState
	{
		// Token: 0x06000F2C RID: 3884 RVA: 0x0013F904 File Offset: 0x0013DB04
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.Form["type"];
			string key;
			switch (key = text)
			{
			case "IsStudentOrParent":
				this.IsStudentOrParent(context);
				return;
			case "validateLogin":
				this.ValidateLogin(context);
				return;
			case "ValidateAuthority":
				this.ValidateAuthority(context);
				return;
			case "getDMenuId":
				this.GetDMenuId(context);
				return;
			case "GetJsApiTicket":
				this.GetJsApiTicket(context);
				return;
			case "DownloadImg":
				this.DownloadImg(context);
				break;

				return;
			}
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x0013F9FC File Offset: 0x0013DBFC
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

		// Token: 0x06000F2E RID: 3886 RVA: 0x0013FA74 File Offset: 0x0013DC74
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

		// Token: 0x06000F2F RID: 3887 RVA: 0x0013FC48 File Offset: 0x0013DE48
		private void ValidateLogin(HttpContext context)
		{
			string s = string.Empty;
			string text = string.Empty;
			string text2 = context.Request.Form["Url"];
			string text3 = context.Request.Form["code"];
			string s2 = context.Request.Form["agentId"];
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			bool flag = false;
			bool flag2 = false;
			if (!context.User.Identity.IsAuthenticated || context.Request.Cookies["UserId"] == null)
			{
				if (!string.IsNullOrEmpty(text3))
				{
					if (string.IsNullOrEmpty(text3))
					{
						goto IL_284;
					}
					try
					{
						QyUserApi qyUserApi = new QyUserApi();
						QyGetUserIdResult userInfo = qyUserApi.GetUserInfo(int.Parse(s2), text3);
						if (userInfo != null && !string.IsNullOrEmpty(userInfo.UserId))
						{
							if (this.Login(context, userInfo.UserId, ref dictionary))
							{
								flag = true;
								flag2 = true;
							}
							text = dictionary["message"];
						}
						goto IL_284;
					}
					catch (Exception)
					{
						goto IL_284;
					}
				}
				YunEdu.BLL.wx_config wx_config = new YunEdu.BLL.wx_config();
				string str = string.Empty;
				string text4 = "http://" + HttpContext.Current.Request.Url.Authority;
				DataSet list = wx_config.GetList(string.Format("DomainName='{0}'", DESEncrypt.Encrypt(text4, "Xue@Yun%66")));
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					DataRow dataRow = list.Tables[0].Rows[0];
					if (dataRow["IsEnabled"] != null && (dataRow["IsEnabled"].ToString() == "1" || dataRow["IsEnabled"].ToString().ToLower() == "true") && dataRow["Indate"] != null)
					{
						DateTime t = DateTime.Parse(DESEncrypt.Decrypt(dataRow["Indate"].ToString(), "Xue@Yun%66"));
						if (DateTime.Now <= t)
						{
							str = dataRow["CorpID"].ToString();
						}
					}
				}
				string str2 = string.Format("https://open.weixin.qq.com/connect/oauth2/authorize?appid=" + str + "&redirect_uri={0}&response_type=code&scope=snsapi_base&state=#wechat_redirect", context.Server.UrlEncode(text2));
				s = "{\"code\":\"error\",\"url\":\"" + str2 + "\"}";
				context.Response.Write(s);
				context.Response.End();
				return;
			}
			flag = true;
			IL_284:
			if (flag)
			{
				if (flag2)
				{
					s = string.Concat(new string[]
					{
						"{\"code\":\"ok\",\"Wx_yun_AuthorityStr\":\"",
						dictionary["Wx_yun_AuthorityStr"],
						"\",\"Wx_oa_AuthorityStr\":\"",
						dictionary["Wx_oa_AuthorityStr"],
						"\"}"
					});
				}
				else
				{
					s = "{\"code\":\"ok\"}";
				}
			}
			else
			{
				text2 = "/m/m_AuthorityError.html";
				s = string.Concat(new string[]
				{
					"{\"code\":\"error\",\"url\":\"",
					text2,
					"\",\"message\":\"",
					text,
					"\"}"
				});
			}
			context.Response.Write(s);
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x0013FF90 File Offset: 0x0013E190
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
								DataSet list2 = aspnet_Modules_m.GetList(string.Format(" charindex(lower(ModuleUrl), '{0}')>0 and ButtonID='{1}' and IsButton=1 ", text3, text4));
								if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
								{
									flag2 = true;
									text2 = list2.Tables[0].Rows[0]["ModuleId"].ToString();
								}
							}
						}
						if (flag2 && text7.Contains(string.Format("|{0}|", text2)))
						{
							flag = true;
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
			catch (Exception)
			{
				flag = false;
			}
			string text8 = "/m/m_AuthorityError.html";
			string s;
			if (flag)
			{
				if (this._ac.RoleLevel.Contains(8.ToString()) || this._ac.RoleLevel.Contains(7.ToString()))
				{
					WeiXin.BLL.wx_module_config wx_module_config = new WeiXin.BLL.wx_module_config();
					WeiXin.Model.wx_module_config model = wx_module_config.GetModel(AdminCommonJC.ApplicationId, this._ac.modelAreaUser.ColumnID, text2);
					if (model != null && model.IsFree)
					{
						s = "{\"code\":\"ok\"}";
					}
					else if (this.ValidateUserRight(CodeTable.PaymentModule.WeiXin, this._ac.modelAreaUser.ColumnID.ToString(), this._ac.UserId))
					{
						s = "{\"code\":\"ok\"}";
					}
					else
					{
						text8 = "/m/m_Overdue.html";
						s = "{\"code\":\"error\",\"returnUrl\":\"" + text8 + "\",\"message\":\"未购买微信功能！\"}";
					}
				}
				else
				{
					s = "{\"code\":\"ok\"}";
				}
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

		// Token: 0x06000F31 RID: 3889 RVA: 0x00140320 File Offset: 0x0013E520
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
					new YunEdu.BLL.SMS_Records_Detail();
					YunEdu.Model.SMS_BuyModule model2 = sms_BuyModule.GetModel(model.Id, new Guid(userId));
					if (model2 != null && now >= model2.EffectiveStartTime.Value && now <= model2.EffectiveEndTime.Value)
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x001403CC File Offset: 0x0013E5CC
		private bool Login(HttpContext context, string userName, ref Dictionary<string, string> authorityStr)
		{
			bool result = false;
			try
			{
				string text = userName;
				if (context.User.Identity.IsAuthenticated && context.Request.Cookies["UserId"] == null)
				{
					this.Loginout();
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
					if (user != null && !user.IsLockedOut)
					{
						string text3 = user.ProviderUserKey.ToString();
						Guid guid = new Guid(text3);
						YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
						YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(guid);
						YunEdu.BLL.JC_Config jc_Config = new YunEdu.BLL.JC_Config();
						YunEdu.Model.JC_Config model2 = jc_Config.GetModel(model.ColumnID);
						if (model2 != null && !model2.IsEnabled)
						{
							throw new Exception("系统状态未启用！");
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
						string text5 = "";
						new YunEdu.BLL.aspnet_RolesAuthority();
						YunEdu.BLL.aspnet_RolesAuthority_m aspnet_RolesAuthority_m = new YunEdu.BLL.aspnet_RolesAuthority_m();
						new YunEdu.BLL.aspnet_UsersAuthority();
						string roleAuthorityByUser = aspnet_RolesAuthority_m.GetRoleAuthorityByUser(new Guid("03E4BBED-C6F0-44A4-8E39-ED055E26A85F"), guid, model.ColumnPath);
						authorityStr.Add("Wx_yun_AuthorityStr", DESEncrypt.Encrypt(roleAuthorityByUser));
						authorityStr.Add("Wx_oa_AuthorityStr", DESEncrypt.Encrypt(text5));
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
						string text8 = aspnet_Roles.GetRoleLevel(guid);
						if (text8 == null)
						{
							text8 = "";
						}
						HttpCookie httpCookie7 = new HttpCookie("RoleLevel");
						httpCookie7.Value = DESEncrypt.Encrypt(text8);
						httpCookie7.Expires = expires;
						context.Response.Cookies.Add(httpCookie7);
						result = true;
					}
				}
				else
				{
					result = true;
				}
			}
			catch (Exception ex)
			{
				authorityStr["message"] = ex.Message;
				result = false;
				this.Loginout();
			}
			return result;
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x0014095C File Offset: 0x0013EB5C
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

		// Token: 0x06000F34 RID: 3892 RVA: 0x00140A4C File Offset: 0x0013EC4C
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

		// Token: 0x06000F35 RID: 3893 RVA: 0x00140ABC File Offset: 0x0013ECBC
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

		// Token: 0x06000F36 RID: 3894 RVA: 0x00140BB0 File Offset: 0x0013EDB0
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

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000F37 RID: 3895 RVA: 0x00140BFD File Offset: 0x0013EDFD
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001F63 RID: 8035
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0200020A RID: 522
		private class JsTicket
		{
			// Token: 0x170000AC RID: 172
			// (get) Token: 0x06000F39 RID: 3897 RVA: 0x00140C13 File Offset: 0x0013EE13
			// (set) Token: 0x06000F3A RID: 3898 RVA: 0x00140C1B File Offset: 0x0013EE1B
			public string appId { get; set; }

			// Token: 0x170000AD RID: 173
			// (get) Token: 0x06000F3B RID: 3899 RVA: 0x00140C24 File Offset: 0x0013EE24
			// (set) Token: 0x06000F3C RID: 3900 RVA: 0x00140C2C File Offset: 0x0013EE2C
			public string timestamp { get; set; }

			// Token: 0x170000AE RID: 174
			// (get) Token: 0x06000F3D RID: 3901 RVA: 0x00140C35 File Offset: 0x0013EE35
			// (set) Token: 0x06000F3E RID: 3902 RVA: 0x00140C3D File Offset: 0x0013EE3D
			public string nonceStr { get; set; }

			// Token: 0x170000AF RID: 175
			// (get) Token: 0x06000F3F RID: 3903 RVA: 0x00140C46 File Offset: 0x0013EE46
			// (set) Token: 0x06000F40 RID: 3904 RVA: 0x00140C4E File Offset: 0x0013EE4E
			public string signature { get; set; }

			// Token: 0x170000B0 RID: 176
			// (get) Token: 0x06000F41 RID: 3905 RVA: 0x00140C57 File Offset: 0x0013EE57
			// (set) Token: 0x06000F42 RID: 3906 RVA: 0x00140C5F File Offset: 0x0013EE5F
			public string jsapi_ticket { get; set; }

			// Token: 0x170000B1 RID: 177
			// (get) Token: 0x06000F43 RID: 3907 RVA: 0x00140C68 File Offset: 0x0013EE68
			// (set) Token: 0x06000F44 RID: 3908 RVA: 0x00140C70 File Offset: 0x0013EE70
			public string url { get; set; }
		}
	}
}
