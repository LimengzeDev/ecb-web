using System;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003EB RID: 1003
	public interface RefEval : ValueEval, ISheetRange
	{
		// Token: 0x0600275B RID: 10075
		ValueEval GetInnerValueEval(int sheetIndex);

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x0600275C RID: 10076
		int Column { get; }

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x0600275D RID: 10077
		int Row { get; }

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x0600275E RID: 10078
		int FirstSheetIndex { get; }

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x0600275F RID: 10079
		int LastSheetIndex { get; }

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x06002760 RID: 10080
		int NumberOfSheets { get; }

		// Token: 0x06002761 RID: 10081
		AreaEval Offset(int relFirstRowIx, int relLastRowIx, int relFirstColIx, int relLastColIx);
	}
}
