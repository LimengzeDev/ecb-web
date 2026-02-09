using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200029F RID: 671
	public class Istext : LogicalFunction
	{
		// Token: 0x06001812 RID: 6162 RVA: 0x00043778 File Offset: 0x00041978
		protected override bool Evaluate(ValueEval arg)
		{
			return arg is StringEval;
		}
	}
}
