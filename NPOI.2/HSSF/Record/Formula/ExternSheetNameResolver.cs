using System;
using System.Text;
using NPOI.SS.Formula;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020001AF RID: 431
	public class ExternSheetNameResolver
	{
		// Token: 0x06001083 RID: 4227 RVA: 0x0002BF84 File Offset: 0x0002A184
		public static string PrependSheetName(FormulaRenderingWorkbook book, int field_1_index_extern_sheet, string cellRefText)
		{
			ExternalSheet externalSheet = book.GetExternalSheet(field_1_index_extern_sheet);
			StringBuilder stringBuilder;
			if (externalSheet != null)
			{
				string workbookName = externalSheet.GetWorkbookName();
				string sheetName = externalSheet.GetSheetName();
				stringBuilder = new StringBuilder(workbookName.Length + sheetName.Length + cellRefText.Length + 4);
				SheetNameFormatter.AppendFormat(stringBuilder, workbookName, sheetName);
			}
			else
			{
				string sheetNameByExternSheet = book.GetSheetNameByExternSheet(field_1_index_extern_sheet);
				stringBuilder = new StringBuilder(sheetNameByExternSheet.Length + cellRefText.Length + 4);
				if (sheetNameByExternSheet.Length < 1)
				{
					stringBuilder.Append("#REF");
				}
				else
				{
					SheetNameFormatter.AppendFormat(stringBuilder, sheetNameByExternSheet);
				}
			}
			stringBuilder.Append('!');
			stringBuilder.Append(cellRefText);
			return stringBuilder.ToString();
		}
	}
}
