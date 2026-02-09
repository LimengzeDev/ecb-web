using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200045A RID: 1114
	public class Isnontext : LogicalFunction
	{
		// Token: 0x0600290D RID: 10509 RVA: 0x0008526E File Offset: 0x0008346E
		protected override bool Evaluate(ValueEval arg)
		{
			return !(arg is StringEval);
		}
	}
}
