using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x02000365 RID: 869
	public class EqualEval : RelationalOperationEval
	{
		// Token: 0x06002039 RID: 8249 RVA: 0x0005D98A File Offset: 0x0005BB8A
		public override bool ConvertComparisonResult(int cmpResult)
		{
			return cmpResult == 0;
		}
	}
}
