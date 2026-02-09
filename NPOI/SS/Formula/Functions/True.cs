using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000427 RID: 1063
	public class True : Fixed0ArgFunction
	{
		// Token: 0x06002854 RID: 10324 RVA: 0x00082D2F File Offset: 0x00080F2F
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex)
		{
			return BoolEval.TRUE;
		}
	}
}
