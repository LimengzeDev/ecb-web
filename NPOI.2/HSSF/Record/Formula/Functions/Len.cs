using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200007E RID: 126
	public class Len : SingleArgTextFunc
	{
		// Token: 0x060003E7 RID: 999 RVA: 0x000098E7 File Offset: 0x00007AE7
		public override ValueEval Evaluate(string arg)
		{
			return new NumberEval((double)arg.Length);
		}
	}
}
