using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000458 RID: 1112
	public class Islogical : LogicalFunction
	{
		// Token: 0x06002909 RID: 10505 RVA: 0x00085249 File Offset: 0x00083449
		protected override bool Evaluate(ValueEval arg)
		{
			return arg is BoolEval;
		}
	}
}
