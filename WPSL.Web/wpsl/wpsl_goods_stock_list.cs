using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WPSL.BLL;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.Common;

namespace WPSL.Web.wpsl
{
	// Token: 0x02000028 RID: 40
	public class wpsl_goods_stock_list : AdminCommonJC
	{
		// Token: 0x06000125 RID: 293 RVA: 0x0001A394 File Offset: 0x00018594
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.InitBind();
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x0001A3B5 File Offset: 0x000185B5
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0001A3C0 File Offset: 0x000185C0
		private void InitBind()
		{
			string strWhere = this.GetWhere().ToString();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("wpsl_goods_stock LEFT JOIN wpsl_goods ON wpsl_goods.SerialNo=wpsl_goods_stock.SerialNo", strWhere, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("wpsl_goods_stock LEFT JOIN wpsl_goods ON wpsl_goods.SerialNo=wpsl_goods_stock.SerialNo", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "wpsl_goods_stock.*,wpsl_goods.Name,wpsl_goods.Unit", strWhere, "wpsl_goods_stock.SerialNo DESC", null);
			this.gvData.DataBind();
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0001A438 File Offset: 0x00018638
		private StringBuilder GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("wpsl_goods_stock.ColumnId=" + base.modelAreaUser.ColumnID);
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND(wpsl_goods_stock.SerialNo like'%{0}%'OR wpsl_goods.Name like'%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0001A4AE File Offset: 0x000186AE
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitBind();
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0001A4B8 File Offset: 0x000186B8
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitBind();
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0001A4C4 File Offset: 0x000186C4
		protected void btnExportStock_Click(object sender, EventArgs e)
		{
			DataSet stockList = this.bllGoods_stock.GetStockList(base.modelAreaUser.ColumnID);
			if (stockList != null && stockList.Tables.Count > 0 && stockList.Tables[0].Rows.Count > 0)
			{
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "物品库存.xls";
				DataToExcel.ExportEasy(stockList.Tables[0], "物品名称,单位,库存数量", text, base.Server.MapPath("/"));
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode("物品库存.xls"));
				string filename = base.Server.MapPath(text);
				base.Response.TransmitFile(filename);
			}
			else
			{
				MessageBox.Show(this, "未找到库存信息！");
			}
		}

		// Token: 0x040001A2 RID: 418
		private wpsl_goods_stock bllGoods_stock = new wpsl_goods_stock();

		// Token: 0x040001A3 RID: 419
		protected HtmlForm form1;

		// Token: 0x040001A4 RID: 420
		protected Panel pnlButtons;

		// Token: 0x040001A5 RID: 421
		protected TextBox txtKeywords;

		// Token: 0x040001A6 RID: 422
		protected Button btnSearch;

		// Token: 0x040001A7 RID: 423
		protected Panel btnAdd;

		// Token: 0x040001A8 RID: 424
		protected Button btnExportStock;

		// Token: 0x040001A9 RID: 425
		protected GridView gvData;

		// Token: 0x040001AA RID: 426
		protected AspNetPager AspNetPager1;
	}
}
