using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000440 RID: 1088
	internal class CountUtils
	{
		// Token: 0x060028AC RID: 10412 RVA: 0x00083D81 File Offset: 0x00081F81
		private CountUtils()
		{
		}

		// Token: 0x060028AD RID: 10413 RVA: 0x00083D8C File Offset: 0x00081F8C
		public static int CountMatchingCellsInRef(RefEval refEval, IMatchPredicate criteriaPredicate)
		{
			int num = 0;
			for (int i = refEval.FirstSheetIndex; i <= refEval.LastSheetIndex; i++)
			{
				ValueEval innerValueEval = refEval.GetInnerValueEval(i);
				if (criteriaPredicate.Matches(innerValueEval))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x060028AE RID: 10414 RVA: 0x00083DC8 File Offset: 0x00081FC8
		public static int CountArg(ValueEval eval, IMatchPredicate criteriaPredicate)
		{
			if (eval == null)
			{
				throw new ArgumentException("eval must not be null");
			}
			if (eval is ThreeDEval)
			{
				return CountUtils.CountMatchingCellsInArea((ThreeDEval)eval, criteriaPredicate);
			}
			if (eval is TwoDEval)
			{
				throw new ArgumentException("Count requires 3D Evals, 2D ones aren't supported");
			}
			if (eval is RefEval)
			{
				return CountUtils.CountMatchingCellsInRef((RefEval)eval, criteriaPredicate);
			}
			if (!criteriaPredicate.Matches(eval))
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x060028AF RID: 10415 RVA: 0x00083E2C File Offset: 0x0008202C
		public static int CountMatchingCellsInArea(ThreeDEval areaEval, IMatchPredicate criteriaPredicate)
		{
			int num = 0;
			for (int i = areaEval.FirstSheetIndex; i <= areaEval.LastSheetIndex; i++)
			{
				int height = areaEval.Height;
				int width = areaEval.Width;
				for (int j = 0; j < height; j++)
				{
					int k = 0;
					while (k < width)
					{
						ValueEval value = areaEval.GetValue(i, j, k);
						if (!(criteriaPredicate is I_MatchAreaPredicate))
						{
							goto IL_4E;
						}
						I_MatchAreaPredicate i_MatchAreaPredicate = (I_MatchAreaPredicate)criteriaPredicate;
						if (i_MatchAreaPredicate.Matches(areaEval, j, k))
						{
							goto IL_4E;
						}
						IL_5C:
						k++;
						continue;
						IL_4E:
						if (criteriaPredicate.Matches(value))
						{
							num++;
							goto IL_5C;
						}
						goto IL_5C;
					}
				}
			}
			return num;
		}
	}
}
