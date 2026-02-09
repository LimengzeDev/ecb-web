using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula
{
	// Token: 0x020004D2 RID: 1234
	public class PlainValueCellCacheEntry : CellCacheEntry
	{
		// Token: 0x06002AF2 RID: 10994 RVA: 0x0008B444 File Offset: 0x00089644
		public PlainValueCellCacheEntry(ValueEval value)
		{
			base.UpdateValue(value);
		}
	}
}
