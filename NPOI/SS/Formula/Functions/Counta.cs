using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000434 RID: 1076
	public class Counta : Function
	{
		// Token: 0x06002876 RID: 10358 RVA: 0x000831A7 File Offset: 0x000813A7
		public Counta()
		{
			this._predicate = Counta.defaultPredicate;
		}

		// Token: 0x06002877 RID: 10359 RVA: 0x000831BA File Offset: 0x000813BA
		private Counta(IMatchPredicate criteriaPredicate)
		{
			this._predicate = criteriaPredicate;
		}

		// Token: 0x06002878 RID: 10360 RVA: 0x000831CC File Offset: 0x000813CC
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

		// Token: 0x06002879 RID: 10361 RVA: 0x00083218 File Offset: 0x00081418
		public static Counta SubtotalInstance()
		{
			return new Counta(Counta.subtotalPredicate);
		}

		// Token: 0x04001367 RID: 4967
		private IMatchPredicate _predicate;

		// Token: 0x04001368 RID: 4968
		private static IMatchPredicate defaultPredicate = new Counta.DefaultPredicate();

		// Token: 0x04001369 RID: 4969
		private static IMatchPredicate subtotalPredicate = new Counta.SubtotalPredicate();

		// Token: 0x02000435 RID: 1077
		public class DefaultPredicate : IMatchPredicate
		{
			// Token: 0x0600287B RID: 10363 RVA: 0x0008323A File Offset: 0x0008143A
			public bool Matches(ValueEval valueEval)
			{
				return valueEval != BlankEval.instance;
			}
		}

		// Token: 0x02000436 RID: 1078
		public class SubtotalPredicate : I_MatchAreaPredicate, IMatchPredicate
		{
			// Token: 0x0600287D RID: 10365 RVA: 0x0008324F File Offset: 0x0008144F
			public bool Matches(ValueEval valueEval)
			{
				return Counta.defaultPredicate.Matches(valueEval);
			}

			// Token: 0x0600287E RID: 10366 RVA: 0x0008325C File Offset: 0x0008145C
			public bool Matches(TwoDEval areEval, int rowIndex, int columnIndex)
			{
				return !areEval.IsSubTotal(rowIndex, columnIndex);
			}
		}
	}
}
