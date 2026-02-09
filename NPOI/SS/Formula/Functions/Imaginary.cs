using System;
using System.Text.RegularExpressions;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000AB RID: 171
	public class Imaginary : Fixed1ArgFunction, FreeRefFunction
	{
		// Token: 0x060003E6 RID: 998 RVA: 0x0000F0D8 File Offset: 0x0000D2D8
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
			bool flag = match.Success && match.Groups[0].Length > 0;
			string value = "";
			if (!flag)
			{
				return ErrorEval.NUM_ERROR;
			}
			string value2 = match.Groups[5].Value;
			bool flag2 = value2.Equals("i") || value2.Equals("j");
			if (value2.Length == 0)
			{
				return new StringEval(Convert.ToString(0));
			}
			if (flag2)
			{
				string str = "";
				string value3 = match.Groups[Imaginary.GROUP3_IMAGINARY_SIGN].Value;
				if (value3.Length != 0 && !value3.Equals("+"))
				{
					str = value3;
				}
				string value4 = match.Groups[Imaginary.GROUP4_IMAGINARY_INTEGER_OR_DOUBLE].Value;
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

		// Token: 0x060003E7 RID: 999 RVA: 0x0000F224 File Offset: 0x0000D424
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length != 1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return this.Evaluate(ec.RowIndex, ec.ColumnIndex, args[0]);
		}

		// Token: 0x0400031F RID: 799
		public static FreeRefFunction instance = new Imaginary();

		// Token: 0x04000320 RID: 800
		public static string GROUP1_REAL_SIGN_REGEX = "([+-]?)";

		// Token: 0x04000321 RID: 801
		public static string GROUP2_REAL_INTEGER_OR_DOUBLE_REGEX = "([0-9]+\\.[0-9]+|[0-9]*)";

		// Token: 0x04000322 RID: 802
		public static string GROUP3_IMAGINARY_SIGN_REGEX = "([+-]?)";

		// Token: 0x04000323 RID: 803
		public static string GROUP4_IMAGINARY_INTEGER_OR_DOUBLE_REGEX = "([0-9]+\\.[0-9]+|[0-9]*)";

		// Token: 0x04000324 RID: 804
		public static string GROUP5_IMAGINARY_GROUP_REGEX = "([ij]?)";

		// Token: 0x04000325 RID: 805
		public static Regex COMPLEX_NUMBER_PATTERN = new Regex(string.Concat(new string[]
		{
			Imaginary.GROUP1_REAL_SIGN_REGEX,
			Imaginary.GROUP2_REAL_INTEGER_OR_DOUBLE_REGEX,
			Imaginary.GROUP3_IMAGINARY_SIGN_REGEX,
			Imaginary.GROUP4_IMAGINARY_INTEGER_OR_DOUBLE_REGEX,
			Imaginary.GROUP5_IMAGINARY_GROUP_REGEX
		}));

		// Token: 0x04000326 RID: 806
		public static int GROUP1_REAL_SIGN = 1;

		// Token: 0x04000327 RID: 807
		public static int GROUP2_IMAGINARY_INTEGER_OR_DOUBLE = 2;

		// Token: 0x04000328 RID: 808
		public static int GROUP3_IMAGINARY_SIGN = 3;

		// Token: 0x04000329 RID: 809
		public static int GROUP4_IMAGINARY_INTEGER_OR_DOUBLE = 4;
	}
}
