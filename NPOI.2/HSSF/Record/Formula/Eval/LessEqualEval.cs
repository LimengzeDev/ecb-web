using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x0200026D RID: 621
	public class LessEqualEval : RelationalOperationEval
	{
		// Token: 0x06001672 RID: 5746 RVA: 0x0003CEC5 File Offset: 0x0003B0C5
		public override bool ConvertComparisonResult(int cmpResult)
		{
			return cmpResult <= 0;
		}
	}
}
