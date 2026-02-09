using System;
using NPOI.SS.Formula.Eval;
using NPOI.Util;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004A0 RID: 1184
	public class Sumproduct : Function
	{
		// Token: 0x06002A0A RID: 10762 RVA: 0x000881F0 File Offset: 0x000863F0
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
				if (valueEval is TwoDEval)
				{
					TwoDEval twoDEval = (TwoDEval)valueEval;
					if (twoDEval.IsRow && twoDEval.IsColumn)
					{
						return this.EvaluateSingleProduct(args);
					}
					return this.EvaluateAreaSumProduct(args);
				}
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			throw new RuntimeException("Invalid arg type for SUMPRODUCT: (" + valueEval.GetType().Name + ")");
		}

		// Token: 0x06002A0B RID: 10763 RVA: 0x000882AC File Offset: 0x000864AC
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

		// Token: 0x06002A0C RID: 10764 RVA: 0x000882E8 File Offset: 0x000864E8
		private static double GetScalarValue(ValueEval arg)
		{
			ValueEval valueEval;
			if (arg is RefEval)
			{
				RefEval refEval = (RefEval)arg;
				if (refEval.NumberOfSheets > 1)
				{
					throw new EvaluationException(ErrorEval.VALUE_INVALID);
				}
				valueEval = refEval.GetInnerValueEval(refEval.FirstSheetIndex);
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

		// Token: 0x06002A0D RID: 10765 RVA: 0x00088394 File Offset: 0x00086594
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

		// Token: 0x06002A0E RID: 10766 RVA: 0x0008849C File Offset: 0x0008669C
		private static void ThrowFirstError(TwoDEval areaEval)
		{
			int height = areaEval.Height;
			int width = areaEval.Width;
			for (int i = 0; i < height; i++)
			{
				for (int j = 0; j < width; j++)
				{
					ValueEval value = areaEval.GetValue(i, j);
					if (value is ErrorEval)
					{
						throw new EvaluationException((ErrorEval)value);
					}
				}
			}
		}

		// Token: 0x06002A0F RID: 10767 RVA: 0x000884F0 File Offset: 0x000866F0
		private static bool AreasAllSameSize(TwoDEval[] args, int height, int width)
		{
			foreach (TwoDEval twoDEval in args)
			{
				if (twoDEval.Height != height)
				{
					return false;
				}
				if (twoDEval.Width != width)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002A10 RID: 10768 RVA: 0x00088528 File Offset: 0x00086728
		private static double GetProductTerm(ValueEval ve, bool IsScalarProduct)
		{
			if (ve is BlankEval || ve == null)
			{
				if (IsScalarProduct)
				{
					throw new EvaluationException(ErrorEval.VALUE_INVALID);
				}
				return 0.0;
			}
			else
			{
				if (ve is ErrorEval)
				{
					throw new EvaluationException((ErrorEval)ve);
				}
				if (ve is StringEval)
				{
					if (IsScalarProduct)
					{
						throw new EvaluationException(ErrorEval.VALUE_INVALID);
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
					throw new RuntimeException("Unexpected value eval class (" + ve.GetType().Name + ")");
				}
			}
		}
	}
}
