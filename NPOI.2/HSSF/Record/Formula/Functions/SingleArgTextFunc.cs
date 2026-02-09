using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200007D RID: 125
	public abstract class SingleArgTextFunc : TextFunction
	{
		// Token: 0x060003E5 RID: 997 RVA: 0x000098BC File Offset: 0x00007ABC
		public override ValueEval EvaluateFunc(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			if (args.Length != 1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			string arg = TextFunction.EvaluateStringArg(args[0], srcCellRow, srcCellCol);
			return this.Evaluate(arg);
		}

		// Token: 0x060003E6 RID: 998
		public abstract ValueEval Evaluate(string arg);
	}
}
