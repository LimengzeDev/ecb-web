using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020002C5 RID: 709
	public class Pi : Fixed0ArgFunction
	{
		// Token: 0x060019D9 RID: 6617 RVA: 0x00048A68 File Offset: 0x00046C68
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex)
		{
			return Pi.PI_EVAL;
		}

		// Token: 0x04000C3A RID: 3130
		private static NumberEval PI_EVAL = new NumberEval(3.141592653589793);
	}
}
