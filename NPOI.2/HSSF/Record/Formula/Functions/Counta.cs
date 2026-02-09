using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000360 RID: 864
	public class Counta : Function
	{
		// Token: 0x06002028 RID: 8232 RVA: 0x0005D754 File Offset: 0x0005B954
		public ValueEval Evaluate(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			int num = args.Length;
			if (num < 1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			if (num > 30)
			{
				return ErrorEval.VALUE_INVALID;
			}
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				num2 += CountUtils.CountArg(args[i], Counta.predicate);
			}
			return new NumberEval((double)num2);
		}

		// Token: 0x04000F7D RID: 3965
		private static I_MatchPredicate predicate = new Counta.MatchPredicate1();

		// Token: 0x02000361 RID: 865
		public class MatchPredicate1 : I_MatchPredicate
		{
			// Token: 0x0600202B RID: 8235 RVA: 0x0005D7B3 File Offset: 0x0005B9B3
			public bool Matches(ValueEval valueEval)
			{
				return valueEval != BlankEval.instance;
			}
		}
	}
}
