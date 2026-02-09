using System;
using NPOI.HSSF.Record.Formula;

namespace NPOI.SS.Formula
{
	// Token: 0x0200000B RID: 11
	public interface FormulaParsingWorkbook
	{
		// Token: 0x06000033 RID: 51
		EvaluationName GetName(string name, int sheetIndex);

		// Token: 0x06000034 RID: 52
		NameXPtg GetNameXPtg(string name);

		// Token: 0x06000035 RID: 53
		int GetExternalSheetIndex(string sheetName);

		// Token: 0x06000036 RID: 54
		int GetExternalSheetIndex(string workbookName, string sheetName);

		// Token: 0x06000037 RID: 55
		SpreadsheetVersion GetSpreadsheetVersion();
	}
}
