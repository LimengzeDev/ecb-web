using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000437 RID: 1079
	public class Countblank : Fixed1ArgFunction
	{
		// Token: 0x06002880 RID: 10368 RVA: 0x00083274 File Offset: 0x00081474
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			double value;
			if (arg0 is RefEval)
			{
				value = (double)CountUtils.CountMatchingCellsInRef((RefEval)arg0, Countblank.predicate);
			}
			else
			{
				if (!(arg0 is ThreeDEval))
				{
					throw new ArgumentException("Bad range arg type (" + arg0.GetType().Name + ")");
				}
				value = (double)CountUtils.CountMatchingCellsInArea((ThreeDEval)arg0, Countblank.predicate);
			}
			return new NumberEval(value);
		}

		// Token: 0x0400136A RID: 4970
		private static IMatchPredicate predicate = new Countblank.BlankPredicate();

		// Token: 0x02000438 RID: 1080
		private class BlankPredicate : IMatchPredicate
		{
			// Token: 0x06002883 RID: 10371 RVA: 0x000832F3 File Offset: 0x000814F3
			public bool Matches(ValueEval valueEval)
			{
				return valueEval == BlankEval.instance;
			}
		}
	}
}
