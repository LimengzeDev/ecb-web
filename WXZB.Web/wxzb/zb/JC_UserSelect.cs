using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x0200005E RID: 94
	public class JC_UserSelect : Page
	{
		// Token: 0x0600022F RID: 559 RVA: 0x0002B0DC File Offset: 0x000292DC
		protected void Page_Load(object sender, EventArgs e)
		{
			this._columnId = this.ac.modelAreaUser.ColumnID.ToString();
		}

		// Token: 0x040004E7 RID: 1255
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x040004E8 RID: 1256
		public string _columnId = string.Empty;

		// Token: 0x040004E9 RID: 1257
		protected HtmlForm form1;

		// Token: 0x040004EA RID: 1258
		protected HtmlGenericControl container;

		// Token: 0x040004EB RID: 1259
		protected Panel pnlErrorInfos;

		// Token: 0x040004EC RID: 1260
		protected Label lblInfos;
	}
}
