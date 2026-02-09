using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200002A RID: 42
	public interface Function
	{
		// Token: 0x06000176 RID: 374
		ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex);
	}
}
