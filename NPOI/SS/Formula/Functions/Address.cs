using System;
using System.Text;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Util;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200040C RID: 1036
	public class Address : Function
	{
		// Token: 0x06002815 RID: 10261 RVA: 0x00082478 File Offset: 0x00080678
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			if (args.Length < 2 || args.Length > 5)
			{
				return ErrorEval.VALUE_INVALID;
			}
			ValueEval result;
			try
			{
				int num = (int)NumericFunction.SingleOperandEvaluate(args[0], srcRowIndex, srcColumnIndex);
				int num2 = (int)NumericFunction.SingleOperandEvaluate(args[1], srcRowIndex, srcColumnIndex);
				int num3;
				if (args.Length > 2 && args[2] != MissingArgEval.instance)
				{
					num3 = (int)NumericFunction.SingleOperandEvaluate(args[2], srcRowIndex, srcColumnIndex);
				}
				else
				{
					num3 = 1;
				}
				bool pAbsRow;
				bool pAbsCol;
				switch (num3)
				{
				case 1:
					pAbsRow = true;
					pAbsCol = true;
					break;
				case 2:
					pAbsRow = true;
					pAbsCol = false;
					break;
				case 3:
					pAbsRow = false;
					pAbsCol = true;
					break;
				case 4:
					pAbsRow = false;
					pAbsCol = false;
					break;
				default:
					throw new EvaluationException(ErrorEval.VALUE_INVALID);
				}
				if (args.Length > 3)
				{
					ValueEval singleValue = OperandResolver.GetSingleValue(args[3], srcRowIndex, srcColumnIndex);
					if (singleValue != MissingArgEval.instance)
					{
						bool value = OperandResolver.CoerceValueToBoolean(singleValue, false).Value;
					}
				}
				string text;
				if (args.Length == 5)
				{
					ValueEval singleValue2 = OperandResolver.GetSingleValue(args[4], srcRowIndex, srcColumnIndex);
					text = ((singleValue2 == MissingArgEval.instance) ? null : OperandResolver.CoerceValueToString(singleValue2));
				}
				else
				{
					text = null;
				}
				CellReference cellReference = new CellReference(num - 1, num2 - 1, pAbsRow, pAbsCol);
				StringBuilder stringBuilder = new StringBuilder(32);
				if (text != null)
				{
					SheetNameFormatter.AppendFormat(stringBuilder, text);
					stringBuilder.Append('!');
				}
				stringBuilder.Append(cellReference.FormatAsString());
				result = new StringEval(stringBuilder.ToString());
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x04001341 RID: 4929
		public const int REF_ABSOLUTE = 1;

		// Token: 0x04001342 RID: 4930
		public const int REF_ROW_ABSOLUTE_COLUMN_RELATIVE = 2;

		// Token: 0x04001343 RID: 4931
		public const int REF_ROW_RELATIVE_RELATIVE_ABSOLUTE = 3;

		// Token: 0x04001344 RID: 4932
		public const int REF_RELATIVE = 4;
	}
}
