using System;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.ThirdParty
{
	// Token: 0x0200022C RID: 556
	public class jcjs : Page
	{
		// Token: 0x0600105D RID: 4189 RVA: 0x0014FDB8 File Offset: 0x0014DFB8
		protected void Page_Load(object sender, EventArgs e)
		{
			DataTable dataTable = this.bllWebSites.GetList("SiteName='jcjs'").Tables[0];
			if (dataTable.Rows.Count == 0)
			{
				MessageBox.ResponseScript(this, "alert('无站点配置,请检查后重试');window.opener=null;window.open('','_self');window.close();");
				return;
			}
			HttpCookie httpCookie = base.Request.Cookies["tokenCookie"];
			string text = dataTable.Rows[0]["SiteDomain"].ToString();
			dataTable.Rows[0]["AppKey"].ToString();
			dataTable.Rows[0]["AppSecret"].ToString();
			if (base.User.Identity.IsAuthenticated && httpCookie != null && !string.IsNullOrEmpty(httpCookie.Value))
			{
				MembershipUser user = Membership.GetUser();
				if (user != null)
				{
					YunEdu.Model.UserMapping modelByUserId = this.bllUserMapping.GetModelByUserId(new Guid(user.ProviderUserKey.ToString()), int.Parse(dataTable.Rows[0]["WebSiteID"].ToString()));
					if (modelByUserId != null)
					{
						text = string.Concat(new string[]
						{
							text,
							"/sso_login.aspx?userid=",
							modelByUserId.MapUserId,
							"&token=",
							httpCookie.Value,
							"&sso=http://",
							base.Request.Url.Authority
						});
					}
					else
					{
						text = string.Concat(new string[]
						{
							text,
							"/login.aspx?token=",
							httpCookie.Value,
							"&sso=http://",
							base.Request.Url.Authority
						});
					}
				}
				else
				{
					text = "/login.aspx";
				}
			}
			else
			{
				text = "/login.aspx";
			}
			base.Response.Redirect(text);
		}

		// Token: 0x04002002 RID: 8194
		private YunEdu.BLL.UserMapping bllUserMapping = new YunEdu.BLL.UserMapping();

		// Token: 0x04002003 RID: 8195
		private YunEdu.BLL.OAuth_WebSites bllWebSites = new YunEdu.BLL.OAuth_WebSites();

		// Token: 0x04002004 RID: 8196
		protected HtmlForm form1;
	}
}
