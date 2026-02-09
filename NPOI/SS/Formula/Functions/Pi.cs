using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000485 RID: 1157
	public class Pi : Fixed0ArgFunction
	{
		// Token: 0x060029AC RID: 10668 RVA: 0x0008718A File Offset: 0x0008538A
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex)
		{
			return Pi.PI_EVAL;
		}

		// Token: 0x040013AA RID: 5034
		private static readonly NumberEval PI_EVAL = new NumberEval(3.141592653589793);
	}
}
