using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x0200006F RID: 111
	public class ZB_Report_Analysis : AdminCommonJC
	{
		// Token: 0x0600028D RID: 653 RVA: 0x000301BC File Offset: 0x0002E3BC
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x0600028E RID: 654 RVA: 0x000301C0 File Offset: 0x0002E3C0
		protected void btn_Click(object sender, EventArgs e)
		{
			ExcelHelper excelHelper = new ExcelHelper();
			excelHelper.ExportByWeb("<table>" + this.hidExcel.Value + "</table>", "装备报表统计.xls");
		}

		// Token: 0x040005DD RID: 1501
		protected HtmlForm form1;

		// Token: 0x040005DE RID: 1502
		protected Panel pnlSearch;

		// Token: 0x040005DF RID: 1503
		protected Button btn;

		// Token: 0x040005E0 RID: 1504
		protected HiddenField hidExcel;

		// Token: 0x040005E1 RID: 1505
		protected HtmlInputHidden hdSchool;

		// Token: 0x040005E2 RID: 1506
		protected HtmlInputHidden hidEduStage;
	}
}
