using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200045C RID: 1116
	public class Isref : Fixed1ArgFunction
	{
		// Token: 0x06002911 RID: 10513 RVA: 0x00085297 File Offset: 0x00083497
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			if (arg0 is RefEval || arg0 is AreaEval)
			{
				return BoolEval.TRUE;
			}
			return BoolEval.FALSE;
		}
	}
}
