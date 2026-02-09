using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000091 RID: 145
	public interface Function1Arg : Function
	{
		// Token: 0x0600037C RID: 892
		ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0);
	}
}
