using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000457 RID: 1111
	public class Iserror : LogicalFunction
	{
		// Token: 0x06002907 RID: 10503 RVA: 0x00085236 File Offset: 0x00083436
		protected override bool Evaluate(ValueEval arg)
		{
			return arg is ErrorEval;
		}
	}
}
