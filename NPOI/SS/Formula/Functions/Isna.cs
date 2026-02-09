using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000459 RID: 1113
	public class Isna : LogicalFunction
	{
		// Token: 0x0600290B RID: 10507 RVA: 0x0008525C File Offset: 0x0008345C
		protected override bool Evaluate(ValueEval arg)
		{
			return arg == ErrorEval.NA;
		}
	}
}
