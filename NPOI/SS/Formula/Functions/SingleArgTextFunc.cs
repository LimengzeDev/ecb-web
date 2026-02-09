using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000C4 RID: 196
	public abstract class SingleArgTextFunc : TextFunction
	{
		// Token: 0x06000448 RID: 1096 RVA: 0x00010FF0 File Offset: 0x0000F1F0
		public override ValueEval EvaluateFunc(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			if (args.Length != 1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			string arg = TextFunction.EvaluateStringArg(args[0], srcCellRow, srcCellCol);
			return this.Evaluate(arg);
		}

		// Token: 0x06000449 RID: 1097
		public abstract ValueEval Evaluate(string arg);
	}
}
