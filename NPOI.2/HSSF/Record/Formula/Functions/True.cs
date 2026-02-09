using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020001AE RID: 430
	public class True : Fixed0ArgFunction
	{
		// Token: 0x06001081 RID: 4225 RVA: 0x0002BF74 File Offset: 0x0002A174
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex)
		{
			return BoolEval.TRUE;
		}
	}
}
