using System;
using System.Text;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200029E RID: 670
	public class Replace : TextFunction
	{
		// Token: 0x06001810 RID: 6160 RVA: 0x000436CC File Offset: 0x000418CC
		public override ValueEval EvaluateFunc(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			if (args.Length != 4)
			{
				return ErrorEval.VALUE_INVALID;
			}
			string text = TextFunction.EvaluateStringArg(args[0], srcCellRow, srcCellCol);
			int num = TextFunction.EvaluateIntArg(args[1], srcCellRow, srcCellCol);
			int num2 = TextFunction.EvaluateIntArg(args[2], srcCellRow, srcCellCol);
			string value = TextFunction.EvaluateStringArg(args[3], srcCellRow, srcCellCol);
			if (num < 1 || num2 < 0)
			{
				return ErrorEval.VALUE_INVALID;
			}
			StringBuilder stringBuilder = new StringBuilder(text);
			if (num <= text.Length && num2 != 0)
			{
				stringBuilder.Remove(num - 1, num - 1 + num2);
			}
			if (num > stringBuilder.Length)
			{
				stringBuilder.Append(value);
			}
			else
			{
				stringBuilder.Insert(num - 1, value);
			}
			return new StringEval(stringBuilder.ToString());
		}
	}
}
