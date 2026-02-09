using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000179 RID: 377
	public class Count : Function
	{
		// Token: 0x06000E11 RID: 3601 RVA: 0x000234A8 File Offset: 0x000216A8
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
				num2 += CountUtils.CountArg(args[i], Count.predicate);
			}
			return new NumberEval((double)num2);
		}

		// Token: 0x0400055D RID: 1373
		private static I_MatchPredicate predicate = new Count.I_MatchPredicate1();

		// Token: 0x0200017A RID: 378
		private class I_MatchPredicate1 : I_MatchPredicate
		{
			// Token: 0x06000E14 RID: 3604 RVA: 0x00023507 File Offset: 0x00021707
			public bool Matches(ValueEval valueEval)
			{
				return valueEval is NumberEval || valueEval == MissingArgEval.instance;
			}
		}
	}
}
