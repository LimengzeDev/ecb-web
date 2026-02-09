using System;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x020001C3 RID: 451
	public class login : Page
	{
		// Token: 0x06000D22 RID: 3362 RVA: 0x0011D69C File Offset: 0x0011B89C
		protected void Page_Load(object sender, EventArgs e)
		{
			base.Response.Redirect("/login.aspx");
			if (base.User.Identity.IsAuthenticated && base.Request.Cookies["UserName"] != null)
			{
				base.Response.Redirect("/Admin/home.aspx");
			}
			else
			{
				FormsAuthentication.SignOut();
			}
			if (base.Request.QueryString["t"] != null)
			{
				this._t = base.Request.QueryString["t"].ToString();
			}
			if (this._t.Equals("1"))
			{
				this.ltlTitle.Text = "江西省中小学教师继续教育电子证书系统登录";
				this.Page.Title = "江西省中小学教师继续教育电子证书系统登录";
				return;
			}
			if (this._t.Equals("2"))
			{
				this.ltlTitle.Text = "江西省中小学(幼儿园）教师信息管理系统(公办)";
				this.Page.Title = "江西省中小学(幼儿园）教师信息管理系统(公办)";
				return;
			}
			if (this._t.Equals("3"))
			{
				this.ltlTitle.Text = "江西省中小学(幼儿园）教师信息管理系统(民办)";
				this.Page.Title = "江西省中小学(幼儿园）教师信息管理系统(民办)";
			}
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x0011D7C8 File Offset: 0x0011B9C8
		protected void btnLogin_Click(object sender, EventArgs e)
		{
			try
			{
				string text = this.txtUserName.Text.Trim();
				string text2 = this.txtPwd.Text.Trim();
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
				if (num == 0)
				{
					this.lblMsg.Text = text3;
				}
				else if (text == "" || text2 == "")
				{
					this.lblMsg.Text = "消息：用户名和密码不能为空！";
				}
				else if (!base.User.Identity.IsAuthenticated)
				{
					MembershipUser user = Membership.GetUser(text);
					if (user == null)
					{
						this.lblMsg.Text = "消息：无效的用户名！";
					}
					else if (user.IsLockedOut)
					{
						this.lblMsg.Text = "消息：此用户因为错误登录次数过多已被系统锁定！请联系学校管理员解锁！";
					}
					else if (Membership.ValidateUser(text, text2))
					{
						if (this.bllArea.GetListCount("UserName='" + text + "'") == 0)
						{
							if (!text.ToLower().Substring(0, 1).Equals("t") && !text.ToLower().Substring(0, 2).Equals("jg") && !text.ToLower().Substring(0, 2).Equals("zj"))
							{
								YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(user.ProviderUserKey.ToString()));
								if (modelByUserId == null)
								{
									this.lblMsg.Text = "消息：无效的用户名！";
									return;
								}
								if (modelByUserId.IsDelete)
								{
									this.lblMsg.Text = "消息：该用户已被删除,请与校级管理员联系，进入“教师信息查询”后台解除教师删除状态！";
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
								this.lblMsg.Text = "消息：该用户已被删除,可能是因为访单位名称与民办学校名称重名，在公办系统自动标记为删除。若要还原，请与所在县区管理员联系，进入后台》地区和学校》学校信息恢复》把标记为删除的学校恢复！";
								return;
							}
							if (this.bllArea.GetModelByUserName(text) == null)
							{
								this.lblMsg.Text = "消息：该用户不存在！";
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
						HttpCookie httpCookie = new HttpCookie(FormsAuthentication.FormsCookieName, value);
						httpCookie.HttpOnly = true;
						httpCookie.Path = FormsAuthentication.FormsCookiePath;
						httpCookie.Expires = expires;
						base.Response.Cookies.Add(httpCookie);
						HttpCookie httpCookie2 = new HttpCookie("UserId");
						httpCookie2.Value = DESEncrypt.Encrypt(text6);
						httpCookie2.Expires = expires;
						base.Response.Cookies.Add(httpCookie2);
						HttpCookie httpCookie3 = new HttpCookie("UserName");
						httpCookie3.Value = DESEncrypt.Encrypt(text);
						httpCookie3.Expires = expires;
						base.Response.Cookies.Add(httpCookie3);
						HttpCookie httpCookie4 = new HttpCookie("RolesName");
						string[] rolesForUser = Roles.GetRolesForUser(text);
						string text7 = "";
						foreach (string str in rolesForUser)
						{
							text7 = text7 + str + ",";
						}
						httpCookie4.Value = DESEncrypt.Encrypt(text7);
						httpCookie4.Expires = expires;
						base.Response.Cookies.Add(httpCookie4);
						if (text.Length < 18)
						{
							if (text.ToLower().Substring(0, 1).Equals("t"))
							{
								YunEdu.BLL.Other_Users other_Users = new YunEdu.BLL.Other_Users();
								YunEdu.Model.Other_Users other_Users2 = other_Users.GetModelList("UserNo='" + text + "'")[0];
								HttpCookie httpCookie5 = new HttpCookie("ColumnPath");
								httpCookie5.Value = DESEncrypt.Encrypt(other_Users2.ColumnParh);
								httpCookie5.Expires = expires;
								base.Response.Cookies.Add(httpCookie5);
							}
							else if (text.ToLower().Substring(0, 2).Equals("jg"))
							{
								YunEdu.BLL.Train_Organizations train_Organizations = new YunEdu.BLL.Train_Organizations();
								YunEdu.Model.Train_Organizations train_Organizations2 = train_Organizations.GetModelList("OrgNo='" + text + "'")[0];
								HttpCookie httpCookie6 = new HttpCookie("OrgNo");
								httpCookie6.Value = DESEncrypt.Encrypt(train_Organizations2.OrgNo);
								httpCookie6.Expires = expires;
								base.Response.Cookies.Add(httpCookie6);
							}
							else if (text.ToLower().Substring(0, 2).Equals("zj"))
							{
								HttpCookie httpCookie7 = new HttpCookie("ExpertNo");
								httpCookie7.Value = DESEncrypt.Encrypt(text);
								httpCookie7.Expires = expires;
								base.Response.Cookies.Add(httpCookie7);
							}
							else
							{
								string strWhere = " UserName='" + text + "' ";
								YunEdu.Model.BM_Areas bm_Areas2 = this.bllArea.GetModelList(strWhere)[0];
								string text8 = bm_Areas2.ColumnID.ToString();
								string columnPath = bm_Areas2.ColumnPath;
								string areaName = bm_Areas2.AreaName;
								HttpCookie httpCookie8 = new HttpCookie("ColumnId");
								httpCookie8.Value = DESEncrypt.Encrypt(text8);
								httpCookie8.Expires = expires;
								base.Response.Cookies.Add(httpCookie8);
								HttpCookie httpCookie9 = new HttpCookie("ColumnPath");
								httpCookie9.Value = DESEncrypt.Encrypt(columnPath);
								httpCookie9.Expires = expires;
								base.Response.Cookies.Add(httpCookie9);
								HttpCookie httpCookie10 = new HttpCookie("AreaName");
								httpCookie10.Value = DESEncrypt.Encrypt(areaName);
								httpCookie10.Expires = expires;
								base.Response.Cookies.Add(httpCookie10);
							}
						}
						MessageBox.ShowAndRedirect(this.Page, "登录成功!", "/Admin/index.aspx", true);
					}
					else
					{
						this.lblMsg.Text = "消息：登录验证失败，请确定用户名和密码是否正确！";
					}
				}
				else
				{
					base.Response.Redirect("/Admin/index.aspx");
				}
			}
			catch (Exception ex)
			{
				this.lblMsg.Text = "消息：登录验证失败，原因：" + ex.Message;
			}
		}

		// Token: 0x04001C48 RID: 7240
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001C49 RID: 7241
		private string _t = "";

		// Token: 0x04001C4A RID: 7242
		protected HtmlHead Head1;

		// Token: 0x04001C4B RID: 7243
		protected HtmlForm form1;

		// Token: 0x04001C4C RID: 7244
		protected Literal ltlTitle;

		// Token: 0x04001C4D RID: 7245
		protected TextBox txtUserName;

		// Token: 0x04001C4E RID: 7246
		protected TextBox txtPwd;

		// Token: 0x04001C4F RID: 7247
		protected CheckBox chkRemeber;

		// Token: 0x04001C50 RID: 7248
		protected Button btnLogin;

		// Token: 0x04001C51 RID: 7249
		protected Label lblMsg;
	}
}
