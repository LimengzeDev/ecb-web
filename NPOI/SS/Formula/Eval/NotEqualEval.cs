using System;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003F3 RID: 1011
	public class NotEqualEval : RelationalOperationEval
	{
		// Token: 0x0600277C RID: 10108 RVA: 0x0007F61E File Offset: 0x0007D81E
		public override bool ConvertComparisonResult(int cmpResult)
		{
			return cmpResult != 0;
		}
	}
}
