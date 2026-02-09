using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using TCSBM.BLL;
using TCSBM.Model;

namespace TCSBM.Web.tcsbm
{
	// Token: 0x0200000D RID: 13
	public class TCSBM_TestItem_download : Page
	{
		// Token: 0x0600004E RID: 78 RVA: 0x0000AB08 File Offset: 0x00008D08
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["RecordId"], out this.RecordId);
			if (!base.IsPostBack)
			{
				this.gvInfo.DataSource = new TCSBM.BLL.TCSBM_EnrolItem().GetList("ColumnId=(SELECT ColumnId FROM TCSBM_Records WHERE Id='" + this.RecordId + "')").Tables[0];
				this.gvInfo.DataBind();
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000AB8C File Offset: 0x00008D8C
		protected void lbtnDownload_Command(object sender, CommandEventArgs e)
		{
			TCSBM.Model.TCSBM_EnrolItem model = new TCSBM.BLL.TCSBM_EnrolItem().GetModel(int.Parse(e.CommandArgument.ToString()));
			if (model != null)
			{
				HSSFWorkbook hssfworkbook = new HSSFWorkbook();
				MemoryStream memoryStream = new MemoryStream();
				ISheet sheet = hssfworkbook.CreateSheet("Sheet1");
				IRow row = sheet.CreateRow(0);
				row.CreateCell(0).SetCellValue("姓名");
				row.CreateCell(1).SetCellValue("身份证号码");
				ICellStyle cellStyle = hssfworkbook.CreateCellStyle();
				IDataFormat dataFormat = hssfworkbook.CreateDataFormat();
				cellStyle.DataFormat = dataFormat.GetFormat("@");
				sheet.SetDefaultColumnStyle(1, cellStyle);
				sheet.SetColumnWidth(1, 5000);
				ICellStyle cellStyle2 = hssfworkbook.CreateCellStyle();
				cellStyle2.VerticalAlignment = VerticalAlignment.CENTER;
				cellStyle2.Alignment = HorizontalAlignment.CENTER;
				IFont font = hssfworkbook.CreateFont();
				font.IsBold = true;
				cellStyle2.SetFont(font);
				row.GetCell(0).CellStyle = cellStyle2;
				row.GetCell(1).CellStyle = cellStyle2;
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				DataTable dataTable = new TCSBM.BLL.TCSBM_TestItem().GetList("EnrolItemId=" + model.Id).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					row.CreateCell(row.Cells.Count).SetCellValue(dataRow["Name"].ToString());
					row.GetCell(row.Cells.Count - 1).CellStyle = cellStyle2;
					dictionary.Add(dataRow["id"].ToString(), row.Cells.Count - 1);
				}
				DataTable dataTable2 = new TCSBM.BLL.TCSBM_StudentInfo().GetList(string.Concat(new object[]
				{
					"RecordId='",
					this.RecordId,
					"'AND CheckResult=1 AND CHARINDEX('|",
					model.Code,
					"|',EnrolItem)>0 AND MatriculateUserId='",
					Guid.Empty,
					"'"
				})).Tables[0];
				for (int i = 0; i < dataTable2.Rows.Count; i++)
				{
					IRow row2 = sheet.CreateRow(i + 1);
					row2.CreateCell(0).SetCellValue(dataTable2.Rows[i]["StudentName"].ToString());
					row2.CreateCell(1).SetCellValue(dataTable2.Rows[i]["IdCardNo"].ToString());
				}
				hssfworkbook.Write(memoryStream);
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode("特长生" + model.Name + "考试成绩模板.xls"));
				base.Response.BinaryWrite(memoryStream.ToArray());
			}
		}

		// Token: 0x040000A9 RID: 169
		private Guid RecordId = Guid.Empty;

		// Token: 0x040000AA RID: 170
		protected HtmlForm form1;

		// Token: 0x040000AB RID: 171
		protected GridView gvInfo;
	}
}
