using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x02000060 RID: 96
	public class ZB_BaoShun_Stat : AdminCommonJC
	{
		// Token: 0x06000234 RID: 564 RVA: 0x0002B1CC File Offset: 0x000293CC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0002B200 File Offset: 0x00029400
		protected void btn_Click(object sender, EventArgs e)
		{
			ExcelHelper excelHelper = new ExcelHelper();
			excelHelper.ExportByWeb("<table>" + this.hidExcel.Value + "</table>", "装备报损统计.xls");
		}

		// Token: 0x040004F8 RID: 1272
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040004F9 RID: 1273
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040004FA RID: 1274
		private YunEdu.Model.BM_Areas modelBM = new YunEdu.Model.BM_Areas();

		// Token: 0x040004FB RID: 1275
		private YunEdu.BLL.BM_Areas bllBM = new YunEdu.BLL.BM_Areas();

		// Token: 0x040004FC RID: 1276
		protected HtmlForm form1;

		// Token: 0x040004FD RID: 1277
		protected Panel pnlSearch;

		// Token: 0x040004FE RID: 1278
		protected Area_Basic Area_Basic1;

		// Token: 0x040004FF RID: 1279
		protected Button btn;

		// Token: 0x04000500 RID: 1280
		protected HiddenField hidExcel;

		// Token: 0x04000501 RID: 1281
		protected Panel pnlSchoolsStat;
	}
}
