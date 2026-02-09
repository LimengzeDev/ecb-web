using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000094 RID: 148
	public class Code : Fixed1ArgFunction
	{
		// Token: 0x06000386 RID: 902 RVA: 0x0000DB4C File Offset: 0x0000BD4C
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval textArg)
		{
			ValueEval singleValue;
			try
			{
				singleValue = OperandResolver.GetSingleValue(textArg, srcRowIndex, srcColumnIndex);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			string text = OperandResolver.CoerceValueToString(singleValue);
			if (text.Length == 0)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return new StringEval(((int)text[0]).ToString());
		}
	}
}
