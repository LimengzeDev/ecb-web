using System;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020000CE RID: 206
	public interface Pxg
	{
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000497 RID: 1175
		int ExternalWorkbookNumber { get; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000498 RID: 1176
		// (set) Token: 0x06000499 RID: 1177
		string SheetName { get; set; }

		// Token: 0x0600049A RID: 1178
		string ToFormulaString();
	}
}
