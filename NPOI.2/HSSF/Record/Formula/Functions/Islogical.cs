using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000269 RID: 617
	public class Islogical : LogicalFunction
	{
		// Token: 0x06001669 RID: 5737 RVA: 0x0003CE3A File Offset: 0x0003B03A
		protected override bool Evaluate(ValueEval arg)
		{
			return arg is BoolEval;
		}
	}
}
