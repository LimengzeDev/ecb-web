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
	// Token: 0x0200005F RID: 95
	public class ZB_Amount : AdminCommonJC
	{
		// Token: 0x06000231 RID: 561 RVA: 0x0002B128 File Offset: 0x00029328
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			}
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0002B15C File Offset: 0x0002935C
		protected void btn_Click(object sender, EventArgs e)
		{
			ExcelHelper excelHelper = new ExcelHelper();
			excelHelper.ExportByWeb("<table>" + this.hidExcel.Value + "</table>", "装备总量统计.xls");
		}

		// Token: 0x040004ED RID: 1261
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x040004EE RID: 1262
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x040004EF RID: 1263
		private YunEdu.Model.BM_Areas modelBM = new YunEdu.Model.BM_Areas();

		// Token: 0x040004F0 RID: 1264
		private YunEdu.BLL.BM_Areas bllBM = new YunEdu.BLL.BM_Areas();

		// Token: 0x040004F1 RID: 1265
		protected HtmlForm form1;

		// Token: 0x040004F2 RID: 1266
		protected Panel pnlSearch;

		// Token: 0x040004F3 RID: 1267
		protected Area_Basic Area_Basic1;

		// Token: 0x040004F4 RID: 1268
		protected DropDownList ddlSchoolPropCode;

		// Token: 0x040004F5 RID: 1269
		protected Button btn;

		// Token: 0x040004F6 RID: 1270
		protected HiddenField hidExcel;

		// Token: 0x040004F7 RID: 1271
		protected Panel pnlAmountStat;
	}
}
