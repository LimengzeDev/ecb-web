using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000487 RID: 1159
	public class Rand : Fixed0ArgFunction
	{
		// Token: 0x060029B6 RID: 10678 RVA: 0x000873E0 File Offset: 0x000855E0
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex)
		{
			return new NumberEval(new Random().NextDouble());
		}
	}
}
