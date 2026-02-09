using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000090 RID: 144
	public interface Function
	{
		// Token: 0x0600037B RID: 891
		ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex);
	}
}
