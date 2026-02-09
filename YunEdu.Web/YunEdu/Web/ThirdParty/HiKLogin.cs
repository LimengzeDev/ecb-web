using System;
using System.Net.NetworkInformation;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;

namespace YunEdu.Web.ThirdParty
{
	// Token: 0x0200022A RID: 554
	public class HiKLogin : Page
	{
		// Token: 0x06001059 RID: 4185 RVA: 0x0014FAE8 File Offset: 0x0014DCE8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.User.Identity.IsAuthenticated)
			{
				Ping ping = new Ping();
				try
				{
					PingReply pingReply = ping.Send("www.baidu.com", 3000);
					if (pingReply.Status == IPStatus.Success)
					{
						base.Response.Redirect("http://59.55.140.146/cms/loginCas?userName=" + Membership.GetUser().UserName);
					}
					else
					{
						base.Response.Redirect("http://172.16.6.90/cms/loginCas?userName=" + Membership.GetUser().UserName);
					}
					return;
				}
				catch (Exception)
				{
					base.Response.Redirect("http://172.16.6.90/cms/loginCas?userName=" + Membership.GetUser().UserName);
					return;
				}
			}
			base.Response.Redirect("/login.aspx?ReturnUrl=http://ncjk.know.edu.cn");
		}

		// Token: 0x04001FFE RID: 8190
		protected HtmlForm form1;
	}
}
