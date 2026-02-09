using System;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula.Eval
{
	// Token: 0x020003EA RID: 1002
	public class RangeEval : Fixed2ArgFunction
	{
		// Token: 0x06002756 RID: 10070 RVA: 0x0007F188 File Offset: 0x0007D388
		private RangeEval()
		{
		}

		// Token: 0x06002757 RID: 10071 RVA: 0x0007F190 File Offset: 0x0007D390
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			ValueEval result;
			try
			{
				AreaEval aeA = RangeEval.EvaluateRef(arg0);
				AreaEval aeB = RangeEval.EvaluateRef(arg1);
				result = RangeEval.ResolveRange(aeA, aeB);
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x06002758 RID: 10072 RVA: 0x0007F1D4 File Offset: 0x0007D3D4
		private static AreaEval ResolveRange(AreaEval aeA, AreaEval aeB)
		{
			int firstRow = aeA.FirstRow;
			int firstColumn = aeA.FirstColumn;
			int num = Math.Min(firstRow, aeB.FirstRow);
			int num2 = Math.Max(aeA.LastRow, aeB.LastRow);
			int num3 = Math.Min(firstColumn, aeB.FirstColumn);
			int num4 = Math.Max(aeA.LastColumn, aeB.LastColumn);
			return aeA.Offset(num - firstRow, num2 - firstRow, num3 - firstColumn, num4 - firstColumn);
		}

		// Token: 0x06002759 RID: 10073 RVA: 0x0007F244 File Offset: 0x0007D444
		private static AreaEval EvaluateRef(ValueEval arg)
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

		// Token: 0x040012FF RID: 4863
		public static Function instance = new RangeEval();
	}
}
