using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004B4 RID: 1204
	public class Len : SingleArgTextFunc
	{
		// Token: 0x06002A46 RID: 10822 RVA: 0x00088C21 File Offset: 0x00086E21
		public override ValueEval Evaluate(string arg)
		{
			return new NumberEval((double)arg.Length);
		}
	}
}
