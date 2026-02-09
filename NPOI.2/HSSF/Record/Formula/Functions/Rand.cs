using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000391 RID: 913
	public class Rand : Fixed0ArgFunction
	{
		// Token: 0x060021AA RID: 8618 RVA: 0x00062878 File Offset: 0x00060A78
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex)
		{
			return new NumberEval(new Random().NextDouble());
		}
	}
}
