using System;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003F2 RID: 1010
	public class LessThanEval : RelationalOperationEval
	{
		// Token: 0x0600277A RID: 10106 RVA: 0x0007F610 File Offset: 0x0007D810
		public override bool ConvertComparisonResult(int cmpResult)
		{
			return cmpResult < 0;
		}
	}
}
