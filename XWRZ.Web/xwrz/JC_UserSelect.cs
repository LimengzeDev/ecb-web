using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace XWRZ.Web.xwrz
{
	// Token: 0x0200000C RID: 12
	public class JC_UserSelect : Page
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00004290 File Offset: 0x00002490
		protected void Page_Load(object sender, EventArgs e)
		{
			this._columnId = this.ac.modelAreaUser.ColumnID.ToString();
		}

		// Token: 0x0400005D RID: 93
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x0400005E RID: 94
		public string _columnId = string.Empty;

		// Token: 0x0400005F RID: 95
		protected HtmlForm form1;

		// Token: 0x04000060 RID: 96
		protected HtmlGenericControl container;

		// Token: 0x04000061 RID: 97
		protected Panel pnlErrorInfos;

		// Token: 0x04000062 RID: 98
		protected Label lblInfos;
	}
}
