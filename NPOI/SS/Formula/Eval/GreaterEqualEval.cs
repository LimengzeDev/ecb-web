using System;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003EF RID: 1007
	public class GreaterEqualEval : RelationalOperationEval
	{
		// Token: 0x06002774 RID: 10100 RVA: 0x0007F5E0 File Offset: 0x0007D7E0
		public override bool ConvertComparisonResult(int cmpResult)
		{
			return cmpResult >= 0;
		}
	}
}
