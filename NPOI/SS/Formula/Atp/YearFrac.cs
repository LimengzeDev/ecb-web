using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Atp
{
	// Token: 0x020003C7 RID: 967
	internal class YearFrac : FreeRefFunction
	{
		// Token: 0x06002697 RID: 9879 RVA: 0x0007BB0C File Offset: 0x00079D0C
		private YearFrac()
		{
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x0007BB14 File Offset: 0x00079D14
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			int rowIndex = ec.RowIndex;
			int columnIndex = ec.ColumnIndex;
			double value;
			try
			{
				int basis = 0;
				switch (args.Length)
				{
				case 2:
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

		// Token: 0x06002699 RID: 9881 RVA: 0x0007BBAC File Offset: 0x00079DAC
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
			DateTime date = DateParser.ParseDate(stringValue);
			return DateUtil.GetExcelDate(date, false);
		}

		// Token: 0x0600269A RID: 9882 RVA: 0x0007BC00 File Offset: 0x00079E00
		private static int EvaluateIntArg(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg, srcCellRow, srcCellCol);
			return OperandResolver.CoerceValueToInt(singleValue);
		}

		// Token: 0x040012A9 RID: 4777
		public static FreeRefFunction instance = new YearFrac();
	}
}
