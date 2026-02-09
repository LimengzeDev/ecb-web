using System;
using System.Data;
using System.IO;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.SSO;

namespace WXZB.Web
{
	// Token: 0x02000003 RID: 3
	public class qylogin : Page
	{
		// Token: 0x06000003 RID: 3 RVA: 0x000020D0 File Offset: 0x000002D0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ReturnUrl"]))
			{
				this.hid_returnUrl.Value = "/Qylogin.aspx?ReturnUrl=" + base.Request.QueryString["ReturnUrl"];
			}
			else
			{
				this.hid_returnUrl.Value = "/Qylogin.aspx";
			}
			if (!base.IsPostBack)
			{
				this.InitPageView();
				if (!string.IsNullOrEmpty(base.Request.QueryString["e"]))
				{
					this.lblMsg.Text = Suggestion.SuggestionMessage(base.Request.QueryString["e"]);
				}
				if (base.User.Identity.IsAuthenticated && base.Request.Cookies["UserName"] != null)
				{
					HttpCookie httpCookie = base.Request.Cookies["tokenCookie"];
					if (httpCookie != null && !string.IsNullOrEmpty(httpCookie.Value))
					{
						string url = this.ReturnToSite(httpCookie.Value, (this.Session["LoginServer"] == null) ? "1" : this.Session["LoginServer"].ToString());
						base.Response.Redirect(url);
					}
					else
					{
						base.Response.Redirect(this.GetGuidePage());
					}
				}
				else
				{
					FormsAuthentication.SignOut();
					this.Session["AuthorityStr"] = null;
				}
				if (base.Request.QueryString["t"] != null)
				{
					this._t = base.Request.QueryString["t"].ToString();
				}
				string a = base.Request.Form["ajax"];
				string text = base.Request.Form["action"];
				if (a == "1")
				{
					string text2 = text;
					if (text2 != null)
					{
						if (text2 == "login")
						{
							this.UserLogin();
						}
					}
				}
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002324 File Offset: 0x00000524
		private void InitPageView()
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(base.Server.MapPath("/config/site.config.xml"));
			if (xmlDocument != null)
			{
				string arg = DESEncrypt.Encrypt(base.Request.Url.Authority.ToLower(), "Xue@Yun%66");
				XmlNode xmlNode = xmlDocument.SelectSingleNode(string.Format("/config/Area[@domain='{0}']", arg));
				if (xmlNode == null)
				{
					xmlNode = xmlDocument.SelectSingleNode(string.Format("/config/Area[@configId='{0}']", "00000000-0000-0000-0000-000000000000"));
				}
				if (xmlNode != null)
				{
					string value = xmlNode.Attributes["name"].Value;
					if (string.IsNullOrEmpty(value))
					{
						this._loginTitle = "学云教育云平台";
					}
					else
					{
						this._loginTitle = value;
					}
					foreach (object obj in xmlNode)
					{
						XmlNode xmlNode2 = (XmlNode)obj;
						if (xmlNode2.Name == "login")
						{
							foreach (object obj2 in xmlNode2.ChildNodes)
							{
								XmlNode xmlNode3 = (XmlNode)obj2;
								if (xmlNode3.Name == "bottomInfo")
								{
									this.litBottomInfo.Text = xmlNode3.InnerText;
								}
								if (xmlNode3.Name == "midLoginTextColor")
								{
									this._midLoginTextColor = xmlNode3.InnerText;
								}
								if (xmlNode3.Name == "midLoginTipColor")
								{
									this._midLoginTipColor = xmlNode3.InnerText;
								}
							}
						}
						if (xmlNode2.Name == "browser")
						{
							foreach (object obj3 in xmlNode2.ChildNodes)
							{
								XmlNode xmlNode4 = (XmlNode)obj3;
								if (xmlNode4.Name == "ico")
								{
									this._favicon = xmlNode4.InnerText;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000261C File Offset: 0x0000081C
		private void UserLogin()
		{
			string s = "";
			try
			{
				string text = base.Request.Form["txtUserName"].Trim();
				string text2 = base.Request.Form["txtPwd"].Trim();
				string a = base.Request.Form["txtVerify"].Trim().ToLower();
				if (text == "" || text2 == "")
				{
					string arg = "消息：用户名和密码不能为空！";
					s = string.Format("{{\"code\":\"err\",\"msg\":\"{0}\"}}", arg);
				}
				else if (a == "")
				{
					string arg = "消息：验证码不能为空！";
					s = string.Format("{{\"code\":\"err\",\"msg\":\"{0}\"}}", arg);
				}
				else if (a != DESEncrypt.Decrypt(base.Request.Cookies["ckcode"].Value))
				{
					string arg = "消息：验证码不正确！";
					s = string.Format("{{\"code\":\"err\",\"msg\":\"{0}\"}}", arg);
				}
				else if (!base.User.Identity.IsAuthenticated)
				{
					MembershipUser user = Membership.GetUser(text);
					if (user == null)
					{
						YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
						string text3 = aspnet_Users.GetUserNameByAliasAccount(text);
						if (!string.IsNullOrEmpty(text3))
						{
							text = text3;
							user = Membership.GetUser(text);
						}
					}
					if (user == null)
					{
						YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
						string text3 = aspnet_Users.GetUserNameByIdCardNo(text);
						if (!string.IsNullOrEmpty(text3))
						{
							text = text3;
							user = Membership.GetUser(text);
						}
					}
					if (user == null)
					{
						string arg = "消息：无效的用户名！";
						s = string.Format("{{\"code\":\"err\",\"msg\":\"{0}\"}}", arg);
					}
					else if (user.IsLockedOut)
					{
						string arg = "消息：此用户因为错误登录次数过多已被系统锁定！请联系学校管理员解锁！";
						s = string.Format("{{\"code\":\"err\",\"msg\":\"{0}\"}}", arg);
					}
					else if (Membership.ValidateUser(text, text2))
					{
						this.Session["AuthorityStr"] = null;
						this.Session.Clear();
						string text4 = user.ProviderUserKey.ToString();
						Guid guid = new Guid(text4);
						YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
						YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(guid);
						string text5 = DESEncrypt.Encrypt(text2, "t@oZh1#888~");
						if (model.DPassword != text5)
						{
							model.DPassword = text5;
							aspnet_Membership.Update(model);
						}
						YunEdu.BLL.JC_Config jc_Config = new YunEdu.BLL.JC_Config();
						YunEdu.Model.JC_Config model2 = jc_Config.GetModel(model.ColumnID);
						if (model2 != null)
						{
							this._IsEnableWelcome = model2.IsEnableWelcome;
							if (!model2.IsEnabled)
							{
								throw new Exception("系统状态未启用！");
							}
							if (DateTime.Now > DateTime.Parse(DESEncrypt.Decrypt(model2.Indate, "Xue@Yun%66")))
							{
								throw new Exception("系统授权已过期！");
							}
						}
						else
						{
							model2 = jc_Config.GetModel(model.ColumnPath);
							if (model2 != null)
							{
								this._IsEnableWelcome = model2.IsEnableWelcome;
								if (!model2.IsEnabled)
								{
									throw new Exception("系统状态未启用！");
								}
								if (DateTime.Now > DateTime.Parse(DESEncrypt.Decrypt(model2.Indate, "Xue@Yun%66")))
								{
									throw new Exception("系统授权已过期！");
								}
							}
						}
						YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
						Guid applicationId = aspnet_Applications.GetApplicationId();
						YunEdu.BLL.Site_Logs site_Logs = new YunEdu.BLL.Site_Logs();
						site_Logs.Add(new YunEdu.Model.Site_Logs
						{
							TbName = "aspnet_Membership;aspnet_Users",
							PrimaryKeyValue = text4,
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
						FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1, text, DateTime.Now, expires.AddMinutes(-10.0), true, base.Request.UserHostAddress, FormsAuthentication.FormsCookiePath);
						string value = FormsAuthentication.Encrypt(ticket);
						HttpCookie httpCookie = new HttpCookie(FormsAuthentication.FormsCookieName, value);
						httpCookie.HttpOnly = true;
						httpCookie.Path = FormsAuthentication.FormsCookiePath;
						httpCookie.Expires = expires;
						base.Response.Cookies.Add(httpCookie);
						HttpCookie httpCookie2 = new HttpCookie("UserId");
						httpCookie2.Value = DESEncrypt.Encrypt(text4);
						httpCookie2.Expires = expires;
						base.Response.Cookies.Add(httpCookie2);
						HttpCookie httpCookie3 = new HttpCookie("UserName");
						httpCookie3.Value = DESEncrypt.Encrypt(text);
						httpCookie3.Expires = expires;
						base.Response.Cookies.Add(httpCookie3);
						YunEdu.BLL.aspnet_Users aspnet_Users2 = new YunEdu.BLL.aspnet_Users();
						string text6 = aspnet_Users2.GetCName(guid);
						if (string.IsNullOrEmpty(text6))
						{
							text6 = text;
						}
						HttpCookie httpCookie4 = new HttpCookie("UserCName");
						httpCookie4.Value = DESEncrypt.Encrypt(text6);
						httpCookie4.Expires = expires;
						base.Response.Cookies.Add(httpCookie4);
						HttpCookie httpCookie5 = new HttpCookie("IsEnableWelcome");
						httpCookie5.Value = "false";
						httpCookie5.Expires = expires;
						base.Response.Cookies.Add(httpCookie5);
						string text7 = "/admin/images/photo_default.png";
						if (!string.IsNullOrWhiteSpace(model.Photo) && File.Exists(base.Server.MapPath(model.Photo)))
						{
							text7 = model.Photo;
						}
						HttpCookie httpCookie6 = new HttpCookie("UserPhoto");
						httpCookie6.Value = DESEncrypt.Encrypt(text7);
						httpCookie6.Expires = expires;
						base.Response.Cookies.Add(httpCookie6);
						YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
						YunEdu.BLL.aspnet_UsersAuthority aspnet_UsersAuthority = new YunEdu.BLL.aspnet_UsersAuthority();
						string roleAuthorityByUser = aspnet_RolesAuthority.GetRoleAuthorityByUser(guid, model.ColumnPath, 3);
						this.Session["AuthorityStr"] = DESEncrypt.Encrypt(roleAuthorityByUser);
						HttpCookie httpCookie7 = new HttpCookie("RolesName");
						string[] rolesForUser = Roles.GetRolesForUser(text);
						if (rolesForUser == null || rolesForUser.Length == 0)
						{
							throw new Exception("当前用户没有配置角色！");
						}
						string text8 = "";
						foreach (string str in rolesForUser)
						{
							text8 = text8 + str + ",";
						}
						httpCookie7.Value = DESEncrypt.Encrypt(text8);
						httpCookie7.Expires = expires;
						base.Response.Cookies.Add(httpCookie7);
						YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
						string roleDesciption = aspnet_Roles.GetRoleDesciption(applicationId, guid);
						if (string.IsNullOrEmpty(roleDesciption))
						{
							throw new Exception("当前用户没有配置数据中心角色！");
						}
						HttpCookie httpCookie8 = new HttpCookie("RolesDescription");
						httpCookie8.Value = DESEncrypt.Encrypt(roleDesciption);
						httpCookie8.Expires = expires;
						base.Response.Cookies.Add(httpCookie8);
						string text9 = aspnet_Roles.GetRoleLevel(applicationId, guid);
						if (text9 == null)
						{
							text9 = "";
						}
						HttpCookie httpCookie9 = new HttpCookie("RoleLevel");
						httpCookie9.Value = DESEncrypt.Encrypt(text9);
						httpCookie9.Expires = expires;
						base.Response.Cookies.Add(httpCookie9);
						string guidHash = AppConstants.GetGuidHash();
						string text10 = "1";
						HttpCookie httpCookie10 = new HttpCookie("tokenCookie", guidHash);
						httpCookie10.HttpOnly = true;
						httpCookie10.Expires = expires;
						base.Response.Cookies.Add(httpCookie10);
						HttpCookie httpCookie11 = new HttpCookie("refreshTime");
						httpCookie10.HttpOnly = true;
						httpCookie11.Value = DateTime.Now.ToString();
						httpCookie11.Expires = expires;
						this.Context.Response.Cookies.Add(httpCookie11);
						MembershipUser user2 = Membership.GetUser(text);
						YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(user.ProviderUserKey.ToString()));
						YunEdu.Model.BM_Areas modelByUserName = this.bllArea.GetModelByUserName(text);
						YunEdu.Model.UserInfos_Teacher model3 = this.bllteacher.GetModel(new Guid(user2.ProviderUserKey.ToString()));
						string[] rolesForUser2 = Roles.GetRolesForUser(text);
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
						LoginApp.SetUserOnline(user2.ProviderUserKey.ToString(), text, guidHash, LoginApp.GetUserFrom(base.Request.QueryString["ReturnUrl"]), role, user2.Email, columnId, columnPath, HttpContext.Current, text10);
						this.Session["LoginServer"] = text10;
						string arg2 = this.ReturnToSite(guidHash, text10);
						s = string.Format("{{\"code\":\"ok\",\"msg\":\"{0}\"}}", arg2);
					}
					else
					{
						s = string.Format("{{\"code\":\"err\",\"msg\":\"{0}\"}}", "消息：登录验证失败，请确定用户名和密码是否正确！");
					}
				}
				else
				{
					s = string.Format("{{\"code\":\"ok\",\"msg\":\"{0}\"}}", this.GetGuidePage());
				}
			}
			catch (Exception ex)
			{
				s = string.Format("{{\"code\":\"err\",\"msg\":\"{0}\"}}", "消息：登录验证失败，原因：" + ex.Message);
				FormsAuthentication.SignOut();
				int count = base.Request.Cookies.Count;
				for (int j = 0; j < count; j++)
				{
					string name = base.Request.Cookies[j].Name;
					HttpCookie httpCookie12 = new HttpCookie(name);
					httpCookie12.Value = "";
					httpCookie12.Expires = DateTime.Now.AddDays(-1.0);
					base.Response.Cookies.Add(httpCookie12);
				}
				this.Session["AuthorityStr"] = null;
				this.Session.Clear();
				this.Session.Abandon();
			}
			finally
			{
				base.Response.Write(s);
				base.Response.End();
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00003258 File Offset: 0x00001458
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

		// Token: 0x06000007 RID: 7 RVA: 0x000032F4 File Offset: 0x000014F4
		private string GetGuidePage()
		{
			return "/Admin/main.aspx";
		}

		// Token: 0x04000003 RID: 3
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000004 RID: 4
		private YunEdu.BLL.UserInfos_Teacher bllteacher = new YunEdu.BLL.UserInfos_Teacher();

		// Token: 0x04000005 RID: 5
		public string _TopImage = string.Empty;

		// Token: 0x04000006 RID: 6
		public string _MidImage = string.Empty;

		// Token: 0x04000007 RID: 7
		public string _loginTitle = string.Empty;

		// Token: 0x04000008 RID: 8
		public string _favicon = string.Empty;

		// Token: 0x04000009 RID: 9
		public string _midBgcolor = string.Empty;

		// Token: 0x0400000A RID: 10
		public string _midLoginMsgColor = string.Empty;

		// Token: 0x0400000B RID: 11
		public string _midLoginForgetColor = string.Empty;

		// Token: 0x0400000C RID: 12
		public string _midLoginBgcolor = string.Empty;

		// Token: 0x0400000D RID: 13
		public string _midLoginTextColor = string.Empty;

		// Token: 0x0400000E RID: 14
		public string _midLoginTipColor = string.Empty;

		// Token: 0x0400000F RID: 15
		public string _midLoginBorderBtnColor = string.Empty;

		// Token: 0x04000010 RID: 16
		public string _midLoginBtnHoverColor = string.Empty;

		// Token: 0x04000011 RID: 17
		public string _midLoginIconColor = string.Empty;

		// Token: 0x04000012 RID: 18
		private bool _IsEnableWelcome = true;

		// Token: 0x04000013 RID: 19
		private string _t = "";

		// Token: 0x04000014 RID: 20
		protected HtmlForm form1;

		// Token: 0x04000015 RID: 21
		protected HiddenField hid_returnUrl;

		// Token: 0x04000016 RID: 22
		protected Literal lblMsg;

		// Token: 0x04000017 RID: 23
		protected Literal litBottomInfo;
	}
}
