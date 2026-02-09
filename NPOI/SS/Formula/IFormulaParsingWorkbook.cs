using System;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Util;

namespace NPOI.SS.Formula
{
	// Token: 0x0200035D RID: 861
	public interface IFormulaParsingWorkbook
	{
		// Token: 0x0600218E RID: 8590
		IEvaluationName GetName(string name, int sheetIndex);

		// Token: 0x0600218F RID: 8591
		Ptg GetNameXPtg(string name, SheetIdentifier sheet);

		// Token: 0x06002190 RID: 8592
		Ptg Get3DReferencePtg(CellReference cell, SheetIdentifier sheet);

		// Token: 0x06002191 RID: 8593
		Ptg Get3DReferencePtg(AreaReference area, SheetIdentifier sheet);

		// Token: 0x06002192 RID: 8594
		int GetExternalSheetIndex(string sheetName);

		// Token: 0x06002193 RID: 8595
		int GetExternalSheetIndex(string workbookName, string sheetName);

		// Token: 0x06002194 RID: 8596
		SpreadsheetVersion GetSpreadsheetVersion();
	}
}
