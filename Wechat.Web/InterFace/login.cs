using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using Newtonsoft.Json;
using WeiXin.BLL;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace Wechat.Web.InterFace
{
	// Token: 0x02000037 RID: 55
	public class login : IHttpHandler, IRequiresSessionState
	{
		// Token: 0x06000147 RID: 327 RVA: 0x0001BE10 File Offset: 0x0001A010
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.Form["type"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "login"))
				{
					if (!(text2 == "validateLogin"))
					{
						if (!(text2 == "vildatePwd"))
						{
							if (text2 == "updatePwd")
							{
								context.Response.Write(this.UpdatePwd(context));
							}
						}
						else
						{
							context.Response.Write(this.VildatePwd(context));
						}
					}
					else
					{
						this.ValidateLogin(context);
					}
				}
				else
				{
					this.Login(context);
				}
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0001BEC8 File Offset: 0x0001A0C8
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
						WeiXin.BLL.aspnet_RolesAuthority_m aspnet_RolesAuthority_m = new WeiXin.BLL.aspnet_RolesAuthority_m();
						string value2 = DESEncrypt.Encrypt(aspnet_RolesAuthority_m.GetRoleAuthorityByUser(guid, model.ColumnPath));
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
						string value3 = string.Empty;
						if (text8.Split(new char[]
						{
							','
						}).Contains(8.ToString()))
						{
							YunEdu.BLL.JC_StudentFamily jc_StudentFamily = new YunEdu.BLL.JC_StudentFamily();
							DataSet childs = jc_StudentFamily.GetChilds(guid);
							if (childs != null && childs.Tables.Count > 0 && childs.Tables[0].Rows.Count > 0)
							{
								value3 = JsonConvert.SerializeObject(childs.Tables[0]);
							}
						}
						s = JsonConvert.SerializeObject(new Dictionary<string, string>
						{
							{
								"code",
								"ok"
							},
							{
								"msg",
								"登录成功！"
							},
							{
								"Wx_yun_AuthorityStr",
								value2
							},
							{
								"wx_yun_childs",
								value3
							}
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
				HttpCookie httpCookie2 = context.Request.Cookies["UserId"];
				if (httpCookie2 != null)
				{
					httpCookie2.Expires = DateTime.Now.AddDays(-20.0);
					context.Response.SetCookie(httpCookie2);
				}
				if (context.Request.Cookies["UserName"] != null)
				{
					HttpCookie httpCookie3 = context.Request.Cookies["UserName"];
					if (httpCookie3 != null)
					{
						httpCookie3.Expires = DateTime.Now.AddDays(-20.0);
						context.Response.SetCookie(httpCookie3);
					}
				}
				context.Session.Clear();
				context.Session.Abandon();
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0001C7FC File Offset: 0x0001A9FC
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

		// Token: 0x0600014A RID: 330 RVA: 0x0001C890 File Offset: 0x0001AA90
		private bool VildatePwd(HttpContext context)
		{
			YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(new AdminCommonJC().UserId));
			return context.Request["password"].Equals(DESEncrypt.Decrypt(model.DPassword, "t@oZh1#888~"));
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0001C8E4 File Offset: 0x0001AAE4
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

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600014C RID: 332 RVA: 0x0001C9D8 File Offset: 0x0001ABD8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
