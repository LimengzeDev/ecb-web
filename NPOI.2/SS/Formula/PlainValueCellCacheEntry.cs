using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.SS.Formula
{
	// Token: 0x02000349 RID: 841
	public class PlainValueCellCacheEntry : CellCacheEntry
	{
		// Token: 0x06001F9C RID: 8092 RVA: 0x0005B95F File Offset: 0x00059B5F
		public PlainValueCellCacheEntry(ValueEval value)
		{
			base.UpdateValue(value);
		}
	}
}
