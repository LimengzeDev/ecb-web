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
	// Token: 0x02000072 RID: 114
	public class ZBZB_Device_statistic : AdminCommonJC
	{
		// Token: 0x0600029D RID: 669 RVA: 0x00031138 File Offset: 0x0002F338
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			}
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0003116C File Offset: 0x0002F36C
		protected void btn_Click(object sender, EventArgs e)
		{
			ExcelHelper excelHelper = new ExcelHelper();
			excelHelper.ExportByWeb("<table>" + this.hidExcel.Value + "</table>", "学校装备统计.xls");
		}

		// Token: 0x0400060C RID: 1548
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400060D RID: 1549
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400060E RID: 1550
		private YunEdu.Model.BM_Areas modelBM = new YunEdu.Model.BM_Areas();

		// Token: 0x0400060F RID: 1551
		private YunEdu.BLL.BM_Areas bllBM = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000610 RID: 1552
		protected HtmlForm form1;

		// Token: 0x04000611 RID: 1553
		protected Panel pnlSearch;

		// Token: 0x04000612 RID: 1554
		protected Area_Basic Area_Basic1;

		// Token: 0x04000613 RID: 1555
		protected DropDownList dropType1;

		// Token: 0x04000614 RID: 1556
		protected DropDownList dropType2;

		// Token: 0x04000615 RID: 1557
		protected HtmlInputHidden hidTypeId;

		// Token: 0x04000616 RID: 1558
		protected Button btn;

		// Token: 0x04000617 RID: 1559
		protected HiddenField hidExcel;

		// Token: 0x04000618 RID: 1560
		protected Panel pnlSchoolsStat;

		// Token: 0x04000619 RID: 1561
		protected HtmlGenericControl pnlDeviceList;
	}
}
