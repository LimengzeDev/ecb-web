using System;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003F0 RID: 1008
	public class GreaterThanEval : RelationalOperationEval
	{
		// Token: 0x06002776 RID: 10102 RVA: 0x0007F5F1 File Offset: 0x0007D7F1
		public override bool ConvertComparisonResult(int cmpResult)
		{
			return cmpResult > 0;
		}
	}
}
