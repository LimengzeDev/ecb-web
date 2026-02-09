using System;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.SS.Formula;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000033 RID: 51
	public interface FreeRefFunction
	{
		// Token: 0x06000189 RID: 393
		ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec);
	}
}
