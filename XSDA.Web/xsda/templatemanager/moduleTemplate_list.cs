using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;

namespace XSDA.Web.xsda.templatemanager
{
	// Token: 0x02000034 RID: 52
	public class moduleTemplate_list : Page
	{
		// Token: 0x06000152 RID: 338 RVA: 0x00014FB0 File Offset: 0x000131B0
		protected void Page_Load(object sender, EventArgs e)
		{
			base.Response.Redirect("/xsda/todo.aspx");
		}

		// Token: 0x040002B3 RID: 691
		protected HtmlForm form1;
	}
}
