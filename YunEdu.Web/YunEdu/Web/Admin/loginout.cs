using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.SSO;

namespace YunEdu.Web.Admin
{
	// Token: 0x020001C4 RID: 452
	public class loginout : Page
	{
		// Token: 0x06000D25 RID: 3365 RVA: 0x0011DFD0 File Offset: 0x0011C1D0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (ConfigHelper.GetConfigBool("IsUseSSOLogin"))
			{
				new OtherLoginUtil(this).Loginout();
			}
			try
			{
				if (base.User.Identity.IsAuthenticated)
				{
					string g = Membership.GetUser(base.User.Identity.Name).ProviderUserKey.ToString();
					YunEdu.BLL.Site_Logs site_Logs = new YunEdu.BLL.Site_Logs();
					site_Logs.Add(new YunEdu.Model.Site_Logs
					{
						TbName = "无",
						PrimaryKeyValue = "无",
						OtherKeyValue = "无",
						ModifyFields = "无",
						BeforeValue = "无",
						ModifiedValue = "无",
						UserID = new Guid(g),
						Module = "退出登录",
						UserIP = base.Request.UserHostAddress
					});
				}
				HttpCookie httpCookie = base.Request.Cookies["tokenCookie"];
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				if (httpCookie != null && !string.IsNullOrEmpty(httpCookie.Value))
				{
					stringBuilder.Append("$(function(){");
					YunEdu.BLL.OAuth_UserLogon oauth_UserLogon = new YunEdu.BLL.OAuth_UserLogon();
					YunEdu.BLL.OAuth_WebSites oauth_WebSites = new YunEdu.BLL.OAuth_WebSites();
					foreach (object obj in oauth_UserLogon.GetList("Ticket='" + httpCookie.Value + "'").Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						YunEdu.Model.OAuth_WebSites oauth_WebSites2 = oauth_WebSites.GetModelList("AppKey='" + dataRow["AppKey"].ToString() + "'")[0];
						if (!string.IsNullOrEmpty(oauth_WebSites2.LogOutUrl))
						{
							if (stringBuilder2.Length > 0)
							{
								stringBuilder2.Append("," + oauth_WebSites2.SiteDomain + oauth_WebSites2.LogOutUrl);
							}
							else
							{
								stringBuilder2.Append(oauth_WebSites2.SiteDomain + oauth_WebSites2.LogOutUrl);
							}
						}
					}
					string arg = "/login.aspx";
					if (!string.IsNullOrEmpty(base.Request.QueryString["ReturnUrl"]))
					{
						arg = "/login.aspx?ReturnUrl=" + base.Request.QueryString["ReturnUrl"];
					}
					stringBuilder.AppendFormat("DoLogOut('{0}','{1}');", stringBuilder2.ToString(), arg);
					stringBuilder.Append("});");
					LoginApp.SignOut(httpCookie.Value);
				}
				FormsAuthentication.SignOut();
				this.Session["AuthorityStr"] = null;
				this.Session.Clear();
				this.Session.Abandon();
				int count = base.Request.Cookies.Count;
				for (int i = 0; i < count; i++)
				{
					string name = base.Request.Cookies[i].Name;
					HttpCookie httpCookie2 = new HttpCookie(name);
					httpCookie2.Value = "";
					httpCookie2.Expires = DateTime.Now.AddDays(-1.0);
					base.Response.Cookies.Add(httpCookie2);
				}
				MessageBox.ResponseScript(this, stringBuilder.ToString());
			}
			catch (Exception ex)
			{
				MessageBox.ShowAndRedirect(this, "非法的退出请求：" + ex.Message, "/login.aspx");
			}
			finally
			{
				FormsAuthentication.SignOut();
				this.Session["AuthorityStr"] = null;
				this.Session.Clear();
				this.Session.Abandon();
				int count2 = base.Request.Cookies.Count;
				for (int j = 0; j < count2; j++)
				{
					string name2 = base.Request.Cookies[j].Name;
					HttpCookie httpCookie3 = new HttpCookie(name2);
					httpCookie3.Value = "";
					httpCookie3.Expires = DateTime.Now.AddDays(-1.0);
					base.Response.Cookies.Add(httpCookie3);
				}
			}
		}

		// Token: 0x04001C52 RID: 7250
		protected HtmlForm form1;
	}
}
