using System;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.HSSF.Record.Formula.Functions;
using NPOI.SS.Formula;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.Record.Formula.Atp
{
	// Token: 0x020003F7 RID: 1015
	internal class YearFrac : FreeRefFunction
	{
		// Token: 0x06002474 RID: 9332 RVA: 0x0006D515 File Offset: 0x0006B715
		private YearFrac()
		{
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x0006D520 File Offset: 0x0006B720
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			int rowIndex = ec.RowIndex;
			int columnIndex = ec.ColumnIndex;
			double value;
			try
			{
				int basis;
				switch (args.Length)
				{
				case 2:
					basis = YearFrac.EvaluateIntArg(args[2], rowIndex, columnIndex);
					break;
				case 3:
					basis = YearFrac.EvaluateIntArg(args[2], rowIndex, columnIndex);
					break;
				default:
					return ErrorEval.VALUE_INVALID;
				}
				double pStartDateVal = YearFrac.EvaluateDateArg(args[0], rowIndex, columnIndex);
				double pEndDateVal = YearFrac.EvaluateDateArg(args[1], rowIndex, columnIndex);
				value = YearFracCalculator.Calculate(pStartDateVal, pEndDateVal, basis);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return new NumberEval(value);
		}

		// Token: 0x06002476 RID: 9334 RVA: 0x0006D5C4 File Offset: 0x0006B7C4
		private static double EvaluateDateArg(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg, srcCellRow, (int)((short)srcCellCol));
			if (!(singleValue is StringEval))
			{
				return OperandResolver.CoerceValueToDouble(singleValue);
			}
			string stringValue = ((StringEval)singleValue).StringValue;
			double num = OperandResolver.ParseDouble(stringValue);
			if (!double.IsNaN(num))
			{
				return num;
			}
			DateTime date = YearFrac.ParseDate(stringValue);
			return DateUtil.GetExcelDate(date, false);
		}

		// Token: 0x06002477 RID: 9335 RVA: 0x0006D618 File Offset: 0x0006B818
		private static DateTime ParseDate(string strVal)
		{
			string[] array = strVal.Split(new char[]
			{
				'/'
			});
			if (array.Length != 3)
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			string text = array[2];
			int num = text.IndexOf(' ');
			if (num > 0)
			{
				text = text.Substring(0, num);
			}
			int num2;
			int num3;
			int num4;
			try
			{
				num2 = int.Parse(array[0]);
				num3 = int.Parse(array[1]);
				num4 = int.Parse(text);
			}
			catch (FormatException)
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			if (num2 < 0 || num3 < 0 || num4 < 0 || (num2 > 12 && num3 > 12 && num4 > 12))
			{
				throw new EvaluationException(ErrorEval.VALUE_INVALID);
			}
			if (num2 >= 1900 && num2 < 9999)
			{
				return YearFrac.MakeDate(num2, num3, num4);
			}
			throw new InvalidCastException("Unable to determine date format for text '" + strVal + "'");
		}

		// Token: 0x06002478 RID: 9336 RVA: 0x0006D6FC File Offset: 0x0006B8FC
		private static DateTime MakeDate(int year, int month, int day)
		{
			return new DateTime(year, month - 1, day, 0, 0, 0, 0);
		}

		// Token: 0x06002479 RID: 9337 RVA: 0x0006D70C File Offset: 0x0006B90C
		private static int EvaluateIntArg(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg, srcCellRow, srcCellCol);
			return OperandResolver.CoerceValueToInt(singleValue);
		}

		// Token: 0x0400114E RID: 4430
		public static FreeRefFunction instance = new YearFrac();
	}
}
