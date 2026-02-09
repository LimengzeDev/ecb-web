using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000089 RID: 137
	public interface FreeRefFunction
	{
		// Token: 0x0600035F RID: 863
		ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec);
	}
}
