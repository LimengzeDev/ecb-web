using System;
using System.Data;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using WXZB.BLL;
using YunEdu.Authority;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x02000067 RID: 103
	public class ZB_DeviceConfigStandard : AdminCommonJC
	{
		// Token: 0x06000268 RID: 616 RVA: 0x0002DC5C File Offset: 0x0002BE5C
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0002DC68 File Offset: 0x0002BE68
		protected void btnIsStandardExcel_Click(object sender, EventArgs e)
		{
			DataTable dataTable = new ZB_DeviceInfo().GetStandard(base.modelAreaUser.ColumnID.ToString(), this.ddlEduStageCode.SelectedValue, true).Tables[0];
			MemoryStream memoryStream = new MemoryStream();
			HSSFWorkbook hssfworkbook = new HSSFWorkbook();
			ISheet sheet = hssfworkbook.CreateSheet("Sheet1");
			sheet.SetColumnWidth(0, 12000);
			sheet.SetColumnWidth(1, 10000);
			sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, 3));
			ICellStyle cellStyle = hssfworkbook.CreateCellStyle();
			cellStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
			cellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
			cellStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
			cellStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
			cellStyle.VerticalAlignment = VerticalAlignment.CENTER;
			cellStyle.Alignment = HorizontalAlignment.CENTER;
			IFont font = hssfworkbook.CreateFont();
			font.IsBold = true;
			font.FontHeight = 300.0;
			cellStyle.SetFont(font);
			IRow row = sheet.CreateRow(0);
			row.Height = 500;
			row.CreateCell(0).SetCellValue("达标校装备详情");
			row.CreateCell(1);
			row.CreateCell(2);
			row.CreateCell(3);
			row.GetCell(0).CellStyle = (row.GetCell(1).CellStyle = (row.GetCell(2).CellStyle = (row.GetCell(3).CellStyle = cellStyle)));
			ICellStyle cellStyle2 = hssfworkbook.CreateCellStyle();
			cellStyle2.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
			cellStyle2.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
			cellStyle2.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
			cellStyle2.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
			cellStyle2.VerticalAlignment = VerticalAlignment.CENTER;
			cellStyle2.Alignment = HorizontalAlignment.CENTER;
			IFont font2 = hssfworkbook.CreateFont();
			font2.IsBold = true;
			cellStyle2.SetFont(font2);
			IRow row2 = sheet.CreateRow(1);
			row2.Height = 300;
			row2.CreateCell(0).SetCellValue("学校名称");
			row2.CreateCell(1).SetCellValue("一级类别");
			row2.CreateCell(2).SetCellValue("标准数量");
			row2.CreateCell(3).SetCellValue("现存数量");
			row2.GetCell(0).CellStyle = (row2.GetCell(1).CellStyle = (row2.GetCell(2).CellStyle = (row2.GetCell(3).CellStyle = cellStyle2)));
			ICellStyle cellStyle3 = hssfworkbook.CreateCellStyle();
			cellStyle3.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				IRow row3 = sheet.CreateRow(i + 2);
				ICell cell = row3.CreateCell(0);
				ICell cell2 = row3.CreateCell(1);
				ICell cell3 = row3.CreateCell(2);
				ICell cell4 = row3.CreateCell(3);
				cell.SetCellValue(dataTable.Rows[i]["AreaName"].ToString());
				cell2.SetCellValue(dataTable.Rows[i]["TypeName"].ToString());
				cell3.SetCellValue(dataTable.Rows[i]["standardCount"].ToString());
				cell4.SetCellValue(dataTable.Rows[i]["existsCount"].ToString());
				if (dataTable.Rows.Count - i != 1)
				{
					cell.CellStyle = (cell2.CellStyle = (cell3.CellStyle = (cell4.CellStyle = cellStyle3)));
				}
				else
				{
					ICellStyle cellStyle4 = hssfworkbook.CreateCellStyle();
					cellStyle4.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
					cellStyle4.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
					cell.CellStyle = (cell2.CellStyle = (cell3.CellStyle = (cell4.CellStyle = cellStyle4)));
				}
			}
			hssfworkbook.Write(memoryStream);
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode("各校达标装备" + DateTime.Now.ToString("yyyyMMdd") + ".xls"));
			base.Response.BinaryWrite(memoryStream.ToArray());
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0002E0E4 File Offset: 0x0002C2E4
		protected void btnNotStandardExcel_Click(object sender, EventArgs e)
		{
			DataTable dataTable = new ZB_DeviceInfo().GetStandard(base.modelAreaUser.ColumnID.ToString(), this.ddlEduStageCode.SelectedValue, false).Tables[0];
			MemoryStream memoryStream = new MemoryStream();
			HSSFWorkbook hssfworkbook = new HSSFWorkbook();
			ISheet sheet = hssfworkbook.CreateSheet("Sheet1");
			sheet.SetColumnWidth(0, 12000);
			sheet.SetColumnWidth(1, 10000);
			sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, 4));
			ICellStyle cellStyle = hssfworkbook.CreateCellStyle();
			cellStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
			cellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
			cellStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
			cellStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
			cellStyle.VerticalAlignment = VerticalAlignment.CENTER;
			cellStyle.Alignment = HorizontalAlignment.CENTER;
			IFont font = hssfworkbook.CreateFont();
			font.IsBold = true;
			font.FontHeight = 300.0;
			cellStyle.SetFont(font);
			IRow row = sheet.CreateRow(0);
			row.Height = 500;
			row.CreateCell(0).SetCellValue("达标校装备详情");
			row.CreateCell(1);
			row.CreateCell(2);
			row.CreateCell(3);
			row.CreateCell(4);
			row.GetCell(0).CellStyle = (row.GetCell(1).CellStyle = (row.GetCell(2).CellStyle = (row.GetCell(3).CellStyle = (row.GetCell(4).CellStyle = cellStyle))));
			ICellStyle cellStyle2 = hssfworkbook.CreateCellStyle();
			cellStyle2.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
			cellStyle2.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
			cellStyle2.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
			cellStyle2.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
			cellStyle2.VerticalAlignment = VerticalAlignment.CENTER;
			cellStyle2.Alignment = HorizontalAlignment.CENTER;
			IFont font2 = hssfworkbook.CreateFont();
			font2.IsBold = true;
			cellStyle2.SetFont(font2);
			IRow row2 = sheet.CreateRow(1);
			row2.Height = 300;
			row2.CreateCell(0).SetCellValue("学校名称");
			row2.CreateCell(1).SetCellValue("一级类别");
			row2.CreateCell(2).SetCellValue("标准数量");
			row2.CreateCell(3).SetCellValue("现存数量");
			row2.CreateCell(4).SetCellValue("差缺");
			row2.GetCell(0).CellStyle = (row2.GetCell(1).CellStyle = (row2.GetCell(2).CellStyle = (row2.GetCell(3).CellStyle = (row2.GetCell(4).CellStyle = cellStyle2))));
			ICellStyle cellStyle3 = hssfworkbook.CreateCellStyle();
			cellStyle3.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
			cellStyle3.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
			IFont font3 = hssfworkbook.CreateFont();
			font3.Color = 10;
			cellStyle3.SetFont(font3);
			ICellStyle cellStyle4 = hssfworkbook.CreateCellStyle();
			cellStyle4.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
			cellStyle4.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				IRow row3 = sheet.CreateRow(i + 2);
				ICell cell = row3.CreateCell(0);
				ICell cell2 = row3.CreateCell(1);
				ICell cell3 = row3.CreateCell(2);
				ICell cell4 = row3.CreateCell(3);
				ICell cell5 = row3.CreateCell(4);
				cell.SetCellValue(dataTable.Rows[i]["AreaName"].ToString());
				cell2.SetCellValue(dataTable.Rows[i]["TypeName"].ToString());
				cell3.SetCellValue(dataTable.Rows[i]["standardCount"].ToString());
				cell4.SetCellValue(dataTable.Rows[i]["existsCount"].ToString());
				cell5.SetCellValue(dataTable.Rows[i]["balance"].ToString());
				if (int.Parse(dataTable.Rows[i]["balance"].ToString()) > 0)
				{
					cell.CellStyle = (cell2.CellStyle = (cell3.CellStyle = (cell4.CellStyle = (cell5.CellStyle = cellStyle3))));
				}
				else
				{
					cell.CellStyle = (cell2.CellStyle = (cell3.CellStyle = (cell4.CellStyle = (cell5.CellStyle = cellStyle4))));
				}
			}
			hssfworkbook.Write(memoryStream);
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode("各校未达标装备" + DateTime.Now.ToString("yyyyMMdd") + ".xls"));
			base.Response.BinaryWrite(memoryStream.ToArray());
		}

		// Token: 0x04000554 RID: 1364
		protected HtmlForm form1;

		// Token: 0x04000555 RID: 1365
		protected Panel pnlSearch;

		// Token: 0x04000556 RID: 1366
		protected DropDownList ddlEduStageCode;

		// Token: 0x04000557 RID: 1367
		protected Button btnIsStandard;

		// Token: 0x04000558 RID: 1368
		protected Button btnNotStandard;

		// Token: 0x04000559 RID: 1369
		protected Button btnIsStandardExcel;

		// Token: 0x0400055A RID: 1370
		protected Button btnNotStandardExcel;

		// Token: 0x0400055B RID: 1371
		protected Panel pnlSchoolsStat;
	}
}
