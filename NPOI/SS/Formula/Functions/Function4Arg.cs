using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200044A RID: 1098
	public interface Function4Arg : Function
	{
		// Token: 0x060028D0 RID: 10448
		ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2, ValueEval arg3);
	}
}
