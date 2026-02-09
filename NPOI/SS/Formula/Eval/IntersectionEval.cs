using System;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003E2 RID: 994
	public class IntersectionEval : Fixed2ArgFunction
	{
		// Token: 0x06002733 RID: 10035 RVA: 0x0007EA11 File Offset: 0x0007CC11
		private IntersectionEval()
		{
		}

		// Token: 0x06002734 RID: 10036 RVA: 0x0007EA1C File Offset: 0x0007CC1C
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			ValueEval result;
			try
			{
				AreaEval aeA = this.EvaluateRef(arg0);
				AreaEval aeB = this.EvaluateRef(arg1);
				AreaEval areaEval = IntersectionEval.ResolveRange(aeA, aeB);
				if (areaEval == null)
				{
					result = ErrorEval.NULL_INTERSECTION;
				}
				else
				{
					result = areaEval;
				}
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x06002735 RID: 10037 RVA: 0x0007EA70 File Offset: 0x0007CC70
		private static AreaEval ResolveRange(AreaEval aeA, AreaEval aeB)
		{
			int firstRow = aeA.FirstRow;
			int firstColumn = aeA.FirstColumn;
			int lastColumn = aeB.LastColumn;
			if (firstColumn > lastColumn)
			{
				return null;
			}
			int firstColumn2 = aeB.FirstColumn;
			if (firstColumn2 > aeA.LastColumn)
			{
				return null;
			}
			int lastRow = aeB.LastRow;
			if (firstRow > lastRow)
			{
				return null;
			}
			int firstRow2 = aeB.FirstRow;
			int lastRow2 = aeA.LastRow;
			if (firstRow2 > lastRow2)
			{
				return null;
			}
			int num = Math.Max(firstRow, firstRow2);
			int num2 = Math.Min(lastRow2, lastRow);
			int num3 = Math.Max(firstColumn, firstColumn2);
			int num4 = Math.Min(aeA.LastColumn, lastColumn);
			return aeA.Offset(num - firstRow, num2 - firstRow, num3 - firstColumn, num4 - firstColumn);
		}

		// Token: 0x06002736 RID: 10038 RVA: 0x0007EB14 File Offset: 0x0007CD14
		private AreaEval EvaluateRef(ValueEval arg)
		{
			if (arg is AreaEval)
			{
				return (AreaEval)arg;
			}
			if (arg is RefEval)
			{
				return ((RefEval)arg).Offset(0, 0, 0, 0);
			}
			if (arg is ErrorEval)
			{
				throw new EvaluationException((ErrorEval)arg);
			}
			throw new ArgumentException("Unexpected ref arg class (" + arg.GetType().Name + ")");
		}

		// Token: 0x040012F4 RID: 4852
		public static Function instance = new IntersectionEval();
	}
}
