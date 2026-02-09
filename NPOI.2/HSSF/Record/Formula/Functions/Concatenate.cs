using System;
using System.Text;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000213 RID: 531
	public class Concatenate : TextFunction
	{
		// Token: 0x0600131B RID: 4891 RVA: 0x000319EC File Offset: 0x0002FBEC
		public override ValueEval EvaluateFunc(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int i = 0;
			int num = args.Length;
			while (i < num)
			{
				stringBuilder.Append(TextFunction.EvaluateStringArg(args[i], srcCellRow, srcCellCol));
				i++;
			}
			return new StringEval(stringBuilder.ToString());
		}
	}
}
