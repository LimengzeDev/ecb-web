using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x0200006B RID: 107
	public class ZB_Insurance_list : AdminCommonJC
	{
		// Token: 0x06000279 RID: 633 RVA: 0x0002F631 File Offset: 0x0002D831
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
		}

		// Token: 0x040005B1 RID: 1457
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040005B2 RID: 1458
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040005B3 RID: 1459
		private YunEdu.Model.BM_Areas modelBM = new YunEdu.Model.BM_Areas();

		// Token: 0x040005B4 RID: 1460
		private YunEdu.BLL.BM_Areas bllBM = new YunEdu.BLL.BM_Areas();

		// Token: 0x040005B5 RID: 1461
		protected HtmlForm form1;

		// Token: 0x040005B6 RID: 1462
		protected Panel pnlSearch;

		// Token: 0x040005B7 RID: 1463
		protected Area_Basic Area_Basic1;

		// Token: 0x040005B8 RID: 1464
		protected Panel pnlSchoolsStat;
	}
}
