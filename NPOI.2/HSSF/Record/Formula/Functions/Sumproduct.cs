using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000357 RID: 855
	public class Sumproduct : Function
	{
		// Token: 0x06001FF6 RID: 8182 RVA: 0x0005CA80 File Offset: 0x0005AC80
		public ValueEval Evaluate(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			int num = args.Length;
			if (num < 1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			ValueEval valueEval = args[0];
			try
			{
				if (valueEval is NumericValueEval)
				{
					return this.EvaluateSingleProduct(args);
				}
				if (valueEval is RefEval)
				{
					return this.EvaluateSingleProduct(args);
				}
				if (valueEval is AreaEval)
				{
					AreaEval areaEval = (AreaEval)valueEval;
					if (areaEval.IsRow && areaEval.IsColumn)
					{
						return this.EvaluateSingleProduct(args);
					}
					return this.EvaluateAreaSumProduct(args);
				}
			}
			catch (Sumproduct.EvalEx evalEx)
			{
				return evalEx.GetError();
			}
			throw new Exception("Invalid arg type for SUMPRODUCT: (" + valueEval.GetType().Name + ")");
		}

		// Token: 0x06001FF7 RID: 8183 RVA: 0x0005CB3C File Offset: 0x0005AD3C
		private ValueEval EvaluateSingleProduct(ValueEval[] evalArgs)
		{
			int num = evalArgs.Length;
			double num2 = 1.0;
			for (int i = 0; i < num; i++)
			{
				double scalarValue = Sumproduct.GetScalarValue(evalArgs[i]);
				num2 *= scalarValue;
			}
			return new NumberEval(num2);
		}

		// Token: 0x06001FF8 RID: 8184 RVA: 0x0005CB78 File Offset: 0x0005AD78
		private static double GetScalarValue(ValueEval arg)
		{
			ValueEval valueEval;
			if (arg is RefEval)
			{
				RefEval refEval = (RefEval)arg;
				valueEval = refEval.InnerValueEval;
			}
			else
			{
				valueEval = arg;
			}
			if (valueEval == null)
			{
				throw new ArgumentException("parameter may not be null");
			}
			if (valueEval is AreaEval)
			{
				AreaEval areaEval = (AreaEval)valueEval;
				if (!areaEval.IsColumn || !areaEval.IsRow)
				{
					throw new EvaluationException(ErrorEval.VALUE_INVALID);
				}
				valueEval = areaEval.GetRelativeValue(0, 0);
			}
			if (valueEval == null)
			{
				throw new ArgumentException("Unexpected value eval class (" + valueEval.GetType().Name + ")");
			}
			return Sumproduct.GetProductTerm(valueEval, true);
		}

		// Token: 0x06001FF9 RID: 8185 RVA: 0x0005CC0C File Offset: 0x0005AE0C
		private ValueEval EvaluateAreaSumProduct(ValueEval[] evalArgs)
		{
			int num = evalArgs.Length;
			AreaEval[] array = new AreaEval[num];
			try
			{
				Array.Copy(evalArgs, 0, array, 0, num);
			}
			catch (Exception)
			{
				return ErrorEval.VALUE_INVALID;
			}
			AreaEval areaEval = array[0];
			int num2 = areaEval.LastRow - areaEval.FirstRow + 1;
			int num3 = areaEval.LastColumn - areaEval.FirstColumn + 1;
			if (!Sumproduct.AreasAllSameSize(array, num2, num3))
			{
				for (int i = 1; i < array.Length; i++)
				{
					Sumproduct.ThrowFirstError(array[i]);
				}
				return ErrorEval.VALUE_INVALID;
			}
			double num4 = 0.0;
			for (int j = 0; j < num2; j++)
			{
				for (int k = 0; k < num3; k++)
				{
					double num5 = 1.0;
					for (int l = 0; l < num; l++)
					{
						double productTerm = Sumproduct.GetProductTerm(array[l].GetRelativeValue(j, k), false);
						num5 *= productTerm;
					}
					num4 += num5;
				}
			}
			return new NumberEval(num4);
		}

		// Token: 0x06001FFA RID: 8186 RVA: 0x0005CD14 File Offset: 0x0005AF14
		private static void ThrowFirstError(AreaEval areaEval)
		{
			int height = areaEval.Height;
			int width = areaEval.Width;
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < width; j++)
				{
					ValueEval relativeValue = areaEval.GetRelativeValue(i, j);
					if (relativeValue is ErrorEval)
					{
						throw new EvaluationException((ErrorEval)relativeValue);
					}
				}
			}
		}

		// Token: 0x06001FFB RID: 8187 RVA: 0x0005CD68 File Offset: 0x0005AF68
		private static bool AreasAllSameSize(AreaEval[] args, int height, int width)
		{
			foreach (AreaEval areaEval in args)
			{
				if (areaEval.Height != height)
				{
					return false;
				}
				if (areaEval.Width != width)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x0005CDA0 File Offset: 0x0005AFA0
		private static double GetProductTerm(ValueEval ve, bool IsScalarProduct)
		{
			if (ve is BlankEval || ve == null)
			{
				if (IsScalarProduct)
				{
					throw new Sumproduct.EvalEx(ErrorEval.VALUE_INVALID);
				}
				return 0.0;
			}
			else
			{
				if (ve is ErrorEval)
				{
					throw new Sumproduct.EvalEx((ErrorEval)ve);
				}
				if (ve is StringEval)
				{
					if (IsScalarProduct)
					{
						throw new Sumproduct.EvalEx(ErrorEval.VALUE_INVALID);
					}
					return 0.0;
				}
				else
				{
					if (ve is NumericValueEval)
					{
						NumericValueEval numericValueEval = (NumericValueEval)ve;
						return numericValueEval.NumberValue;
					}
					throw new Exception("Unexpected value eval class (" + ve.GetType().Name + ")");
				}
			}
		}

		// Token: 0x02000358 RID: 856
		private class EvalEx : Exception
		{
			// Token: 0x06001FFE RID: 8190 RVA: 0x0005CE41 File Offset: 0x0005B041
			public EvalEx(ErrorEval error)
			{
				this._error = error;
			}

			// Token: 0x06001FFF RID: 8191 RVA: 0x0005CE50 File Offset: 0x0005B050
			public ErrorEval GetError()
			{
				return this._error;
			}

			// Token: 0x04000F7B RID: 3963
			private ErrorEval _error;
		}
	}
}
