using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000422 RID: 1058
	public interface Function0Arg : Function
	{
		// Token: 0x06002849 RID: 10313
		ValueEval Evaluate(int srcRowIndex, int srcColumnIndex);
	}
}
