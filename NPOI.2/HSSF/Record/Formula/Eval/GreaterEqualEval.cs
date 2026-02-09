using System;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x020003A5 RID: 933
	public class GreaterEqualEval : RelationalOperationEval
	{
		// Token: 0x060021DD RID: 8669 RVA: 0x00063069 File Offset: 0x00061269
		public override bool ConvertComparisonResult(int cmpResult)
		{
			return cmpResult >= 0;
		}
	}
}
