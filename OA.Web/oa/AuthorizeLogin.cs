using System;
using System.Web.UI.HtmlControls;
using OA.SSO;

namespace OA.Web.oa
{
	// Token: 0x020000E7 RID: 231
	public class AuthorizeLogin : Auth2Base
	{
		// Token: 0x0600055D RID: 1373 RVA: 0x0006A640 File Offset: 0x00068840
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack && base.User.Identity.IsAuthenticated)
			{
				if (base.Request.Cookies["backUrl"] != null)
				{
					string value = base.Request.Cookies["backUrl"].Value;
					base.Response.Redirect(value);
					return;
				}
				base.Response.Redirect("/oa/Admin/index.aspx");
			}
		}

		// Token: 0x04000A79 RID: 2681
		protected HtmlForm form1;
	}
}
