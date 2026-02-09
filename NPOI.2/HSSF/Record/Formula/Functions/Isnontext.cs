using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200035C RID: 860
	public class Isnontext : LogicalFunction
	{
		// Token: 0x0600201F RID: 8223 RVA: 0x0005D6E4 File Offset: 0x0005B8E4
		protected override bool Evaluate(ValueEval arg)
		{
			return !(arg is StringEval);
		}
	}
}
