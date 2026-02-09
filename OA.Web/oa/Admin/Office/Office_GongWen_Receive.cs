using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x0200008B RID: 139
	public class Office_GongWen_Receive : AdminCommonJC
	{
		// Token: 0x06000307 RID: 775 RVA: 0x0003D4AC File Offset: 0x0003B6AC
		protected void Page_Load(object sender, EventArgs e)
		{
			this._MenuId = base.Request.QueryString["MenuId"];
		}

		// Token: 0x040006EA RID: 1770
		public string _MenuId = string.Empty;

		// Token: 0x040006EB RID: 1771
		protected HtmlForm form1;

		// Token: 0x040006EC RID: 1772
		protected Literal Literal1;

		// Token: 0x040006ED RID: 1773
		protected Panel Panel1;

		// Token: 0x040006EE RID: 1774
		protected HtmlSelect dropType;

		// Token: 0x040006EF RID: 1775
		protected HtmlInputText inputName;
	}
}
