using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000456 RID: 1110
	public class Isblank : LogicalFunction
	{
		// Token: 0x06002905 RID: 10501 RVA: 0x00085223 File Offset: 0x00083423
		protected override bool Evaluate(ValueEval arg)
		{
			return arg is BlankEval;
		}
	}
}
