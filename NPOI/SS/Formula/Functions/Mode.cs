using System;
using System.Collections;
using NPOI.SS.Formula.Eval;
using NPOI.Util;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000472 RID: 1138
	public class Mode : Function
	{
		// Token: 0x0600297C RID: 10620 RVA: 0x00086AC8 File Offset: 0x00084CC8
		public static double Evaluate(double[] v)
		{
			if (v.Length < 2)
			{
				throw new EvaluationException(ErrorEval.NA);
			}
			int[] array = new int[v.Length];
			Arrays.Fill<int>(array, 1);
			int i = 0;
			int num = v.Length;
			while (i < num)
			{
				int j = i + 1;
				int num2 = v.Length;
				while (j < num2)
				{
					if (v[i] == v[j])
					{
						array[i]++;
					}
					j++;
				}
				i++;
			}
			double result = 0.0;
			int num3 = 0;
			int k = 0;
			int num4 = array.Length;
			while (k < num4)
			{
				if (array[k] > num3)
				{
					result = v[k];
					num3 = array[k];
				}
				k++;
			}
			if (num3 > 1)
			{
				return result;
			}
			throw new EvaluationException(ErrorEval.NA);
		}

		// Token: 0x0600297D RID: 10621 RVA: 0x00086B80 File Offset: 0x00084D80
		public ValueEval Evaluate(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			double value;
			try
			{
				IList list = new ArrayList();
				for (int i = 0; i < args.Length; i++)
				{
					Mode.CollectValues(args[i], list);
				}
				double[] array = new double[list.Count];
				for (int j = 0; j < array.Length; j++)
				{
					array[j] = (double)list[j];
				}
				value = Mode.Evaluate(array);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(value);
		}

		// Token: 0x0600297E RID: 10622 RVA: 0x00086C08 File Offset: 0x00084E08
		private static void CollectValues(ValueEval arg, IList temp)
		{
			if (arg is TwoDEval)
			{
				TwoDEval twoDEval = (TwoDEval)arg;
				int width = twoDEval.Width;
				int height = twoDEval.Height;
				for (int i = 0; i < height; i++)
				{
					for (int j = 0; j < width; j++)
					{
						ValueEval value = twoDEval.GetValue(i, j);
						Mode.CollectValue(value, temp, false);
					}
				}
				return;
			}
			if (arg is RefEval)
			{
				RefEval refEval = (RefEval)arg;
				for (int k = refEval.FirstSheetIndex; k <= refEval.LastSheetIndex; k++)
				{
					Mode.CollectValue(refEval.GetInnerValueEval(k), temp, true);
				}
				return;
			}
			Mode.CollectValue(arg, temp, true);
		}

		// Token: 0x0600297F RID: 10623 RVA: 0x00086CA8 File Offset: 0x00084EA8
		private static void CollectValue(ValueEval arg, IList temp, bool mustBeNumber)
		{
			if (arg is ErrorEval)
			{
				throw new EvaluationException((ErrorEval)arg);
			}
			if (arg == BlankEval.instance || arg is BoolEval || arg is StringEval)
			{
				if (mustBeNumber)
				{
					throw EvaluationException.InvalidValue();
				}
				return;
			}
			else
			{
				if (arg is NumberEval)
				{
					temp.Add(((NumberEval)arg).NumberValue);
					return;
				}
				throw new InvalidOperationException("Unexpected value type (" + arg.GetType().Name + ")");
			}
		}
	}
}
