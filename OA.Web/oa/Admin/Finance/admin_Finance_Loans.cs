using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Finance
{
	// Token: 0x02000021 RID: 33
	public class admin_Finance_Loans : AdminCommonJC
	{
		// Token: 0x060000DE RID: 222 RVA: 0x000182CF File Offset: 0x000164CF
		protected void Page_Load(object sender, EventArgs e)
		{
			bool isPostBack = base.IsPostBack;
		}

		// Token: 0x040000D8 RID: 216
		protected HtmlForm form1;

		// Token: 0x040000D9 RID: 217
		protected Literal Literal1;

		// Token: 0x040000DA RID: 218
		protected Panel Panel1;

		// Token: 0x040000DB RID: 219
		protected HtmlSelect dropState;

		// Token: 0x040000DC RID: 220
		protected HtmlSelect dropType;

		// Token: 0x040000DD RID: 221
		protected HtmlInputText inputName;

		// Token: 0x040000DE RID: 222
		protected Literal ltOnline;
	}
}
