using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Finance
{
	// Token: 0x0200001F RID: 31
	public class admin_Finance_Advances : AdminCommonJC
	{
		// Token: 0x060000D8 RID: 216 RVA: 0x00017D06 File Offset: 0x00015F06
		protected void Page_Load(object sender, EventArgs e)
		{
			bool isPostBack = base.IsPostBack;
		}

		// Token: 0x040000BF RID: 191
		protected HtmlForm form1;

		// Token: 0x040000C0 RID: 192
		protected Panel Panel1;

		// Token: 0x040000C1 RID: 193
		protected HtmlSelect dropState;

		// Token: 0x040000C2 RID: 194
		protected Literal ltOnline;
	}
}
