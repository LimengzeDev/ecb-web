using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.SSO;

namespace YunEdu.Authority
{
	// Token: 0x02000002 RID: 2
	public class AdminCommonJC : Page
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public AdminCommonJC()
		{
			base.PreInit += this.AdminCommonJC_PreInit;
			base.Error += this.AdminCommonJC_Error;
			base.PreRender += this.AdminCommonJC_PreRender;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020BC File Offset: 0x000002BC
		private void AdminCommonJC_Error(object sender, EventArgs e)
		{
			string message = HttpContext.Current.Server.GetLastError().Message;
			HttpContext.Current.Session["SiteError"] = message;
			HttpContext.Current.Server.ClearError();
			if (message.Contains("登录超时") || message.Contains("重新登录"))
			{
				FormsAuthentication.SignOut();
				HttpContext.Current.Session["AuthorityStr"] = null;
				HttpContext.Current.Server.Transfer("/error.aspx?id=-1");
			}
			else if (message.Contains("不存在") || message.Contains("为空"))
			{
				HttpContext.Current.Server.Transfer("/error.aspx?id=-2");
			}
			else
			{
				HttpContext.Current.Server.Transfer("/error.aspx");
			}
			base.OnError(e);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002198 File Offset: 0x00000398
		private void AdminCommonJC_PreRender(object sender, EventArgs e)
		{
			if (this._AppId != Guid.Empty && HttpContext.Current.Request.QueryString["purl"] == null && HttpContext.Current.Request.QueryString["MenuId"] != null && !string.IsNullOrWhiteSpace(HttpContext.Current.Request.QueryString["MenuId"]))
			{
				string text = HttpContext.Current.Request.QueryString["MenuId"];
				string text2 = DESEncrypt.Decrypt(text);
				if (text2.Length <= 6 && text2.Length > 2)
				{
					YunEdu.BLL.aspnet_AccessRecords aspnet_AccessRecords = new YunEdu.BLL.aspnet_AccessRecords();
					YunEdu.Model.aspnet_AccessRecords aspnet_AccessRecords2 = new YunEdu.Model.aspnet_AccessRecords();
					string roleLevel = "";
					if (HttpContext.Current.Request.Cookies["RoleLevel"] != null)
					{
						roleLevel = DESEncrypt.Decrypt(HttpContext.Current.Request.Cookies["RoleLevel"].Value);
					}
					aspnet_AccessRecords2.id = Guid.NewGuid();
					aspnet_AccessRecords2.ModuleId = text2;
					aspnet_AccessRecords2.AppId = this._AppId;
					aspnet_AccessRecords2.UserId = new Guid(this.UserId);
					aspnet_AccessRecords2.AccessTime = new DateTime?(DateTime.Now);
					aspnet_AccessRecords2.AccessType = new int?(1);
					aspnet_AccessRecords2.ColumnId = new int?(this.modelAreaUser.ColumnID);
					aspnet_AccessRecords2.ColumnPath = this.modelAreaUser.ColumnPath;
					aspnet_AccessRecords2.RoleLevel = roleLevel;
					aspnet_AccessRecords2.FromIP = base.Request.UserHostAddress;
					aspnet_AccessRecords.Add(aspnet_AccessRecords2);
				}
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002338 File Offset: 0x00000538
		private void AdminCommonJC_PreInit(object sender, EventArgs e)
		{
			HttpCookie httpCookie = base.Request.Cookies["69FE6FED7CB5B1C3D69EE7A725EB43EF"];
			if (httpCookie == null)
			{
				httpCookie = new HttpCookie("69FE6FED7CB5B1C3D69EE7A725EB43EF");
			}
			httpCookie.Value = DESEncrypt.Encrypt("false", "Xue@Yun%66");
			this.Session["path"] = "";
			if (!base.User.Identity.IsAuthenticated)
			{
				FormsAuthentication.SignOut();
				HttpContext.Current.Session["AuthorityStr"] = null;
				throw new Exception("登录超时，请重新登录！");
			}
			if (HttpContext.Current.Request.Cookies["RolesName"] == null)
			{
				FormsAuthentication.SignOut();
				HttpContext.Current.Session["AuthorityStr"] = null;
				throw new Exception("登录超时，请重新登录！");
			}
			this.RoleList = DESEncrypt.Decrypt(HttpContext.Current.Request.Cookies["RolesName"].Value).Split(new char[]
			{
				','
			});
			if (this.Session["AuthorityStr"] != null)
			{
				this.CheckIsHistory(false);
				this.AuthorityStr = DESEncrypt.Decrypt(HttpContext.Current.Session["AuthorityStr"].ToString());
				YunEdu.BLL.aspnet_Modules aspnet_Modules = new YunEdu.BLL.aspnet_Modules();
				string text = base.Request.Url.AbsolutePath.ToLower();
				string text2 = base.Request.Url.PathAndQuery.ToLower();
				string text3 = HttpContext.Current.Request.QueryString["MenuId"];
				string text4 = HttpContext.Current.Request.QueryString["CtlId"];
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
				list.Add("/thirdparty/");
				bool flag = false;
				string str = new FileInfo(base.Server.MapPath(text.Split(new char[]
				{
					'?'
				})[0])).Name + base.Request.Url.Query;
				for (int i = 0; i < list.Count; i++)
				{
					string text7 = list[i] + str;
					if (text7.ToLower().Equals(text2.ToLower()))
					{
						flag = true;
						break;
					}
				}
				List<string> list2 = new List<string>();
				list2.Add("/admin/admin_bind_mobilephone.aspx");
				list2.Add("/admin/jc_infos/jc_notepop.aspx");
				list2.Add("/admin/help/help.aspx");
				list2.Add("/admin/help/helpindex.aspx");
				list2.Add("/admin/help/help_show_manage.aspx");
				list2.Add("/admin/help/help_show_left.aspx");
				list2.Add("/admin/sysadmin/feedback.aspx");
				list2.Add("/admin/sysadmin/feedback_show.aspx");
				list2.Add("/admin/todo.aspx");
				list2.Add("/admin/manage.aspx");
				list2.Add("/admin/main.aspx");
				list2.Add("/admin/jc_infos/jc_schoolnotes.aspx");
				list2.Add("/admin/index.aspx");
				list2.Add("/admin/home.aspx");
				list2.Add("/admin/v2/home.aspx");
				list2.Add("/admin/home_school.aspx");
				list2.Add("/login.aspx");
				list2.Add("/admin/loginout.aspx");
				list2.Add("/admin/account/user_email_phone_bind.aspx");
				list2.Add("/admin/account/user_phone_bind.aspx");
				list2.Add("/admin/account/user_email_bind.aspx");
				list2.Add("/admin/account/user_upd_password.aspx");
				list2.Add("/admin/account/user_setusername.aspx");
				list2.Add("/admin/account/user_avatar.aspx");
				list2.Add("/admin/account/user_info.aspx");
				list2.Add("/jump.aspx");
				list2.Add("/admin/jc_infos/jc_orginfo_edit.aspx");
				list2.Add("/oa/admin/index.aspx");
				list2.Add("/oa/admin/home.aspx");
				list2.Add("/oa/admin/messages.aspx");
				list2.Add("/admin/analysis/a_students_numbers.aspx");
				list2.Add("/admin/analysis/a_students_sex.aspx");
				list2.Add("/admin/analysis/a_teacher_honor_level.aspx");
				list2.Add("/admin/analysis/a_teacher_honor_rank.aspx");
				list2.Add("/admin/analysis/a_teacher_honor_yearlevel.aspx");
				list2.Add("/admin/analysis/a_teacher_research_level.aspx");
				list2.Add("/admin/analysis/a_teacher_research_levelyear.aspx");
				list2.Add("/admin/analysis/a_teacher_research_rank.aspx");
				list2.Add("/admin/analysis/admin_teachers_stat_xueli.aspx");
				list2.Add("/admin/analysis/admin_teachers_stat_year.aspx");
				list2.Add("/admin/analysis/admin_teachers_stat_ytm.aspx");
				list2.Add("/admin/analysis/admin_teachers_stat_zhicheng.aspx");
				list2.Add("/admin/analysis/a_school_honor_level.aspx");
				list2.Add("/admin/analysis/a_school_honor_yearlevel.aspx");
				list2.Add("/admin/analysis/a_students_evaluate_analysis.aspx");
				list2.Add("/admin/analysis/a_system_usage.aspx");
				list2.Add("/admin/analysis/a_module_usage.aspx");
				list2.Add("/analysis/student/stu_healthycount.aspx");
				list2.Add("/analysis/student/stu_avecount.aspx");
				if (!flag && !list2.Contains(text))
				{
					bool flag2 = false;
					if (!string.IsNullOrEmpty(text3))
					{
						if (!string.IsNullOrEmpty(text6))
						{
							text2 = text;
						}
						text5 = DESEncrypt.Decrypt(text3);
						DataSet list3 = aspnet_Modules.GetList(string.Format(" charindex(lower(ltrim(rtrim(ModuleUrl))), '{0}')>0 and ModuleId='{1}' and IsButton=0 ", text2, text5));
						if (list3 != null && list3.Tables[0].Rows.Count > 0)
						{
							this._AppId = (Guid)list3.Tables[0].Rows[0]["AppId"];
							flag2 = true;
						}
						else
						{
							flag2 = false;
						}
					}
					if (!string.IsNullOrEmpty(text4))
					{
						if (!string.IsNullOrEmpty(text6))
						{
							text2 = HttpContext.Current.Request.Url.PathAndQuery.ToLower();
						}
						DataSet list4 = aspnet_Modules.GetList(string.Format("  charindex(lower(ltrim(rtrim(ModuleUrl))), '{0}')>0 and ButtonID='{1}' and IsButton=1 ", text2, text4));
						if (list4 != null && list4.Tables[0].Rows.Count > 0)
						{
							flag2 = true;
							text5 = list4.Tables[0].Rows[0]["ModuleId"].ToString();
						}
						else
						{
							flag2 = false;
						}
					}
					if (!flag2)
					{
						throw new Exception("非法的链接请求！");
					}
					if (!this.AuthorityStr.Contains(string.Format("|{0}|", text5)))
					{
						throw new Exception("您没有权限！");
					}
					DataSet list5 = aspnet_Modules.GetList(string.Format("  ModuleId like '{0}%' and IsButton=1", text5));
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
				return;
			}
			FormsAuthentication.SignOut();
			HttpContext.Current.Session["AuthorityStr"] = null;
			throw new Exception("登录超时，请重新登录！");
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002ABC File Offset: 0x00000CBC
		protected override void OnLoadComplete(EventArgs e)
		{
			if (base.User.Identity.IsAuthenticated)
			{
				HttpCookie httpCookie = base.Request.Cookies["tokenCookie"];
				HttpCookie httpCookie2 = base.Request.Cookies["refreshTime"];
				int num = 5;
				int.TryParse(ConfigurationManager.AppSettings["RefreshInterval"], out num);
				if (httpCookie != null && !string.IsNullOrWhiteSpace(httpCookie.Value) && httpCookie2 != null && !string.IsNullOrWhiteSpace(httpCookie2.Value) && DateTime.Parse(httpCookie2.Value).AddMinutes((double)num) < DateTime.Now)
				{
					WebLoginUser webLoginUser = new WebLoginUser();
					bool flag = webLoginUser.RefreshTokenTime(httpCookie.Value, "");
					if (flag)
					{
						httpCookie2.Value = DateTime.Now.ToString();
						base.Response.Cookies.Add(httpCookie2);
					}
				}
			}
			base.OnLoadComplete(e);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002BB8 File Offset: 0x00000DB8
		public void InitControlAuthority(Page _page)
		{
			if (this.AllControlList != null)
			{
				this.ControlAuthority(_page.Form.Controls);
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002BD4 File Offset: 0x00000DD4
		private void ControlAuthority(ControlCollection _controls)
		{
			foreach (object obj in _controls)
			{
				Control control = (Control)obj;
				if (control.ID != null && this.AllControlList.Contains(control.ID))
				{
					control.Visible = false;
					if (this.ControlList != null && this.ControlList.Contains(control.ID))
					{
						control.Visible = true;
					}
				}
				if (control.HasControls())
				{
					this.ControlAuthority(control.Controls);
				}
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002C7C File Offset: 0x00000E7C
		// (set) Token: 0x06000009 RID: 9 RVA: 0x00002C84 File Offset: 0x00000E84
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

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002C8D File Offset: 0x00000E8D
		// (set) Token: 0x0600000B RID: 11 RVA: 0x00002C95 File Offset: 0x00000E95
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

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002C9E File Offset: 0x00000E9E
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002CA6 File Offset: 0x00000EA6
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

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002CAF File Offset: 0x00000EAF
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002CB7 File Offset: 0x00000EB7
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

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002CC0 File Offset: 0x00000EC0
		public static string ApplicationName
		{
			get
			{
				return ConfigurationManager.AppSettings["ApplicationName"];
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002CD4 File Offset: 0x00000ED4
		public string[] RoleLevel
		{
			get
			{
				if (HttpContext.Current.Request.Cookies["RoleLevel"] != null)
				{
					return DESEncrypt.Decrypt(HttpContext.Current.Request.Cookies["RoleLevel"].Value).Split(new char[]
					{
						','
					});
				}
				throw new Exception("登录超时，请重新登录！");
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002D3C File Offset: 0x00000F3C
		public static Guid ApplicationId
		{
			get
			{
				string text = "cache_aspnet_Applications";
				YunEdu.Model.aspnet_Applications aspnet_Applications = DataCache.Get<YunEdu.Model.aspnet_Applications>(text);
				YunEdu.BLL.aspnet_Applications aspnet_Applications2 = new YunEdu.BLL.aspnet_Applications();
				if (aspnet_Applications == null)
				{
					aspnet_Applications = aspnet_Applications2.GetModel(AdminCommonJC.ApplicationName);
					DataCache.SetCache(text, aspnet_Applications);
				}
				return aspnet_Applications.ApplicationId;
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002D78 File Offset: 0x00000F78
		public YunEdu.Model.JC_TermInfos ModelTermInfos(string schoolColumnId)
		{
			YunEdu.Model.JC_TermInfos result = new YunEdu.Model.JC_TermInfos();
			YunEdu.BLL.JC_TermInfos jc_TermInfos = new YunEdu.BLL.JC_TermInfos();
			DataSet list = jc_TermInfos.GetList(1, string.Format(" SchoolColumnId={0} and IsCurrentTerm=1 ", schoolColumnId), "id");
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				result = jc_TermInfos.DataTableToList(list.Tables[0])[0];
			}
			return result;
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002DF0 File Offset: 0x00000FF0
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002EB3 File Offset: 0x000010B3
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
					throw new Exception("登录超时，请重新登录！");
				}
				DataSet areaInfo = this.bllArea.GetAreaInfo(new Guid(this.MyUser.ProviderUserKey.ToString()));
				if (areaInfo != null && areaInfo.Tables.Count > 0 && areaInfo.Tables[0].Rows.Count > 0)
				{
					this._modelAreaUser = this.bllArea.DataTableToList(areaInfo.Tables[0])[0];
				}
				if (this._modelAreaUser != null)
				{
					return this._modelAreaUser;
				}
				throw new Exception("信息不存在！");
			}
			set
			{
				this._modelAreaUser = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002EBC File Offset: 0x000010BC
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
				if (HttpContext.Current.Session["UserId"] != null)
				{
					if (HttpContext.Current.Session["UserId"].ToString().Equals(""))
					{
						return null;
					}
					this._users = Membership.GetUser(new Guid(HttpContext.Current.Session["UserId"].ToString()));
					return this._users;
				}
				else
				{
					if (HttpContext.Current.Request.Cookies["UserId"] == null)
					{
						return null;
					}
					if (HttpContext.Current.Request.Cookies["UserId"].Value.ToString().Equals(""))
					{
						return null;
					}
					this._users = Membership.GetUser(DESEncrypt.Decrypt(HttpContext.Current.Request.Cookies["UserId"].Value));
					return this._users;
				}
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002FF0 File Offset: 0x000011F0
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

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00003029 File Offset: 0x00001229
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

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00003044 File Offset: 0x00001244
		public Guid StudentId
		{
			get
			{
				Guid empty = Guid.Empty;
				if (HttpContext.Current.Request.Cookies["StudentId"] != null && !string.IsNullOrWhiteSpace(HttpContext.Current.Request.Cookies["StudentId"].Value))
				{
					empty = new Guid(DESEncrypt.Decrypt(HttpContext.Current.Request.Cookies["StudentId"].Value));
				}
				return empty;
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000030C4 File Offset: 0x000012C4
		public void CheckIsHistory(bool isHistory)
		{
			HttpCookie httpCookie = HttpContext.Current.Request.Cookies["69FE6FED7CB5B1C3D69EE7A725EB43EF"];
			if (httpCookie == null)
			{
				httpCookie = new HttpCookie("69FE6FED7CB5B1C3D69EE7A725EB43EF");
			}
			httpCookie.Value = DESEncrypt.Encrypt(isHistory.ToString().ToLower(), "Xue@Yun%66");
			HttpContext.Current.Response.Cookies.Add(httpCookie);
		}

		// Token: 0x04000001 RID: 1
		public string _userNo = "";

		// Token: 0x04000002 RID: 2
		private MembershipUser _users;

		// Token: 0x04000003 RID: 3
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000004 RID: 4
		private Guid _AppId = Guid.Empty;

		// Token: 0x04000005 RID: 5
		private List<string> _controlList;

		// Token: 0x04000006 RID: 6
		private List<string> _allcontrolList;

		// Token: 0x04000007 RID: 7
		private string _AuthorityStr;

		// Token: 0x04000008 RID: 8
		private string[] _rolelist;

		// Token: 0x04000009 RID: 9
		private YunEdu.Model.BM_Areas _modelAreaUser;
	}
}
