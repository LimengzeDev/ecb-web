using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200010A RID: 266
	public class Lower : SingleArgTextFunc
	{
		// Token: 0x06000964 RID: 2404 RVA: 0x0001632C File Offset: 0x0001452C
		public override ValueEval Evaluate(string arg)
		{
			return new StringEval(arg.ToLower());
		}
	}
}
