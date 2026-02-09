using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x02000089 RID: 137
	public class payment_show : Page
	{
		// Token: 0x06000342 RID: 834 RVA: 0x0003A4B8 File Offset: 0x000386B8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (base.User.Identity.IsAuthenticated)
				{
					this.rptGroupModule.DataSource = new Payment_GroupModule().GetList(0, string.Format("IsEnable=1 and StartTime<='{0}' and EndTime>='{0}'", DateTime.Now), "Sortid");
					this.rptGroupModule.DataBind();
					return;
				}
				FormsAuthentication.SignOut();
				HttpContext.Current.Session["AuthorityStr"] = null;
				base.Response.Redirect("/login.aspx?ReturnUrl=" + base.Request.Url.PathAndQuery);
			}
		}

		// Token: 0x040006A5 RID: 1701
		private AdminCommonJC _adminCommonJC = new AdminCommonJC();

		// Token: 0x040006A6 RID: 1702
		protected HtmlForm form1;

		// Token: 0x040006A7 RID: 1703
		protected Repeater rptGroupModule;
	}
}
