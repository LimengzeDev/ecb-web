using System;
using System.Data;
using System.IO;
using System.Linq;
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

namespace YunEdu.Web
{
	// Token: 0x02000314 RID: 788
	public class XueYun : Page
	{
		// Token: 0x06001665 RID: 5733 RVA: 0x00161150 File Offset: 0x0015F350
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ReturnUrl"]))
			{
				this.hid_returnUrl.Value = "/xueyun.aspx?ReturnUrl=" + base.Request.QueryString["ReturnUrl"];
			}
			else
			{
				this.hid_returnUrl.Value = "/xueyun.aspx";
			}
			this._domain = DESEncrypt.Encrypt(base.Request.Url.Authority.ToLower(), "Xue@Yun%66");
			this.InitPageView();
			if (!base.IsPostBack)
			{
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
				string a2;
				if (a == "1" && (a2 = text) != null)
				{
					if (!(a2 == "login"))
					{
						return;
					}
					this.UserLogin();
				}
			}
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x00161380 File Offset: 0x0015F580
		private void InitPageView()
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(base.Server.MapPath("/config/site.config.xml"));
			if (xmlDocument != null)
			{
				XmlNode xmlNode = xmlDocument.SelectSingleNode(string.Format("/config/Area[@domain='{0}']", this._domain));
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
								if (xmlNode3.Name == "midBgcolor")
								{
									this._midBgcolor = string.Format("background-color:{0}; ", xmlNode3.InnerText);
								}
								if (xmlNode3.Name == "midLoginBgcolor")
								{
									this._midLoginBgcolor = string.Format("background-color:{0}; ", xmlNode3.InnerText);
								}
								if (xmlNode3.Name == "topPic")
								{
									this._TopImage = "background: url(" + xmlNode3.InnerText + ") no-repeat 0 0;";
								}
								if (xmlNode3.Name == "midPic")
								{
									this._MidImage = "background: url(" + xmlNode3.InnerText + ") no-repeat 0 0;";
								}
								if (xmlNode3.Name == "bottomInfo")
								{
									this.litBottomInfo.Text = xmlNode3.InnerText;
								}
								if (xmlNode3.Name == "midLoginMsgColor")
								{
									this._midLoginMsgColor = xmlNode3.InnerText;
								}
								if (xmlNode3.Name == "midLoginForgetColor")
								{
									this._midLoginForgetColor = xmlNode3.InnerText;
								}
								if (xmlNode3.Name == "midLoginTextColor")
								{
									this._midLoginTextColor = xmlNode3.InnerText;
								}
								if (xmlNode3.Name == "midLoginTipColor")
								{
									this._midLoginTipColor = xmlNode3.InnerText;
								}
								if (xmlNode3.Name == "midLoginBorderBtnColor")
								{
									this._midLoginBorderBtnColor = xmlNode3.InnerText;
								}
								if (xmlNode3.Name == "midLoginBtnHoverColor")
								{
									this._midLoginBtnHoverColor = xmlNode3.InnerText;
								}
								if (xmlNode3.Name == "midLoginIconColor")
								{
									this._midLoginIconColor = xmlNode3.InnerText;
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

		// Token: 0x06001667 RID: 5735 RVA: 0x00161720 File Offset: 0x0015F920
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
						YunEdu.BLL.aspnet_Users aspnet_Users2 = new YunEdu.BLL.aspnet_Users();
						string text3 = aspnet_Users2.GetUserNameByMobilePhone(DESEncrypt.Encrypt(text));
						if (!string.IsNullOrEmpty(text3))
						{
							text = text3;
							user = Membership.GetUser(text);
						}
					}
					if (user == null)
					{
						YunEdu.BLL.aspnet_Users aspnet_Users3 = new YunEdu.BLL.aspnet_Users();
						string text3 = aspnet_Users3.GetUserNameByIdCardNo(text);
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
						string arg = "此用户因为错误登录次数过多已被系统锁定！请联系学校管理员解锁！";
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
						YunEdu.BLL.aspnet_Applications aspnet_Applications = new YunEdu.BLL.aspnet_Applications();
						aspnet_Applications.GetApplicationId();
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
						HttpCookie httpCookie2 = new HttpCookie("IsEnableWelcome");
						httpCookie2.Value = this._IsEnableWelcome.ToString();
						httpCookie2.Expires = expires;
						base.Response.Cookies.Add(httpCookie2);
						HttpCookie httpCookie3 = new HttpCookie("UseVersion");
						httpCookie3.Value = this._UseVersion.ToString();
						httpCookie3.Expires = expires;
						base.Response.Cookies.Add(httpCookie3);
						HttpCookie httpCookie4 = new HttpCookie("UserId");
						httpCookie4.Value = DESEncrypt.Encrypt(text4);
						httpCookie4.Expires = expires;
						base.Response.Cookies.Add(httpCookie4);
						HttpCookie httpCookie5 = new HttpCookie("UserName");
						httpCookie5.Value = DESEncrypt.Encrypt(text);
						httpCookie5.Expires = expires;
						base.Response.Cookies.Add(httpCookie5);
						string text6 = model.CName;
						if (string.IsNullOrEmpty(text6))
						{
							text6 = text;
						}
						HttpCookie httpCookie6 = new HttpCookie("UserCName");
						httpCookie6.Value = DESEncrypt.Encrypt(text6);
						httpCookie6.Expires = expires;
						base.Response.Cookies.Add(httpCookie6);
						string text7 = "/admin/images/photo_default.png";
						if (!string.IsNullOrWhiteSpace(model.Photo) && File.Exists(base.Server.MapPath(model.Photo)))
						{
							text7 = model.Photo;
						}
						HttpCookie httpCookie7 = new HttpCookie("UserPhoto");
						httpCookie7.Value = DESEncrypt.Encrypt(text7);
						httpCookie7.Expires = expires;
						base.Response.Cookies.Add(httpCookie7);
						YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
						new YunEdu.BLL.aspnet_UsersAuthority();
						string roleAuthorityByUser = aspnet_RolesAuthority.GetRoleAuthorityByUser(guid, model.ColumnPath, 3);
						this.Session["AuthorityStr"] = DESEncrypt.Encrypt(roleAuthorityByUser);
						HttpCookie httpCookie8 = new HttpCookie("RolesName");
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
						httpCookie8.Value = DESEncrypt.Encrypt(text8);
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
						string text9 = aspnet_Roles.GetRoleLevel(guid);
						if (text9 == null)
						{
							text9 = "";
						}
						HttpCookie httpCookie10 = new HttpCookie("RoleLevel");
						httpCookie10.Value = DESEncrypt.Encrypt(text9);
						httpCookie10.Expires = expires;
						base.Response.Cookies.Add(httpCookie10);
						if (rolesForUser.Contains("Parents"))
						{
							YunEdu.BLL.JC_StudentFamily jc_StudentFamily = new YunEdu.BLL.JC_StudentFamily();
							DataSet childs = jc_StudentFamily.GetChilds(new Guid(text4));
							if (childs != null && childs.Tables[0].Rows.Count == 1)
							{
								HttpCookie httpCookie11 = new HttpCookie("StudentId");
								httpCookie11.Value = DESEncrypt.Encrypt(childs.Tables[0].Rows[0]["StudentId"].ToString());
								httpCookie11.Expires = expires;
								base.Response.Cookies.Add(httpCookie11);
							}
						}
						string guidHash = AppConstants.GetGuidHash();
						string text10 = "1";
						HttpCookie httpCookie12 = new HttpCookie("tokenCookie", guidHash);
						httpCookie12.HttpOnly = true;
						httpCookie12.Expires = expires;
						base.Response.Cookies.Add(httpCookie12);
						HttpCookie httpCookie13 = new HttpCookie("refreshTime");
						httpCookie12.HttpOnly = true;
						httpCookie13.Value = DateTime.Now.ToString();
						httpCookie13.Expires = expires;
						this.Context.Response.Cookies.Add(httpCookie13);
						MembershipUser user2 = Membership.GetUser(text);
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
						s = string.Format("{{\"code\":\"err\",\"msg\":\"{0}\"}}", "登录验证失败，请确定用户名和密码是否正确！");
					}
				}
				else
				{
					s = string.Format("{{\"code\":\"ok\",\"msg\":\"{0}\"}}", this.GetGuidePage());
				}
			}
			catch (Exception ex)
			{
				s = string.Format("{{\"code\":\"err\",\"msg\":\"{0}\"}}", "消息：登录验证失败，原因：" + ex.Message.Replace("\r\n", ""));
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
			finally
			{
				base.Response.Write(s);
				base.Response.End();
			}
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x00162200 File Offset: 0x00160400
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

		// Token: 0x06001669 RID: 5737 RVA: 0x00162288 File Offset: 0x00160488
		private string GetGuidePage()
		{
			string result = "/Admin/index.aspx";
			this._UseVersion = base.Request.Cookies["UseVersion"].Value;
			this._IsEnableWelcome = (base.Request.Cookies["IsEnableWelcome"].Value.ToLower() == "true");
			if (this._UseVersion == "3.0")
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

		// Token: 0x040021EC RID: 8684
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040021ED RID: 8685
		private YunEdu.BLL.UserInfos_Teacher bllteacher = new YunEdu.BLL.UserInfos_Teacher();

		// Token: 0x040021EE RID: 8686
		public string _TopImage = string.Empty;

		// Token: 0x040021EF RID: 8687
		public string _MidImage = string.Empty;

		// Token: 0x040021F0 RID: 8688
		public string _loginTitle = string.Empty;

		// Token: 0x040021F1 RID: 8689
		public string _favicon = string.Empty;

		// Token: 0x040021F2 RID: 8690
		public string _midBgcolor = string.Empty;

		// Token: 0x040021F3 RID: 8691
		public string _midLoginMsgColor = string.Empty;

		// Token: 0x040021F4 RID: 8692
		public string _midLoginForgetColor = string.Empty;

		// Token: 0x040021F5 RID: 8693
		public string _midLoginBgcolor = string.Empty;

		// Token: 0x040021F6 RID: 8694
		public string _midLoginTextColor = string.Empty;

		// Token: 0x040021F7 RID: 8695
		public string _midLoginTipColor = string.Empty;

		// Token: 0x040021F8 RID: 8696
		public string _midLoginBorderBtnColor = string.Empty;

		// Token: 0x040021F9 RID: 8697
		public string _midLoginBtnHoverColor = string.Empty;

		// Token: 0x040021FA RID: 8698
		public string _midLoginIconColor = string.Empty;

		// Token: 0x040021FB RID: 8699
		private string _domain = "AFE64E7388CD73268CBAF94F1611526B0EAE2924A00A0553";

		// Token: 0x040021FC RID: 8700
		private bool _IsEnableWelcome = true;

		// Token: 0x040021FD RID: 8701
		private string _UseVersion = "4.0";

		// Token: 0x040021FE RID: 8702
		private string _t = "";

		// Token: 0x040021FF RID: 8703
		protected HtmlForm form1;

		// Token: 0x04002200 RID: 8704
		protected HiddenField hid_returnUrl;

		// Token: 0x04002201 RID: 8705
		protected Literal lblMsg;

		// Token: 0x04002202 RID: 8706
		protected Literal litBottomInfo;
	}
}
