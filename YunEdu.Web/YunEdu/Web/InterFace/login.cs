using System;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.InterFace
{
	// Token: 0x02000207 RID: 519
	public class login : IHttpHandler, IRequiresSessionState
	{
		// Token: 0x06000F21 RID: 3873 RVA: 0x0013ED08 File Offset: 0x0013CF08
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.Form["type"];
			string a;
			if ((a = text) != null)
			{
				if (a == "login")
				{
					this.Login(context);
					return;
				}
				if (a == "validateLogin")
				{
					this.ValidateLogin(context);
					return;
				}
				if (a == "vildatePwd")
				{
					context.Response.Write(this.VildatePwd(context));
					return;
				}
				if (!(a == "updatePwd"))
				{
					return;
				}
				context.Response.Write(this.UpdatePwd(context));
			}
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x0013EDB0 File Offset: 0x0013CFB0
		private void Login(HttpContext context)
		{
			string arg = string.Empty;
			string s = string.Empty;
			try
			{
				string text = context.Request.Form["UserName"].Trim();
				string text2 = context.Request.Form["Pwd"].Trim();
				if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
				{
					arg = "用户名和密码不能为空！";
					s = string.Format("{\"code\":\"error\",\"msg\":\"{0}\"}", arg);
				}
				else if (!context.User.Identity.IsAuthenticated)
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
						YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
						if (!jc_StudentInfos.Exists(text))
						{
							user = Membership.GetUser(text);
						}
					}
					if (user == null)
					{
						YunEdu.BLL.UserInfos userInfos = new YunEdu.BLL.UserInfos();
						string text3 = userInfos.GetUserNameByIdCard(text);
						if (!string.IsNullOrEmpty(text3))
						{
							text = text3;
							user = Membership.GetUser(text);
						}
					}
					if (user == null)
					{
						arg = "消息：无效的用户名！";
						s = string.Format("{{\"code\":\"err\",\"msg\":\"{0}\"}}", arg);
					}
					else if (user.IsLockedOut)
					{
						arg = "消息：此用户因为错误登录次数过多已被系统锁定！请联系学校管理员解锁！";
						s = string.Format("{{\"code\":\"err\",\"msg\":\"{0}\"}}", arg);
					}
					else if (Membership.ValidateUser(text, text2))
					{
						string text4 = user.ProviderUserKey.ToString();
						Guid guid = new Guid(text4);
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
							PrimaryKeyValue = text4,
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
						httpCookie2.Value = DESEncrypt.Encrypt(text4);
						httpCookie2.Expires = expires;
						context.Response.Cookies.Add(httpCookie2);
						HttpCookie httpCookie3 = new HttpCookie("UserName");
						httpCookie3.Value = DESEncrypt.Encrypt(text);
						httpCookie3.Expires = expires;
						context.Response.Cookies.Add(httpCookie3);
						YunEdu.BLL.aspnet_Users aspnet_Users2 = new YunEdu.BLL.aspnet_Users();
						string text5 = aspnet_Users2.GetCName(guid);
						if (string.IsNullOrEmpty(text5))
						{
							text5 = text;
						}
						HttpCookie httpCookie4 = new HttpCookie("UserCName");
						httpCookie4.Value = DESEncrypt.Encrypt(text5);
						httpCookie4.Expires = expires;
						context.Response.Cookies.Add(httpCookie4);
						YunEdu.BLL.aspnet_RolesAuthority aspnet_RolesAuthority = new YunEdu.BLL.aspnet_RolesAuthority();
						YunEdu.BLL.aspnet_RolesAuthority_m aspnet_RolesAuthority_m = new YunEdu.BLL.aspnet_RolesAuthority_m();
						new YunEdu.BLL.aspnet_UsersAuthority();
						string roleAuthorityByUser = aspnet_RolesAuthority.GetRoleAuthorityByUser(applicationId, guid, model.ColumnPath);
						string text6 = aspnet_RolesAuthority_m.GetRoleAuthorityByUser(new Guid("03E4BBED-C6F0-44A4-8E39-ED055E26A85F"), guid, model.ColumnPath);
						text6 = DESEncrypt.Encrypt(text6);
						string text7 = aspnet_RolesAuthority_m.GetRoleAuthorityByUser(new Guid("A2C551EA-F770-4CDC-83FF-5B9E6D5C866D"), guid, model.ColumnPath);
						text7 = DESEncrypt.Encrypt(text7);
						context.Session["AuthorityStr"] = DESEncrypt.Encrypt(roleAuthorityByUser);
						HttpCookie httpCookie5 = new HttpCookie("RolesName");
						string[] rolesForUser = Roles.GetRolesForUser(text);
						string text8 = "";
						foreach (string str in rolesForUser)
						{
							text8 = text8 + str + ",";
						}
						httpCookie5.Value = DESEncrypt.Encrypt(text8);
						httpCookie5.Expires = expires;
						context.Response.Cookies.Add(httpCookie5);
						YunEdu.BLL.aspnet_Roles aspnet_Roles = new YunEdu.BLL.aspnet_Roles();
						string text9 = aspnet_Roles.GetRoleDesciption(applicationId, guid);
						if (text9 == null)
						{
							text9 = "";
						}
						HttpCookie httpCookie6 = new HttpCookie("RolesDescription");
						httpCookie6.Value = DESEncrypt.Encrypt(text9);
						httpCookie6.Expires = expires;
						context.Response.Cookies.Add(httpCookie6);
						string text10 = aspnet_Roles.GetRoleLevel(guid);
						if (text10 == null)
						{
							text10 = "";
						}
						HttpCookie httpCookie7 = new HttpCookie("RoleLevel");
						httpCookie7.Value = DESEncrypt.Encrypt(text10);
						httpCookie7.Expires = expires;
						context.Response.Cookies.Add(httpCookie7);
						s = string.Concat(new string[]
						{
							"{\"code\":\"ok\",\"msg\":\"登录成功！\",\"Wx_yun_AuthorityStr\":\"",
							text6,
							"\",\"Wx_oa_AuthorityStr\":\"",
							text7,
							"\"}"
						});
					}
					else
					{
						s = string.Format("{{\"code\":\"err\",\"msg\":\"{0}\"}}", "消息：登录验证失败，请确定用户名和密码是否正确！");
					}
				}
				else
				{
					s = string.Format("{{\"code\":\"ok\",\"msg\":\"{0}\"}}", "登录成功！");
				}
			}
			catch (Exception ex)
			{
				s = string.Format("{{\"code\":\"err\",\"msg\":\"{0}\"}}", "登录验证失败，原因：" + ex.Message);
				FormsAuthentication.SignOut();
				HttpCookie httpCookie8 = context.Request.Cookies["UserId"];
				if (httpCookie8 != null)
				{
					httpCookie8.Expires = DateTime.Now.AddDays(-20.0);
					context.Response.SetCookie(httpCookie8);
				}
				if (context.Request.Cookies["UserName"] != null)
				{
					HttpCookie httpCookie9 = context.Request.Cookies["UserName"];
					if (httpCookie9 != null)
					{
						httpCookie9.Expires = DateTime.Now.AddDays(-20.0);
						context.Response.SetCookie(httpCookie9);
					}
				}
				context.Session["AuthorityStr"] = null;
				context.Session.Clear();
				context.Session.Abandon();
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x0013F52C File Offset: 0x0013D72C
		private void ValidateLogin(HttpContext context)
		{
			string s = string.Empty;
			if (context.User.Identity.IsAuthenticated && context.Request.Cookies["UserName"] != null)
			{
				s = string.Format("{{\"code\":\"ok\"}}", new object[0]);
			}
			else
			{
				FormsAuthentication.SignOut();
				context.Session["AuthorityStr"] = null;
				s = string.Format("{{\"code\":\"error\"}}", new object[0]);
			}
			context.Response.Write(s);
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x0013F5B0 File Offset: 0x0013D7B0
		private bool VildatePwd(HttpContext context)
		{
			YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(new AdminCommonJC().UserId));
			return context.Request["password"].Equals(DESEncrypt.Decrypt(model.DPassword, "t@oZh1#888~"));
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x0013F5FC File Offset: 0x0013D7FC
		private string UpdatePwd(HttpContext context)
		{
			string result = string.Empty;
			try
			{
				AdminCommonJC adminCommonJC = new AdminCommonJC();
				MembershipUser user = Membership.GetUser(adminCommonJC.UserName);
				if (user.IsLockedOut)
				{
					result = "lockedout";
				}
				else if (user.ChangePassword(context.Request["OldPwd"], context.Request["NewPwd"]))
				{
					YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
					YunEdu.Model.aspnet_Membership aspnet_Membership2 = new YunEdu.Model.aspnet_Membership();
					aspnet_Membership2 = aspnet_Membership.GetModel(new Guid(adminCommonJC.UserId));
					aspnet_Membership2.DPassword = DESEncrypt.Encrypt(context.Request["NewPwd"], "t@oZh1#888~");
					aspnet_Membership.Update(aspnet_Membership2);
					result = "success";
				}
				else
				{
					result = "olderror";
				}
			}
			catch
			{
				result = "error";
			}
			return result;
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000F26 RID: 3878 RVA: 0x0013F6D0 File Offset: 0x0013D8D0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
