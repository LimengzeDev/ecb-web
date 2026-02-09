using System;
using NPOI.HSSF.Record.Formula.Functions;

namespace NPOI.HSSF.Record.Formula.Eval
{
	// Token: 0x0200008B RID: 139
	public class RangeEval : Fixed2ArgFunction
	{
		// Token: 0x06000412 RID: 1042 RVA: 0x0000A043 File Offset: 0x00008243
		private RangeEval()
		{
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0000A04C File Offset: 0x0000824C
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

		// Token: 0x06000414 RID: 1044 RVA: 0x0000A090 File Offset: 0x00008290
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

		// Token: 0x06000415 RID: 1045 RVA: 0x0000A100 File Offset: 0x00008300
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

		// Token: 0x040001D2 RID: 466
		public static Function instance = new RangeEval();
	}
}
