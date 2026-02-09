using System;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003F1 RID: 1009
	public class LessEqualEval : RelationalOperationEval
	{
		// Token: 0x06002778 RID: 10104 RVA: 0x0007F5FF File Offset: 0x0007D7FF
		public override bool ConvertComparisonResult(int cmpResult)
		{
			return cmpResult <= 0;
		}
	}
}
