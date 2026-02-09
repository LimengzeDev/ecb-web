using System;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula
{
	// Token: 0x020002E2 RID: 738
	public interface IEvaluationCell
	{
		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06001C52 RID: 7250
		IEvaluationSheet Sheet { get; }

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06001C53 RID: 7251
		int RowIndex { get; }

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06001C54 RID: 7252
		int ColumnIndex { get; }

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06001C55 RID: 7253
		CellType CellType { get; }

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06001C56 RID: 7254
		double NumericCellValue { get; }

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06001C57 RID: 7255
		string StringCellValue { get; }

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06001C58 RID: 7256
		bool BooleanCellValue { get; }

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06001C59 RID: 7257
		int ErrorCellValue { get; }

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06001C5A RID: 7258
		object IdentityKey { get; }

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06001C5B RID: 7259
		CellType CachedFormulaResultType { get; }
	}
}
