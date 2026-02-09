using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using WXZB.BLL;
using XYArea.Basic;
using YunEdu.Authority;

namespace WXZB.Web.wxzb.wx
{
	// Token: 0x02000041 RID: 65
	public class WX_Maintenance_statistics : AdminCommonJC
	{
		// Token: 0x0600017D RID: 381 RVA: 0x00019ECC File Offset: 0x000180CC
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.txtDateS.Text = DateTime.Now.Year + "-01-01";
				this.txtDateE.Text = DateTime.Now.ToString("yyyy-MM-dd");
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00019F4C File Offset: 0x0001814C
		private void Bind(string _controlId)
		{
			this.btnExport.CommandArgument = _controlId;
			this.Chart1.Width = int.Parse(this.hidWidth.Value);
			this.Chart1.ChartAreas[0].AxisX.Interval = 1.0;
			DataTable dataTable = new DataTable();
			if (_controlId == this.btnMaintainCosts.ID)
			{
				dataTable = new ZB_MaintainCost().GetSchoolMaintainCostRank(this.Area_Basic1.CurrentColumnPath, DateTime.Parse(this.txtDateS.Text + " 0:0:0"), DateTime.Parse(this.txtDateE.Text + " 23:59:59"));
				this.btnExport.CommandName = this.btnMaintainCosts.Text;
			}
			else if (_controlId == this.btnMaintainCostsStu.ID)
			{
				dataTable = new ZB_MaintainCost().GetSchoolMaintainCostStuAvgRank(this.Area_Basic1.CurrentColumnPath, DateTime.Parse(this.txtDateS.Text + " 0:0:0"), DateTime.Parse(this.txtDateE.Text + " 23:59:59")).Tables[0];
				this.btnExport.CommandName = this.btnMaintainCostsStu.Text;
			}
			this.gvInfo.Columns.Clear();
			foreach (object obj in dataTable.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				if (dataColumn.ColumnName.Contains("生均费用") || (!dataTable.Columns.Contains("生均费用") && !"排名,学校名称".Contains(dataColumn.ColumnName)))
				{
					Series series = new Series();
					series.LegendText = dataColumn.ColumnName;
					series.Label = "#VAL";
					series.LabelForeColor = Color.Black;
					series.XValueMember = "学校名称";
					series.YValueMembers = dataColumn.ColumnName;
					series.ChartType = SeriesChartType.RangeColumn;
					this.Chart1.Series.Add(series);
				}
				BoundField boundField = new BoundField();
				boundField.HeaderText = dataColumn.ColumnName;
				boundField.DataField = dataColumn.ColumnName;
				if ("维修总费用,生均费用".Contains(dataColumn.ColumnName))
				{
					boundField.ItemStyle.Font.Bold = true;
					boundField.ItemStyle.ForeColor = Color.Blue;
				}
				this.gvInfo.Columns.Add(boundField);
			}
			this.gvInfo.DataSource = dataTable;
			this.gvInfo.DataBind();
			dataTable.DefaultView.RowFilter = "排名<=10";
			if (dataTable.DefaultView.Count == 0)
			{
				this.Chart1.Height = 0;
			}
			this.Chart1.ChartAreas[0].AxisX.Interval = 1.0;
			this.Chart1.ChartAreas[0].AxisX.IntervalOffset = 1.0;
			this.Chart1.ChartAreas[0].AxisX.LabelStyle.IsStaggered = true;
			this.Chart1.DataSource = dataTable.DefaultView.ToTable();
			this.Chart1.DataBind();
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0001A334 File Offset: 0x00018534
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind((sender as Button).ID);
			this.btnExport.Visible = true;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0001A358 File Offset: 0x00018558
		protected void btnExport_Click(object sender, EventArgs e)
		{
			DataTable dataTable = new DataTable();
			if (this.btnExport.CommandArgument == this.btnMaintainCosts.ID)
			{
				dataTable = new ZB_MaintainCost().GetSchoolMaintainCostRank(this.Area_Basic1.CurrentColumnPath, DateTime.Parse(this.txtDateS.Text + " 0:0:0"), DateTime.Parse(this.txtDateE.Text + " 23:59:59"));
			}
			else if (this.btnExport.CommandArgument == this.btnMaintainCostsStu.ID)
			{
				dataTable = new ZB_MaintainCost().GetSchoolMaintainCostStuAvgRank(this.Area_Basic1.CurrentColumnPath, DateTime.Parse(this.txtDateS.Text + " 0:0:0"), DateTime.Parse(this.txtDateE.Text + " 23:59:59")).Tables[0];
			}
			HSSFWorkbook hssfworkbook = new HSSFWorkbook();
			MemoryStream memoryStream = new MemoryStream();
			ISheet sheet = hssfworkbook.CreateSheet("Sheet1");
			ICellStyle cellStyle = hssfworkbook.CreateCellStyle();
			IDataFormat dataFormat = hssfworkbook.CreateDataFormat();
			cellStyle.DataFormat = dataFormat.GetFormat("@");
			ICellStyle cellStyle2 = hssfworkbook.CreateCellStyle();
			IFont font = hssfworkbook.CreateFont();
			font.IsBold = true;
			cellStyle2.SetFont(font);
			cellStyle2.VerticalAlignment = VerticalAlignment.CENTER;
			cellStyle2.Alignment = HorizontalAlignment.CENTER;
			IRow row = sheet.CreateRow(0);
			ICellStyle cellStyle3 = hssfworkbook.CreateCellStyle();
			cellStyle3.VerticalAlignment = VerticalAlignment.CENTER;
			cellStyle3.Alignment = HorizontalAlignment.CENTER;
			foreach (object obj in dataTable.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				row.CreateCell(row.Cells.Count).SetCellValue(dataColumn.ColumnName);
				sheet.SetDefaultColumnStyle(row.Cells.Count - 1, cellStyle);
				sheet.SetColumnWidth(row.Cells.Count - 1, dataColumn.ColumnName.Length * 1200);
				row.GetCell(row.Cells.Count - 1).CellStyle = cellStyle2;
			}
			foreach (object obj2 in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj2;
				IRow row2 = sheet.CreateRow(sheet.PhysicalNumberOfRows);
				foreach (ICell cell in row.Cells)
				{
					row2.CreateCell(row2.Cells.Count).SetCellValue(dataRow[cell.ToString()].ToString());
					row2.GetCell(row2.Cells.Count - 1).CellStyle = cellStyle3;
				}
			}
			hssfworkbook.Write(memoryStream);
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(string.Concat(new string[]
			{
				this.btnExport.CommandName,
				this.txtDateS.Text.Replace("-", ""),
				"-",
				this.txtDateE.Text.Replace("-", ""),
				".xls"
			})));
			base.Response.BinaryWrite(memoryStream.ToArray());
		}

		// Token: 0x0400035F RID: 863
		protected HtmlForm form1;

		// Token: 0x04000360 RID: 864
		protected Panel pnlSearch;

		// Token: 0x04000361 RID: 865
		protected Area_Basic Area_Basic1;

		// Token: 0x04000362 RID: 866
		protected TextBox txtDateS;

		// Token: 0x04000363 RID: 867
		protected TextBox txtDateE;

		// Token: 0x04000364 RID: 868
		protected Button btnMaintainCosts;

		// Token: 0x04000365 RID: 869
		protected Button btnMaintainCostsStu;

		// Token: 0x04000366 RID: 870
		protected Button btnExport;

		// Token: 0x04000367 RID: 871
		protected Chart Chart1;

		// Token: 0x04000368 RID: 872
		protected GridView gvInfo;

		// Token: 0x04000369 RID: 873
		protected HiddenField hidWidth;
	}
}
