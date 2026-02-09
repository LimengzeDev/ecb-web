using System;
using NPOI.SS.Formula.PTG;
using NPOI.SS.Formula.Udf;

namespace NPOI.SS.Formula
{
	// Token: 0x020002E7 RID: 743
	public interface IEvaluationWorkbook
	{
		// Token: 0x06001C76 RID: 7286
		string GetSheetName(int sheetIndex);

		// Token: 0x06001C77 RID: 7287
		int GetSheetIndex(IEvaluationSheet sheet);

		// Token: 0x06001C78 RID: 7288
		int GetSheetIndex(string sheetName);

		// Token: 0x06001C79 RID: 7289
		IEvaluationSheet GetSheet(int sheetIndex);

		// Token: 0x06001C7A RID: 7290
		ExternalSheet GetExternalSheet(int externSheetIndex);

		// Token: 0x06001C7B RID: 7291
		ExternalSheet GetExternalSheet(string firstSheetName, string lastSheetName, int externalWorkbookNumber);

		// Token: 0x06001C7C RID: 7292
		int ConvertFromExternSheetIndex(int externSheetIndex);

		// Token: 0x06001C7D RID: 7293
		ExternalName GetExternalName(int externSheetIndex, int externNameIndex);

		// Token: 0x06001C7E RID: 7294
		ExternalName GetExternalName(string nameName, string sheetName, int externalWorkbookNumber);

		// Token: 0x06001C7F RID: 7295
		IEvaluationName GetName(NamePtg namePtg);

		// Token: 0x06001C80 RID: 7296
		IEvaluationName GetName(string name, int sheetIndex);

		// Token: 0x06001C81 RID: 7297
		string ResolveNameXText(NameXPtg ptg);

		// Token: 0x06001C82 RID: 7298
		Ptg[] GetFormulaTokens(IEvaluationCell cell);

		// Token: 0x06001C83 RID: 7299
		UDFFinder GetUDFFinder();
	}
}
