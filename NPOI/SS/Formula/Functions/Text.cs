using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004BA RID: 1210
	public class Text : Fixed2ArgFunction
	{
		// Token: 0x06002A56 RID: 10838 RVA: 0x00089020 File Offset: 0x00087220
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			double value;
			string formatString;
			try
			{
				value = TextFunction.EvaluateDoubleArg(arg0, srcRowIndex, srcColumnIndex);
				formatString = TextFunction.EvaluateStringArg(arg1, srcRowIndex, srcColumnIndex);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			ValueEval result;
			try
			{
				string value2 = Text.Formatter.FormatRawCellContents(value, -1, formatString);
				result = new StringEval(value2);
			}
			catch (Exception)
			{
				result = ErrorEval.VALUE_INVALID;
			}
			return result;
		}

		// Token: 0x040013CB RID: 5067
		public static DataFormatter Formatter = new DataFormatter();
	}
}
