using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200038D RID: 909
	public class Upper : SingleArgTextFunc
	{
		// Token: 0x060021A2 RID: 8610 RVA: 0x000627A4 File Offset: 0x000609A4
		public override ValueEval Evaluate(string arg)
		{
			return new StringEval(arg.ToLower());
		}
	}
}
