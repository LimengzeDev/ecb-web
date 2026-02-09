using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200045D RID: 1117
	public class Istext : LogicalFunction
	{
		// Token: 0x06002913 RID: 10515 RVA: 0x000852BC File Offset: 0x000834BC
		protected override bool Evaluate(ValueEval arg)
		{
			return arg is StringEval;
		}
	}
}
