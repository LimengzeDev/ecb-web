using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x02000082 RID: 130
	public class Office_GongWen_Check : AdminCommonJC
	{
		// Token: 0x060002E8 RID: 744 RVA: 0x0003A5EC File Offset: 0x000387EC
		protected void Page_Load(object sender, EventArgs e)
		{
			bool isPostBack = base.IsPostBack;
		}

		// Token: 0x04000667 RID: 1639
		protected HtmlForm form1;

		// Token: 0x04000668 RID: 1640
		protected Panel Panel1;

		// Token: 0x04000669 RID: 1641
		protected HtmlSelect dropState;

		// Token: 0x0400066A RID: 1642
		protected HtmlSelect dropType;

		// Token: 0x0400066B RID: 1643
		protected HtmlInputText inputName;
	}
}
