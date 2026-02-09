using System;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003EE RID: 1006
	public class EqualEval : RelationalOperationEval
	{
		// Token: 0x06002772 RID: 10098 RVA: 0x0007F5D2 File Offset: 0x0007D7D2
		public override bool ConvertComparisonResult(int cmpResult)
		{
			return cmpResult == 0;
		}
	}
}
