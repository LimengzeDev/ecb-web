using System;
using System.Text;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000098 RID: 152
	public class Complex : Var2or3ArgFunction, FreeRefFunction
	{
		// Token: 0x0600038E RID: 910 RVA: 0x0000DC05 File Offset: 0x0000BE05
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval real_num, ValueEval i_num)
		{
			return this.Evaluate(srcRowIndex, srcColumnIndex, real_num, i_num, new StringEval(Complex.DEFAULT_SUFFIX));
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000DC1C File Offset: 0x0000BE1C
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval real_num, ValueEval i_num, ValueEval suffix)
		{
			ValueEval singleValue;
			try
			{
				singleValue = OperandResolver.GetSingleValue(real_num, srcRowIndex, srcColumnIndex);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			double num = 0.0;
			try
			{
				num = OperandResolver.CoerceValueToDouble(singleValue);
			}
			catch (EvaluationException)
			{
				return ErrorEval.VALUE_INVALID;
			}
			ValueEval singleValue2;
			try
			{
				singleValue2 = OperandResolver.GetSingleValue(i_num, srcRowIndex, srcColumnIndex);
			}
			catch (EvaluationException ex2)
			{
				return ex2.GetErrorEval();
			}
			double num2 = 0.0;
			try
			{
				num2 = OperandResolver.CoerceValueToDouble(singleValue2);
			}
			catch (EvaluationException)
			{
				return ErrorEval.VALUE_INVALID;
			}
			string text = OperandResolver.CoerceValueToString(suffix);
			if (text.Length == 0)
			{
				text = Complex.DEFAULT_SUFFIX;
			}
			if (text.Equals(Complex.DEFAULT_SUFFIX.ToUpper()) || text.Equals(Complex.SUPPORTED_SUFFIX.ToUpper()))
			{
				return ErrorEval.VALUE_INVALID;
			}
			if (!text.Equals(Complex.DEFAULT_SUFFIX) && !text.Equals(Complex.SUPPORTED_SUFFIX))
			{
				return ErrorEval.VALUE_INVALID;
			}
			StringBuilder stringBuilder = new StringBuilder("");
			if (num != 0.0)
			{
				if (this.isDoubleAnInt(num))
				{
					stringBuilder.Append((int)num);
				}
				else
				{
					stringBuilder.Append(num);
				}
			}
			if (num2 != 0.0)
			{
				if (stringBuilder.Length != 0 && num2 > 0.0)
				{
					stringBuilder.Append("+");
				}
				if (num2 != 1.0 && num2 != -1.0)
				{
					if (this.isDoubleAnInt(num2))
					{
						stringBuilder.Append((int)num2);
					}
					else
					{
						stringBuilder.Append(num2);
					}
				}
				stringBuilder.Append(text);
			}
			return new StringEval(stringBuilder.ToString());
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000DDF8 File Offset: 0x0000BFF8
		private bool isDoubleAnInt(double number)
		{
			return number == Math.Floor(number) && !double.IsInfinity(number);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0000DE10 File Offset: 0x0000C010
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length == 2)
			{
				return this.Evaluate(ec.RowIndex, ec.ColumnIndex, args[0], args[1]);
			}
			if (args.Length == 3)
			{
				return this.Evaluate(ec.RowIndex, ec.ColumnIndex, args[0], args[1], args[2]);
			}
			return ErrorEval.VALUE_INVALID;
		}

		// Token: 0x04000301 RID: 769
		public static FreeRefFunction Instance = new Complex();

		// Token: 0x04000302 RID: 770
		public static string DEFAULT_SUFFIX = "i";

		// Token: 0x04000303 RID: 771
		public static string SUPPORTED_SUFFIX = "j";
	}
}
