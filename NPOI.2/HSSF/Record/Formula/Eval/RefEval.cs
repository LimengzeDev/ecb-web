using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x020002A1 RID: 673
	public interface RefEval : ValueEval
	{
		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06001816 RID: 6166
		ValueEval InnerValueEval { get; }

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06001817 RID: 6167
		int Column { get; }

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06001818 RID: 6168
		int Row { get; }

		// Token: 0x06001819 RID: 6169
		AreaEval Offset(int relFirstRowIx, int relLastRowIx, int relFirstColIx, int relLastColIx);
	}
}
