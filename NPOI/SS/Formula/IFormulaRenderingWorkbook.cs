using System;
using NPOI.SS.Formula.PTG;

namespace NPOI.SS.Formula
{
	// Token: 0x0200035C RID: 860
	public interface IFormulaRenderingWorkbook
	{
		// Token: 0x06002189 RID: 8585
		ExternalSheet GetExternalSheet(int externSheetIndex);

		// Token: 0x0600218A RID: 8586
		string GetSheetFirstNameByExternSheet(int externSheetIndex);

		// Token: 0x0600218B RID: 8587
		string GetSheetLastNameByExternSheet(int externSheetIndex);

		// Token: 0x0600218C RID: 8588
		string ResolveNameXText(NameXPtg nameXPtg);

		// Token: 0x0600218D RID: 8589
		string GetNameText(NamePtg namePtg);
	}
}
