using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004B2 RID: 1202
	public class Exact : TextFunction
	{
		// Token: 0x06002A40 RID: 10816 RVA: 0x00088B24 File Offset: 0x00086D24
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
