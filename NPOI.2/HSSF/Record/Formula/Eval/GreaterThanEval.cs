using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x02000146 RID: 326
	public class GreaterThanEval : RelationalOperationEval
	{
		// Token: 0x06000B93 RID: 2963 RVA: 0x0001C0D6 File Offset: 0x0001A2D6
		public override bool ConvertComparisonResult(int cmpResult)
		{
			return cmpResult > 0;
		}
	}
}
