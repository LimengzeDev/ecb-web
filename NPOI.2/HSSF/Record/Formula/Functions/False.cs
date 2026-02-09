using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000302 RID: 770
	public class False : Fixed0ArgFunction
	{
		// Token: 0x06001C58 RID: 7256 RVA: 0x00050B64 File Offset: 0x0004ED64
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex)
		{
			return BoolEval.FALSE;
		}
	}
}
