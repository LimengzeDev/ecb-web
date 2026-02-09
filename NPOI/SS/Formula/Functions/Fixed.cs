using System;
using System.Globalization;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000A8 RID: 168
	public class Fixed : Function1Arg, Function2Arg, Function3Arg, Function
	{
		// Token: 0x060003D9 RID: 985 RVA: 0x0000EE35 File Offset: 0x0000D035
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2)
		{
			return this.doFixed(arg0, arg1, arg2, srcRowIndex, srcColumnIndex);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0000EE44 File Offset: 0x0000D044
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			return this.doFixed(arg0, arg1, BoolEval.FALSE, srcRowIndex, srcColumnIndex);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0000EE56 File Offset: 0x0000D056
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			return this.doFixed(arg0, new NumberEval(2.0), BoolEval.FALSE, srcRowIndex, srcColumnIndex);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0000EE74 File Offset: 0x0000D074
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			switch (args.Length)
			{
			case 1:
				return this.doFixed(args[0], new NumberEval(2.0), BoolEval.FALSE, srcRowIndex, srcColumnIndex);
			case 2:
				return this.doFixed(args[0], args[1], BoolEval.FALSE, srcRowIndex, srcColumnIndex);
			case 3:
				return this.doFixed(args[0], args[1], args[2], srcRowIndex, srcColumnIndex);
			default:
				return ErrorEval.VALUE_INVALID;
			}
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0000EEE8 File Offset: 0x0000D0E8
		private ValueEval doFixed(ValueEval numberParam, ValueEval placesParam, ValueEval skipThousandsSeparatorParam, int srcRowIndex, int srcColumnIndex)
		{
			ValueEval result;
			try
			{
				ValueEval singleValue = OperandResolver.GetSingleValue(numberParam, srcRowIndex, srcColumnIndex);
				decimal num = (decimal)OperandResolver.CoerceValueToDouble(singleValue);
				ValueEval singleValue2 = OperandResolver.GetSingleValue(placesParam, srcRowIndex, srcColumnIndex);
				int num2 = OperandResolver.CoerceValueToInt(singleValue2);
				ValueEval singleValue3 = OperandResolver.GetSingleValue(skipThousandsSeparatorParam, srcRowIndex, srcColumnIndex);
				bool? flag = OperandResolver.CoerceValueToBoolean(singleValue3, false);
				if (num2 < 0)
				{
					num /= (decimal)Math.Pow(10.0, (double)(-(double)num2));
					num = Math.Round(num, 0);
					num *= (decimal)Math.Pow(10.0, (double)(-(double)num2));
				}
				else
				{
					num = Math.Round(num, num2);
				}
				string value = (flag != null && flag.Value) ? num.ToString((num2 > 0) ? ("F" + num2) : "F0") : num.ToString((num2 > 0) ? ("N" + num2) : "N0", CultureInfo.InvariantCulture);
				result = new StringEval(value);
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}
	}
}
