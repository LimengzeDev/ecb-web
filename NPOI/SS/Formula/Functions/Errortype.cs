using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000A5 RID: 165
	public class Errortype : Fixed1ArgFunction
	{
		// Token: 0x060003C5 RID: 965 RVA: 0x0000EB10 File Offset: 0x0000CD10
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			ValueEval result;
			try
			{
				OperandResolver.GetSingleValue(arg0, srcRowIndex, srcColumnIndex);
				result = ErrorEval.NA;
			}
			catch (EvaluationException ex)
			{
				int num = this.TranslateErrorCodeToErrorTypeValue(ex.GetErrorEval().ErrorCode);
				result = new NumberEval((double)num);
			}
			return result;
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0000EB5C File Offset: 0x0000CD5C
		private int TranslateErrorCodeToErrorTypeValue(int errorCode)
		{
			if (errorCode <= 15)
			{
				if (errorCode == 0)
				{
					return 1;
				}
				if (errorCode == 7)
				{
					return 2;
				}
				if (errorCode == 15)
				{
					return 3;
				}
			}
			else if (errorCode <= 29)
			{
				if (errorCode == 23)
				{
					return 4;
				}
				if (errorCode == 29)
				{
					return 5;
				}
			}
			else
			{
				if (errorCode == 36)
				{
					return 6;
				}
				if (errorCode == 42)
				{
					return 7;
				}
			}
			throw new ArgumentException("Invalid error code (" + errorCode + ")");
		}
	}
}
