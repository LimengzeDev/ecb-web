using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200038E RID: 910
	public class Trim : SingleArgTextFunc
	{
		// Token: 0x060021A4 RID: 8612 RVA: 0x000627B9 File Offset: 0x000609B9
		public override ValueEval Evaluate(string arg)
		{
			return new StringEval(arg.Trim());
		}
	}
}
