using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace KCAP.Web.kcap
{
	// Token: 0x0200000C RID: 12
	public class kcap_invigilate_statistics : AdminCommonJC
	{
		// Token: 0x06000033 RID: 51 RVA: 0x00006D44 File Offset: 0x00004F44
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
			}
		}

		// Token: 0x0400006B RID: 107
		protected HtmlForm form1;

		// Token: 0x0400006C RID: 108
		protected Panel pnlSearch;

		// Token: 0x0400006D RID: 109
		protected TextBox txtteacher;

		// Token: 0x0400006E RID: 110
		protected Label lblmsg;

		// Token: 0x0400006F RID: 111
		protected Panel pnlTab;
	}
}
