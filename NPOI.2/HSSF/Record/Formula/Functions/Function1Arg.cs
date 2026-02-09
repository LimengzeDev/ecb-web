using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200002B RID: 43
	public interface Function1Arg : Function
	{
		// Token: 0x06000177 RID: 375
		ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0);
	}
}
