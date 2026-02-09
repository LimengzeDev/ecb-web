using System;
using NPOI.HSSF.Record.Formula;

namespace NPOI.SS.Formula
{
	// Token: 0x02000068 RID: 104
	public interface FormulaRenderingWorkbook
	{
		// Token: 0x06000339 RID: 825
		ExternalSheet GetExternalSheet(int externSheetIndex);

		// Token: 0x0600033A RID: 826
		string GetSheetNameByExternSheet(int externSheetIndex);

		// Token: 0x0600033B RID: 827
		string ResolveNameXText(NameXPtg nameXPtg);

		// Token: 0x0600033C RID: 828
		string GetNameText(NamePtg namePtg);
	}
}
