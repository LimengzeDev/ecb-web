using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200045B RID: 1115
	public class Isnumber : LogicalFunction
	{
		// Token: 0x0600290F RID: 10511 RVA: 0x00085284 File Offset: 0x00083484
		protected override bool Evaluate(ValueEval arg)
		{
			return arg is NumberEval;
		}
	}
}
