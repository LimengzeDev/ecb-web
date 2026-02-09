using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200002F RID: 47
	public interface Function0Arg : Function
	{
		// Token: 0x06000181 RID: 385
		ValueEval Evaluate(int srcRowIndex, int srcColumnIndex);
	}
}
