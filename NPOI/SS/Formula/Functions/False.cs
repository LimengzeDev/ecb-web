using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000424 RID: 1060
	public class False : Fixed0ArgFunction
	{
		// Token: 0x0600284D RID: 10317 RVA: 0x00082CA8 File Offset: 0x00080EA8
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex)
		{
			return BoolEval.FALSE;
		}
	}
}
