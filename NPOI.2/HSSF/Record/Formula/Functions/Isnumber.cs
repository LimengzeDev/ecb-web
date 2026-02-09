using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020001AD RID: 429
	public class Isnumber : LogicalFunction
	{
		// Token: 0x0600107F RID: 4223 RVA: 0x0002BF61 File Offset: 0x0002A161
		protected override bool Evaluate(ValueEval arg)
		{
			return arg is NumberEval;
		}
	}
}
