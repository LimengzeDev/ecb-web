using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000032 RID: 50
	public class Isref : Fixed1ArgFunction
	{
		// Token: 0x06000187 RID: 391 RVA: 0x00004CCC File Offset: 0x00002ECC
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
