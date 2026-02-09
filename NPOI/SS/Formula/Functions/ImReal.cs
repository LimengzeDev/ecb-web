using System;
using System.Text.RegularExpressions;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000AC RID: 172
	public class ImReal : Fixed1ArgFunction, FreeRefFunction
	{
		// Token: 0x060003EA RID: 1002 RVA: 0x0000F2F0 File Offset: 0x0000D4F0
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval inumberVE)
		{
			ValueEval singleValue;
			try
			{
				singleValue = OperandResolver.GetSingleValue(inumberVE, srcRowIndex, srcColumnIndex);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			string input = OperandResolver.CoerceValueToString(singleValue);
			Match match = Imaginary.COMPLEX_NUMBER_PATTERN.Match(input);
			bool flag = match.Success && !string.IsNullOrEmpty(match.Groups[0].Value);
			string value = "";
			if (!flag)
			{
				return ErrorEval.NUM_ERROR;
			}
			string value2 = match.Groups[2].Value;
			bool flag2 = value2.Length != 0;
			if (value2.Length == 0)
			{
				return new StringEval(Convert.ToString(0));
			}
			if (flag2)
			{
				string str = "";
				string value3 = match.Groups[Imaginary.GROUP1_REAL_SIGN].Value;
				if (value3.Length != 0 && !value3.Equals("+"))
				{
					str = value3;
				}
				string value4 = match.Groups[Imaginary.GROUP2_IMAGINARY_INTEGER_OR_DOUBLE].Value;
				if (value4.Length != 0)
				{
					value = str + value4;
				}
				else
				{
					value = str + "1";
				}
			}
			return new StringEval(value);
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0000F430 File Offset: 0x0000D630
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length != 1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return this.Evaluate(ec.RowIndex, ec.ColumnIndex, args[0]);
		}

		// Token: 0x0400032A RID: 810
		public static FreeRefFunction instance = new ImReal();
	}
}
