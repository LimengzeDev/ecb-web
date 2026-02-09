using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000C6 RID: 198
	public class WeekdayFunc : Function
	{
		// Token: 0x0600044C RID: 1100 RVA: 0x000110BB File Offset: 0x0000F2BB
		private WeekdayFunc()
		{
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x000110C4 File Offset: 0x0000F2C4
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			ValueEval result;
			try
			{
				if (args.Length < 1 || args.Length > 2)
				{
					result = ErrorEval.VALUE_INVALID;
				}
				else
				{
					ValueEval singleValue = OperandResolver.GetSingleValue(args[0], srcRowIndex, srcColumnIndex);
					double num = OperandResolver.CoerceValueToDouble(singleValue);
					if (!DateUtil.IsValidExcelDate(num))
					{
						result = ErrorEval.NUM_ERROR;
					}
					else
					{
						int dayOfWeek = (int)DateUtil.GetJavaCalendar(num, false).DayOfWeek;
						int num2 = 1;
						if (args.Length == 2)
						{
							ValueEval singleValue2 = OperandResolver.GetSingleValue(args[1], srcRowIndex, srcColumnIndex);
							if (singleValue2 == MissingArgEval.instance || singleValue2 == BlankEval.instance)
							{
								return ErrorEval.NUM_ERROR;
							}
							num2 = OperandResolver.CoerceValueToInt(singleValue2);
							if (num2 == 2)
							{
								num2 = 11;
							}
						}
						double value;
						if (num2 == 1)
						{
							value = (double)dayOfWeek;
						}
						else if (num2 == 3)
						{
							value = (double)((dayOfWeek + 6 - 1) % 7);
						}
						else
						{
							if (num2 < 11 || num2 > 17)
							{
								return ErrorEval.NUM_ERROR;
							}
							value = (double)((dayOfWeek + 6 - (num2 - 10)) % 7 + 1);
						}
						result = new NumberEval(value);
					}
				}
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x0400037C RID: 892
		public static Function instance = new WeekdayFunc();
	}
}
