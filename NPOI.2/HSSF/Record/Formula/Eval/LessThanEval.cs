using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x020003CE RID: 974
	public class LessThanEval : RelationalOperationEval
	{
		// Token: 0x06002332 RID: 9010 RVA: 0x00067D73 File Offset: 0x00065F73
		public override bool ConvertComparisonResult(int cmpResult)
		{
			return cmpResult < 0;
		}
	}
}
