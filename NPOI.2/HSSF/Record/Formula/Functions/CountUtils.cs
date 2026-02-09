using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000143 RID: 323
	internal class CountUtils
	{
		// Token: 0x06000B87 RID: 2951 RVA: 0x0001BD97 File Offset: 0x00019F97
		private CountUtils()
		{
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x0001BDA0 File Offset: 0x00019FA0
		public static int CountMatchingCellsInArea(AreaEval areaEval, I_MatchPredicate criteriaPredicate)
		{
			int num = 0;
			int height = areaEval.Height;
			int width = areaEval.Width;
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < width; j++)
				{
					ValueEval relativeValue = areaEval.GetRelativeValue(i, j);
					if (criteriaPredicate.Matches(relativeValue))
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x0001BDF3 File Offset: 0x00019FF3
		public static int CountMatchingCell(RefEval refEval, I_MatchPredicate criteriaPredicate)
		{
			if (criteriaPredicate.Matches(refEval.InnerValueEval))
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x0001BE08 File Offset: 0x0001A008
		public static int CountArg(ValueEval eval, I_MatchPredicate criteriaPredicate)
		{
			if (eval == null)
			{
				throw new ArgumentException("eval must not be null");
			}
			if (eval is AreaEval)
			{
				return CountUtils.CountMatchingCellsInArea((AreaEval)eval, criteriaPredicate);
			}
			if (eval is RefEval)
			{
				return CountUtils.CountMatchingCell((RefEval)eval, criteriaPredicate);
			}
			if (!criteriaPredicate.Matches(eval))
			{
				return 0;
			}
			return 1;
		}
	}
}
