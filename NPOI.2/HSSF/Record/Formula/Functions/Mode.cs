using System;
using System.Collections;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.Util;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020000C6 RID: 198
	public class Mode : Function
	{
		// Token: 0x0600068C RID: 1676 RVA: 0x0000ED88 File Offset: 0x0000CF88
		public static double Evaluate(double[] v)
		{
			if (v.Length < 2)
			{
				throw new EvaluationException(ErrorEval.NA);
			}
			int[] array = new int[v.Length];
			Arrays.Fill(array, 1);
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

		// Token: 0x0600068D RID: 1677 RVA: 0x0000EE40 File Offset: 0x0000D040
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

		// Token: 0x0600068E RID: 1678 RVA: 0x0000EEC8 File Offset: 0x0000D0C8
		private static void CollectValues(ValueEval arg, IList temp)
		{
			if (arg is AreaEval)
			{
				AreaEval areaEval = (AreaEval)arg;
				int width = areaEval.Width;
				int height = areaEval.Height;
				for (int i = 0; i < height; i++)
				{
					for (int j = 0; j < width; j++)
					{
						ValueEval relativeValue = areaEval.GetRelativeValue(i, j);
						Mode.CollectValue(relativeValue, temp, false);
					}
				}
				return;
			}
			if (arg is RefEval)
			{
				RefEval refEval = (RefEval)arg;
				Mode.CollectValue(refEval.InnerValueEval, temp, true);
				return;
			}
			Mode.CollectValue(arg, temp, true);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x0000EF4C File Offset: 0x0000D14C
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
