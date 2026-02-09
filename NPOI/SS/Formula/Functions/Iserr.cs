using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020002EC RID: 748
	public class Iserr : LogicalFunction
	{
		// Token: 0x06001CA6 RID: 7334 RVA: 0x0006436B File Offset: 0x0006256B
		protected override bool Evaluate(ValueEval arg)
		{
			return arg is ErrorEval && arg != ErrorEval.NA;
		}
	}
}
