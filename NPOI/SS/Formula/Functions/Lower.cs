using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004B5 RID: 1205
	public class Lower : SingleArgTextFunc
	{
		// Token: 0x06002A48 RID: 10824 RVA: 0x00088C37 File Offset: 0x00086E37
		public override ValueEval Evaluate(string arg)
		{
			return new StringEval(arg.ToLower());
		}
	}
}
