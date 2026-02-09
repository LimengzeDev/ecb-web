using System;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000137 RID: 311
	public class JC_AutoLogin : Page
	{
		// Token: 0x0600088A RID: 2186 RVA: 0x000BB7C8 File Offset: 0x000B99C8
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = DESEncrypt.Decrypt(base.Request.QueryString["UserName"].ToString());
			string text2 = DESEncrypt.Decrypt(base.Request.QueryString["UserPwd"].ToString());
			if (base.User.Identity.IsAuthenticated)
			{
				FormsAuthentication.SignOut();
				HttpCookie httpCookie = base.Request.Cookies["UserId"];
				if (httpCookie != null)
				{
					httpCookie.Expires = DateTime.Now.AddDays(-20.0);
					base.Response.SetCookie(httpCookie);
				}
				if (base.Request.Cookies["UserName"] != null)
				{
					HttpCookie httpCookie2 = base.Request.Cookies["UserName"];
					if (httpCookie2 != null)
					{
						httpCookie2.Expires = DateTime.Now.AddDays(-20.0);
						base.Response.SetCookie(httpCookie2);
					}
				}
				this.Session.Clear();
				this.Session.Abandon();
				base.Response.Redirect(string.Concat(new string[]
				{
					"/Admin/jc_infos/JC_AutoLogin.aspx?AreaName=",
					base.Request.QueryString["AreaName"].ToString(),
					"&UserName=",
					base.Request.QueryString["UserName"].ToString(),
					"&UserPwd=",
					base.Request.QueryString["UserPwd"].ToString()
				}));
			}
			FormsAuthentication.SignOut();
			try
			{
				string text3 = ConfigurationManager.AppSettings["AllowAreaMessage"];
				string text4 = ConfigurationManager.AppSettings["AllowAreaList"];
				int num = 0;
				foreach (string text5 in text4.Split(new char[]
				{
					','
				}))
				{
					if (text5.ToLower().Contains(text.ToLower().Substring(0, text5.Length)))
					{
						num = 1;
						break;
					}
				}
				if (num != 0)
				{
					if (!(text == "") && !(text2 == ""))
					{
						if (!base.User.Identity.IsAuthenticated)
						{
							MembershipUser user = Membership.GetUser(text);
							if (user != null && !user.IsLockedOut && Membership.ValidateUser(text, text2))
							{
								if (this.bllArea.GetListCount("UserName='" + text + "'") == 0)
								{
									if (!text.ToLower().Substring(0, 1).Equals("t") && !text.ToLower().Substring(0, 2).Equals("jg") && !text.ToLower().Substring(0, 2).Equals("zj"))
									{
										YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(user.ProviderUserKey.ToString()));
										if (modelByUserId == null)
										{
											return;
										}
										if (modelByUserId.IsDelete)
										{
											return;
										}
										if (modelByUserId.IsMinBan)
										{
										}
									}
								}
								else
								{
									int listCount = this.bllArea.GetListCount("UserName='" + text + "' and IsDelete=0");
									YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
									if (listCount == 0)
									{
										return;
									}
									if (this.bllArea.GetModelByUserName(text) == null)
									{
										return;
									}
								}
								string text6 = user.ProviderUserKey.ToString();
								YunEdu.BLL.Site_Logs site_Logs = new YunEdu.BLL.Site_Logs();
								site_Logs.Add(new YunEdu.Model.Site_Logs
								{
									TbName = "aspnet_Membership;aspnet_Users",
									PrimaryKeyValue = text6,
									OtherKeyValue = "",
									ModifyFields = "LastLoginDate;LastActivityDate",
									BeforeValue = user.LastLoginDate.ToString() + ";" + user.LastActivityDate.ToString(),
									ModifiedValue = DateTime.Now.ToString() + ";" + DateTime.Now.ToString(),
									UserID = new Guid(text6),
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
									expires = DateTime.Now.AddHours(5.0);
								}
								FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1, text, DateTime.Now, expires.AddMinutes(-10.0), true, base.Request.UserHostAddress, FormsAuthentication.FormsCookiePath);
								string value = FormsAuthentication.Encrypt(ticket);
								HttpCookie httpCookie3 = new HttpCookie(FormsAuthentication.FormsCookieName, value);
								httpCookie3.HttpOnly = true;
								httpCookie3.Path = FormsAuthentication.FormsCookiePath;
								httpCookie3.Expires = expires;
								base.Response.Cookies.Add(httpCookie3);
								HttpCookie httpCookie4 = new HttpCookie("UserId");
								httpCookie4.Value = DESEncrypt.Encrypt(text6);
								httpCookie4.Expires = expires;
								base.Response.Cookies.Add(httpCookie4);
								HttpCookie httpCookie5 = new HttpCookie("UserName");
								httpCookie5.Value = DESEncrypt.Encrypt(text);
								httpCookie5.Expires = expires;
								base.Response.Cookies.Add(httpCookie5);
								HttpCookie httpCookie6 = new HttpCookie("RolesName");
								string[] rolesForUser = Roles.GetRolesForUser(text);
								string text7 = "";
								foreach (string str in rolesForUser)
								{
									text7 = text7 + str + ",";
								}
								httpCookie6.Value = DESEncrypt.Encrypt(text7);
								httpCookie6.Expires = expires;
								base.Response.Cookies.Add(httpCookie6);
								if (text.Length < 18)
								{
									if (text.ToLower().Substring(0, 1).Equals("t"))
									{
										YunEdu.BLL.Other_Users other_Users = new YunEdu.BLL.Other_Users();
										YunEdu.Model.Other_Users other_Users2 = other_Users.GetModelList("UserNo='" + text + "'")[0];
										HttpCookie httpCookie7 = new HttpCookie("ColumnPath");
										httpCookie7.Value = DESEncrypt.Encrypt(other_Users2.ColumnParh);
										httpCookie7.Expires = expires;
										base.Response.Cookies.Add(httpCookie7);
									}
									else if (text.ToLower().Substring(0, 2).Equals("jg"))
									{
										YunEdu.BLL.Train_Organizations train_Organizations = new YunEdu.BLL.Train_Organizations();
										YunEdu.Model.Train_Organizations train_Organizations2 = train_Organizations.GetModelList("OrgNo='" + text + "'")[0];
										HttpCookie httpCookie8 = new HttpCookie("OrgNo");
										httpCookie8.Value = DESEncrypt.Encrypt(train_Organizations2.OrgNo);
										httpCookie8.Expires = expires;
										base.Response.Cookies.Add(httpCookie8);
									}
									else if (text.ToLower().Substring(0, 2).Equals("zj"))
									{
										HttpCookie httpCookie9 = new HttpCookie("ExpertNo");
										httpCookie9.Value = DESEncrypt.Encrypt(text);
										httpCookie9.Expires = expires;
										base.Response.Cookies.Add(httpCookie9);
									}
									else
									{
										string strWhere = " UserName='" + text + "' ";
										YunEdu.Model.BM_Areas bm_Areas2 = this.bllArea.GetModelList(strWhere)[0];
										string text8 = bm_Areas2.ColumnID.ToString();
										string columnPath = bm_Areas2.ColumnPath;
										string areaName = bm_Areas2.AreaName;
										HttpCookie httpCookie10 = new HttpCookie("ColumnId");
										httpCookie10.Value = DESEncrypt.Encrypt(text8);
										httpCookie10.Expires = expires;
										base.Response.Cookies.Add(httpCookie10);
										HttpCookie httpCookie11 = new HttpCookie("ColumnPath");
										httpCookie11.Value = DESEncrypt.Encrypt(columnPath);
										httpCookie11.Expires = expires;
										base.Response.Cookies.Add(httpCookie11);
										HttpCookie httpCookie12 = new HttpCookie("AreaName");
										httpCookie12.Value = DESEncrypt.Encrypt(areaName);
										httpCookie12.Expires = expires;
										base.Response.Cookies.Add(httpCookie12);
									}
								}
								base.Response.Redirect("/Admin/main.aspx?AreaName=" + base.Request.QueryString["AreaName"].ToString());
							}
						}
						else
						{
							base.Response.Redirect("/Admin/main.aspx");
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0400100E RID: 4110
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400100F RID: 4111
		protected HtmlForm form1;
	}
}
