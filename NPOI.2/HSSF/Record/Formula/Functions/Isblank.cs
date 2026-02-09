using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200035E RID: 862
	public class Isblank : LogicalFunction
	{
		// Token: 0x06002023 RID: 8227 RVA: 0x0005D70D File Offset: 0x0005B90D
		protected override bool Evaluate(ValueEval arg)
		{
			return arg is BlankEval;
		}
	}
}
