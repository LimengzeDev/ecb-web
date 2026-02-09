using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000AA RID: 170
	public class Hyperlink : Var1or2ArgFunction
	{
		// Token: 0x060003E3 RID: 995 RVA: 0x0000F0C9 File Offset: 0x0000D2C9
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			return arg0;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0000F0CC File Offset: 0x0000D2CC
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			return arg1;
		}
	}
}
