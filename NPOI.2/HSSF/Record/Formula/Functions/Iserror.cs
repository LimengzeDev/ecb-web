using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200035D RID: 861
	public class Iserror : LogicalFunction
	{
		// Token: 0x06002021 RID: 8225 RVA: 0x0005D6FA File Offset: 0x0005B8FA
		protected override bool Evaluate(ValueEval arg)
		{
			return arg is ErrorEval;
		}
	}
}
