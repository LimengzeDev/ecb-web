using System;
using System.Text;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004B1 RID: 1201
	public class Concatenate : TextFunction
	{
		// Token: 0x06002A3E RID: 10814 RVA: 0x00088ADC File Offset: 0x00086CDC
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
