using System;
using NPOI.HSSF.Record.Formula;

namespace NPOI.SS.Formula
{
	// Token: 0x02000069 RID: 105
	public interface EvaluationWorkbook
	{
		// Token: 0x0600033D RID: 829
		string GetSheetName(int sheetIndex);

		// Token: 0x0600033E RID: 830
		int GetSheetIndex(EvaluationSheet sheet);

		// Token: 0x0600033F RID: 831
		int GetSheetIndex(string sheetName);

		// Token: 0x06000340 RID: 832
		EvaluationSheet GetSheet(int sheetIndex);

		// Token: 0x06000341 RID: 833
		ExternalSheet GetExternalSheet(int externSheetIndex);

		// Token: 0x06000342 RID: 834
		int ConvertFromExternSheetIndex(int externSheetIndex);

		// Token: 0x06000343 RID: 835
		EvaluationName GetName(NamePtg namePtg);

		// Token: 0x06000344 RID: 836
		string ResolveNameXText(NameXPtg ptg);

		// Token: 0x06000345 RID: 837
		Ptg[] GetFormulaTokens(EvaluationCell cell);
	}
}
