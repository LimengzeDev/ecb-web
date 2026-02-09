using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200042F RID: 1071
	public class Count : Function
	{
		// Token: 0x0600286A RID: 10346 RVA: 0x000830D6 File Offset: 0x000812D6
		public Count()
		{
			this._predicate = Count.defaultPredicate;
		}

		// Token: 0x0600286B RID: 10347 RVA: 0x000830E9 File Offset: 0x000812E9
		private Count(IMatchPredicate criteriaPredicate)
		{
			this._predicate = criteriaPredicate;
		}

		// Token: 0x0600286C RID: 10348 RVA: 0x000830F8 File Offset: 0x000812F8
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
				num2 += CountUtils.CountArg(args[i], this._predicate);
			}
			return new NumberEval((double)num2);
		}

		// Token: 0x0600286D RID: 10349 RVA: 0x00083144 File Offset: 0x00081344
		public static Count SubtotalInstance()
		{
			return new Count(Count.subtotalPredicate);
		}

		// Token: 0x04001364 RID: 4964
		private IMatchPredicate _predicate;

		// Token: 0x04001365 RID: 4965
		private static IMatchPredicate defaultPredicate = new Count.DefaultPredicate();

		// Token: 0x04001366 RID: 4966
		private static IMatchPredicate subtotalPredicate = new Count.SubtotalPredicate();

		// Token: 0x02000431 RID: 1073
		private class DefaultPredicate : IMatchPredicate
		{
			// Token: 0x06002870 RID: 10352 RVA: 0x00083166 File Offset: 0x00081366
			public bool Matches(ValueEval valueEval)
			{
				return valueEval is NumberEval || valueEval == MissingArgEval.instance;
			}
		}

		// Token: 0x02000433 RID: 1075
		private class SubtotalPredicate : I_MatchAreaPredicate, IMatchPredicate
		{
			// Token: 0x06002873 RID: 10355 RVA: 0x00083185 File Offset: 0x00081385
			public bool Matches(ValueEval valueEval)
			{
				return Count.defaultPredicate.Matches(valueEval);
			}

			// Token: 0x06002874 RID: 10356 RVA: 0x00083192 File Offset: 0x00081392
			public bool Matches(TwoDEval x, int rowIndex, int columnIndex)
			{
				return !x.IsSubTotal(rowIndex, columnIndex);
			}
		}
	}
}
