using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;

namespace OA.Web.oa
{
	// Token: 0x020000FA RID: 250
	public class login : Page
	{
		// Token: 0x060005D3 RID: 1491 RVA: 0x000738B9 File Offset: 0x00071AB9
		protected void Page_Load(object sender, EventArgs e)
		{
			base.Response.Redirect("/oa/admin/index.aspx");
		}

		// Token: 0x04000B03 RID: 2819
		protected HtmlForm form1;
	}
}
