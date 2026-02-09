using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using OA.BLL;
using OA.Common;
using OA.Common.DEncrypt;
using OA.Model;
using OA.SSO;

namespace OA.Modules.Page
{
	// Token: 0x02000005 RID: 5
	public class AdminHomePage : Page
	{
		// Token: 0x0600000B RID: 11 RVA: 0x000023A4 File Offset: 0x000005A4
		public AdminHomePage()
		{
			base.PreInit += this.AdminHomePage_PreInit;
			base.Error += this.AdminHomePage_Error;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002414 File Offset: 0x00000614
		private void AdminHomePage_PreInit(object sender, EventArgs e)
		{
			if (base.User.Identity.IsAuthenticated)
			{
				if (base.Request.Cookies["RolesName"] == null)
				{
					FormsAuthentication.SignOut();
					throw new Exception("登录超时，请重新登录！");
				}
				this.RoleList = DESEncrypt.Decrypt(base.Request.Cookies["RolesName"].Value).Split(new char[]
				{
					','
				});
				if (base.Request.Cookies["AuthorityStr"] == null && this.Session["AuthorityStr"] == null)
				{
					FormsAuthentication.SignOut();
					this.Session["AuthorityStr"] = null;
					throw new Exception("登录超时，请重新登录！");
				}
				if (base.Request.Cookies["AuthorityStr"] != null)
				{
					this.AuthorityStr = DESEncrypt.Decrypt(base.Request.Cookies["AuthorityStr"].Value);
				}
				else
				{
					this.AuthorityStr = DESEncrypt.Decrypt(this.Session["AuthorityStr"].ToString());
				}
				OA.BLL.aspnet_Modules aspnet_Modules = new OA.BLL.aspnet_Modules();
				string text = base.Request.Url.AbsolutePath.ToLower();
				string text2 = base.Request.Url.PathAndQuery.ToLower();
				string str = new FileInfo(base.Server.MapPath(text)).Name + base.Request.Url.Query;
				string text3 = base.Request.QueryString["MenuId"];
				string text4 = base.Request.QueryString["CtlId"];
				string text5 = "";
				string text6 = base.Request.QueryString["purl"];
				if (!string.IsNullOrEmpty(text6))
				{
					text = DESEncrypt.Decrypt(text6);
				}
				List<string> list = new List<string>();
				list.Add("/ajax/");
				list.Add("/api/");
				list.Add("/cms/");
				List<string> list2 = new List<string>();
				list2.Add("/admin/index.aspx");
				list2.Add("/admin/home.aspx");
				list2.Add("/admin/messages.aspx");
				list2.Add("/admin/admin_messages.aspx");
				list2.Add("/admin/userchiose.aspx");
				bool flag = false;
				for (int i = 0; i < list.Count; i++)
				{
					string text7 = list[i] + str;
					if (text7.ToLower().Equals(text2.ToLower()))
					{
						flag = true;
						break;
					}
				}
				if (!flag && !list2.Contains(text.ToLower()))
				{
					if (!string.IsNullOrEmpty(text3))
					{
						text5 = DESEncrypt.Decrypt(text3);
						DataSet list3 = aspnet_Modules.GetList(string.Format(" charindex(lower(ModuleUrl), '{0}')>0 and ModuleId='{1}' and IsButton=0 ", text2, text5));
						if (list3 != null)
						{
							int count = list3.Tables[0].Rows.Count;
						}
					}
					if (!string.IsNullOrEmpty(text4))
					{
						DataSet list4 = aspnet_Modules.GetList(string.Format(" charindex(lower(ModuleUrl), '{0}')>0 and ButtonID='{1}' and IsButton=1 ", text2, text4));
						if (list4 != null && list4.Tables[0].Rows.Count > 0)
						{
							text5 = list4.Tables[0].Rows[0]["ModuleId"].ToString();
						}
					}
					if (!this.AuthorityStr.Contains(string.Format("|{0}|", text5)))
					{
						return;
					}
					DataSet list5 = aspnet_Modules.GetList(string.Format("ModuleId like '{0}%' and IsButton=1", text5));
					if (list5 != null && list5.Tables.Count > 0)
					{
						DataTable dataTable = list5.Tables[0];
						List<string> list6 = new List<string>();
						List<string> list7 = new List<string>();
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							list7.Add(dataRow["ButtonID"].ToString());
							if (this.AuthorityStr.Contains(string.Format("|{0}|", dataRow["ModuleId"])))
							{
								list6.Add(dataRow["ButtonID"].ToString());
							}
						}
						this.ControlList = list6;
						this.AllControlList = list7;
						return;
					}
				}
			}
			else
			{
				string rawUrl = base.Request.RawUrl;
				if (rawUrl != "")
				{
					DateTime expires = DateTime.Now.AddHours(5.0);
					HttpCookie httpCookie = new HttpCookie("backUrl");
					httpCookie.Value = rawUrl;
					httpCookie.Expires = expires;
					this.Context.Response.Cookies.Add(httpCookie);
				}
				base.Response.Redirect("/admin/login.aspx");
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002910 File Offset: 0x00000B10
		private void AdminHomePage_Error(object sender, EventArgs e)
		{
			string message = base.Server.GetLastError().Message;
			this.Session["SiteError"] = message;
			base.Server.ClearError();
			if (message.Contains("登录超时") || message.Contains("重新登录"))
			{
				base.Server.Transfer("/error.aspx?id=-1");
			}
			else
			{
				base.Server.Transfer("/error.aspx");
			}
			base.OnError(e);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x0000298D File Offset: 0x00000B8D
		protected void NoRight()
		{
			base.Response.Redirect("~/error/noright.htm", true);
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000029A0 File Offset: 0x00000BA0
		// (set) Token: 0x06000010 RID: 16 RVA: 0x000029A8 File Offset: 0x00000BA8
		public List<string> ControlList
		{
			get
			{
				return this._controlList;
			}
			set
			{
				this._controlList = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000029B1 File Offset: 0x00000BB1
		// (set) Token: 0x06000012 RID: 18 RVA: 0x000029B9 File Offset: 0x00000BB9
		public List<string> AllControlList
		{
			get
			{
				return this._allcontrolList;
			}
			set
			{
				this._allcontrolList = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000013 RID: 19 RVA: 0x000029C2 File Offset: 0x00000BC2
		// (set) Token: 0x06000014 RID: 20 RVA: 0x000029CA File Offset: 0x00000BCA
		public string AuthorityStr
		{
			get
			{
				return this._AuthorityStr;
			}
			set
			{
				this._AuthorityStr = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000029D3 File Offset: 0x00000BD3
		// (set) Token: 0x06000016 RID: 22 RVA: 0x000029DB File Offset: 0x00000BDB
		public string[] RoleList
		{
			get
			{
				return this._rolelist;
			}
			set
			{
				this._rolelist = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000029E4 File Offset: 0x00000BE4
		public static string ApplicationName
		{
			get
			{
				return ConfigurationManager.AppSettings["ApplicationName"];
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000029F8 File Offset: 0x00000BF8
		public static Guid ApplicationId
		{
			get
			{
				string text = "cache_aspnet_Applications";
				OA.Model.aspnet_Applications aspnet_Applications = DataCache.Get<OA.Model.aspnet_Applications>(text);
				OA.BLL.aspnet_Applications aspnet_Applications2 = new OA.BLL.aspnet_Applications();
				if (aspnet_Applications == null)
				{
					aspnet_Applications = aspnet_Applications2.GetModel(AdminHomePage.ApplicationName);
					DataCache.SetCache(text, aspnet_Applications);
				}
				return aspnet_Applications.ApplicationId;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002A34 File Offset: 0x00000C34
		public int ColumnID
		{
			get
			{
				if (this._columnId == 0)
				{
					OA.BLL.BM_Areas bm_Areas = new OA.BLL.BM_Areas();
					DataSet areaInfo = bm_Areas.GetAreaInfo(new Guid(this.UserId));
					if (areaInfo.Tables[0].Rows.Count > 0)
					{
						this._columnId = int.Parse(areaInfo.Tables[0].Rows[0]["ColumnID"].ToString());
					}
					else
					{
						this._columnId = 0;
					}
				}
				return this._columnId;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002ABC File Offset: 0x00000CBC
		public string ColumnPath
		{
			get
			{
				if (this._columnPath == "")
				{
					OA.BLL.BM_Areas bm_Areas = new OA.BLL.BM_Areas();
					DataSet areaInfo = bm_Areas.GetAreaInfo(new Guid(this.UserId));
					if (areaInfo.Tables[0].Rows.Count > 0)
					{
						this._columnPath = areaInfo.Tables[0].Rows[0]["ColumnPath"].ToString();
					}
					else
					{
						this._columnPath = "";
					}
				}
				return this._columnPath;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002B4C File Offset: 0x00000D4C
		public string[] RoleLevel
		{
			get
			{
				if (base.Request.Cookies["RoleLevel"] != null)
				{
					return DESEncrypt.Decrypt(base.Request.Cookies["RoleLevel"].Value).Split(new char[]
					{
						','
					});
				}
				throw new Exception("登录超时，请重新登录！");
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002BAC File Offset: 0x00000DAC
		public string UserId
		{
			get
			{
				if (base.User.Identity.IsAuthenticated)
				{
					MembershipUser user = Membership.GetUser();
					if (user != null)
					{
						return user.ProviderUserKey.ToString();
					}
					return "00000000-0000-0000-0000-000000000000";
				}
				else if (this.Session["MoocUserId"] != null)
				{
					if (this.Session["MoocUserId"].ToString().Equals(""))
					{
						return "00000000-0000-0000-0000-000000000000";
					}
					return this.Session["UserId"].ToString();
				}
				else
				{
					if (base.Request.Cookies["MoocUserId"] == null)
					{
						return "00000000-0000-0000-0000-000000000000";
					}
					if (base.Request.Cookies["MoocUserId"].Value.ToString().Equals(""))
					{
						return "00000000-0000-0000-0000-000000000000";
					}
					return base.Request.Cookies["MoocUserId"].Value.ToString();
				}
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002CA4 File Offset: 0x00000EA4
		public MembershipUser LoginUser
		{
			get
			{
				if (base.User.Identity.IsAuthenticated)
				{
					return Membership.GetUser();
				}
				if (this.Session["MoocUserId"] != null)
				{
					if (this.Session["MoocUserId"].ToString().Equals(""))
					{
						return null;
					}
					return Membership.GetUser(new Guid(this.Session["MoocUserId"].ToString()));
				}
				else
				{
					if (base.Request.Cookies["MoocUserId"] == null)
					{
						return null;
					}
					if (base.Request.Cookies["MoocUserId"].Value.ToString().Equals(""))
					{
						return null;
					}
					return Membership.GetUser(new Guid(base.Request.Cookies["MoocUserId"].Value.ToString()));
				}
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002DA0 File Offset: 0x00000FA0
		public string UserName
		{
			get
			{
				if (base.User.Identity.IsAuthenticated)
				{
					MembershipUser user = Membership.GetUser();
					if (user != null)
					{
						return user.UserName;
					}
					return "";
				}
				else if (this.Session["UserName"] != null)
				{
					if (this.Session["UserName"].ToString().Equals(""))
					{
						return "";
					}
					return this.Session["UserName"].ToString();
				}
				else
				{
					if (base.Request.Cookies["UserName"] == null)
					{
						return "";
					}
					if (base.Request.Cookies["UserName"].Value.ToString().Equals(""))
					{
						return "";
					}
					return base.Request.Cookies["UserName"].Value.ToString();
				}
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002E94 File Offset: 0x00001094
		public string GetUserRoleNav(string username)
		{
			string result;
			try
			{
				OA.BLL.OA_Menu oa_Menu = new OA.BLL.OA_Menu();
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				string[] rolesForUser = Roles.GetRolesForUser(username);
				if (rolesForUser.Length > 0)
				{
					string roleName = rolesForUser[0];
					stringBuilder.Append("<div class=\"dl-main-nav\">");
					stringBuilder.Append("<ul id=\"J_Nav\" class=\"nav-list ks-clear\">");
					stringBuilder.AppendFormat("<li class=\"nav-item dl-selected\"><a class=\"nav-home\"><span>{0}</span></a></li>", "管理首页");
					int num = 0;
					bool flag = false;
					foreach (object obj in oa_Menu.GetNavListByRoleName(roleName).Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow["MenuDepth"].ToString().Equals("0"))
						{
							flag = true;
							if (dataRow["MenuID"].ToString() == "700")
							{
								stringBuilder.AppendFormat("<li class=\"nav-item\"><a class=\"nav-myclass\" href=\"{0}\">{1}</a></li>", dataRow["MenuUrl"].ToString(), dataRow["MenuName"].ToString());
							}
							else
							{
								stringBuilder.AppendFormat("<li class=\"nav-item\"><a class=\"{0}\">{1}</a></li>", dataRow["IcoCss"].ToString(), dataRow["MenuName"].ToString());
								if (stringBuilder2.Length == 0)
								{
									stringBuilder2.Append("<script type=\"text/javascript\">");
									stringBuilder2.Append("var tdata={id:'0',homePage:'1',menu:[{text:'管理首页',items:[{id:'1',text:'管理首页',href: '/admin/home.aspx'},{id:'2',text:'我的消息',href: '/admin/admin_Messages.aspx'}]}]};");
								}
								else
								{
									stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
									stringBuilder2.Append("]}]};");
								}
								stringBuilder2.Append("var s" + num + " = {");
								stringBuilder2.Append("id: '" + dataRow["MenuID"].ToString() + "', menu: [");
							}
							num++;
						}
						else
						{
							if (dataRow["MenuDepth"].ToString().Equals(this._menudepth))
							{
								stringBuilder2.Append(string.Concat(new string[]
								{
									"{ id: '",
									dataRow["MenuID"].ToString(),
									"', text: '",
									dataRow["MenuName"].ToString(),
									"', href: '",
									dataRow["MenuUrl"].ToString(),
									"' },"
								}));
							}
							else
							{
								if (!flag)
								{
									stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
									stringBuilder2.Append("]},");
								}
								stringBuilder2.Append("{text: '" + dataRow["MenuName"].ToString() + "', items: [");
							}
							flag = false;
						}
					}
					if (!string.IsNullOrEmpty(stringBuilder2.ToString()))
					{
						stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
						stringBuilder2.Append("]}]};");
						stringBuilder2.Append("</script>");
						stringBuilder2.Append("<script type=\"text/javascript\">");
						stringBuilder2.Append("BUI.use('common/main', function () {");
						stringBuilder2.Append("var config = [];");
						stringBuilder2.Append("config.push(tdata);");
						for (int i = 0; i < num; i++)
						{
							stringBuilder2.Append("if (typeof (s" + i + ") != \"undefined\")");
							stringBuilder2.Append("config.push(s" + i + ");");
						}
						stringBuilder2.Append("new PageUtil.MainPage({");
						stringBuilder2.Append("modulesConfig: config");
						stringBuilder2.Append("});");
						stringBuilder2.Append("showTime();");
						stringBuilder2.Append("});");
						stringBuilder2.Append("</script>");
					}
					stringBuilder.Append("</ul>");
					stringBuilder.Append("</div>");
					stringBuilder.Append(stringBuilder2.ToString());
				}
				else
				{
					stringBuilder = new StringBuilder();
				}
				result = stringBuilder.ToString();
			}
			catch (Exception)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000032D0 File Offset: 0x000014D0
		public void validataAuthority(string ModuleName)
		{
			string[] rolesForUser = Roles.GetRolesForUser(this.LoginUser.UserName);
			if (rolesForUser.Length > 0)
			{
				string roleName = rolesForUser[0];
				if (!this.bllmenu.validataMenu(ModuleName, roleName))
				{
					base.Response.Redirect("~/error/noright.htm", true);
				}
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003318 File Offset: 0x00001518
		public string HeaderHtml(string userId)
		{
			string result;
			try
			{
				string absoluteUri = base.Request.Url.AbsoluteUri;
				this.sso_service_path = AppConnection.GetOauth(base.Request.Url.Authority.ToLower()).SSOServicePath;
				OA.BLL.aspnet_Users aspnet_Users = new OA.BLL.aspnet_Users();
				string cname = aspnet_Users.GetCName(new Guid(userId));
				string text = "【" + DESEncrypt.Decrypt(base.Request.Cookies["RolesDescription"].Value) + "】";
				if (userId != "")
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<ul>");
					stringBuilder.Append("<li><a href=\"" + this.sso_service_path + "\" target=\"_parent\">返回教育云</a></li>");
					stringBuilder.Append("<li><a href=\"javascript:logout();\" target=\"_parent\">[退出]</a></li>");
					stringBuilder.Append("</ul>");
					stringBuilder.Append("<div class=\"user\">");
					stringBuilder.AppendFormat("<span title={0}>{1}</span>", text, cname + text);
					stringBuilder.Append("<i>消息</i>");
					stringBuilder.AppendFormat("<b>{0}</b>", this.bllmessage.GetUserMessageCount(userId, false, false));
					stringBuilder.Append("</div>");
					result = stringBuilder.ToString();
				}
				else
				{
					result = "用户不存在";
				}
			}
			catch (Exception ex)
			{
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003490 File Offset: 0x00001690
		public string FooterHtml()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<div class=\"footer\">");
			stringBuilder.Append("<div class=\"footer-inner\">");
			stringBuilder.Append("2014 &copy; Jxteacher.com");
			stringBuilder.Append("</div>");
			stringBuilder.Append("<div class=\"footer-tools\">");
			stringBuilder.Append("<span class=\"go-top\">");
			stringBuilder.Append("<i class=\"fa fa-angle-up\"></i>");
			stringBuilder.Append("</span>");
			stringBuilder.Append("</div>");
			stringBuilder.Append("</div>");
			return stringBuilder.ToString();
		}

		// Token: 0x0400000A RID: 10
		private OA.BLL.OA_Menu bllmenu = new OA.BLL.OA_Menu();

		// Token: 0x0400000B RID: 11
		private OA.BLL.OA_Messages bllmessage = new OA.BLL.OA_Messages();

		// Token: 0x0400000C RID: 12
		private string _menudepth = "2";

		// Token: 0x0400000D RID: 13
		private string sso_service_path = "";

		// Token: 0x0400000E RID: 14
		private List<string> _controlList;

		// Token: 0x0400000F RID: 15
		private List<string> _allcontrolList;

		// Token: 0x04000010 RID: 16
		private string _AuthorityStr;

		// Token: 0x04000011 RID: 17
		private string[] _rolelist;

		// Token: 0x04000012 RID: 18
		private int _columnId;

		// Token: 0x04000013 RID: 19
		private string _columnPath = "";

		// Token: 0x02000006 RID: 6
		public class ModelList
		{
			// Token: 0x1700000F RID: 15
			// (get) Token: 0x06000023 RID: 35 RVA: 0x00003521 File Offset: 0x00001721
			// (set) Token: 0x06000024 RID: 36 RVA: 0x00003529 File Offset: 0x00001729
			public string Content { get; set; }

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x06000025 RID: 37 RVA: 0x00003532 File Offset: 0x00001732
			// (set) Token: 0x06000026 RID: 38 RVA: 0x0000353A File Offset: 0x0000173A
			public int totalPages { get; set; }

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x06000027 RID: 39 RVA: 0x00003543 File Offset: 0x00001743
			// (set) Token: 0x06000028 RID: 40 RVA: 0x0000354B File Offset: 0x0000174B
			public int totalCount { get; set; }
		}

		// Token: 0x02000007 RID: 7
		public class OperateResult
		{
			// Token: 0x17000012 RID: 18
			// (get) Token: 0x0600002A RID: 42 RVA: 0x0000355C File Offset: 0x0000175C
			// (set) Token: 0x0600002B RID: 43 RVA: 0x00003564 File Offset: 0x00001764
			public string Result { get; set; }

			// Token: 0x17000013 RID: 19
			// (get) Token: 0x0600002C RID: 44 RVA: 0x0000356D File Offset: 0x0000176D
			// (set) Token: 0x0600002D RID: 45 RVA: 0x00003575 File Offset: 0x00001775
			public string rType { get; set; }
		}

		// Token: 0x02000008 RID: 8
		public class Receive
		{
			// Token: 0x04000019 RID: 25
			public string Name = string.Empty;

			// Token: 0x0400001A RID: 26
			public string UserName = string.Empty;

			// Token: 0x0400001B RID: 27
			public string UserId = string.Empty;

			// Token: 0x0400001C RID: 28
			public string DeptId = string.Empty;

			// Token: 0x0400001D RID: 29
			public string ColumnId = string.Empty;

			// Token: 0x0400001E RID: 30
			public string ColumnPath = string.Empty;
		}
	}
}
