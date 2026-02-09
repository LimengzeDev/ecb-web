using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x02000364 RID: 868
	public class NotEqualEval : RelationalOperationEval
	{
		// Token: 0x06002037 RID: 8247 RVA: 0x0005D979 File Offset: 0x0005BB79
		public override bool ConvertComparisonResult(int cmpResult)
		{
			return cmpResult != 0;
		}
	}
}
