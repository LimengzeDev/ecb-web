using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020000C3 RID: 195
	public class Exact : TextFunction
	{
		// Token: 0x06000684 RID: 1668 RVA: 0x0000ECAC File Offset: 0x0000CEAC
		public override ValueEval EvaluateFunc(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			if (args.Length != 2)
			{
				return ErrorEval.VALUE_INVALID;
			}
			string text = TextFunction.EvaluateStringArg(args[0], srcCellRow, srcCellCol);
			string value = TextFunction.EvaluateStringArg(args[1], srcCellRow, srcCellCol);
			return BoolEval.ValueOf(text.Equals(value));
		}
	}
}
