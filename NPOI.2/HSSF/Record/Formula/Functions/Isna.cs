using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020000C8 RID: 200
	public class Isna : LogicalFunction
	{
		// Token: 0x06000695 RID: 1685 RVA: 0x0000F07D File Offset: 0x0000D27D
		protected override bool Evaluate(ValueEval arg)
		{
			return arg == ErrorEval.NA;
		}
	}
}
