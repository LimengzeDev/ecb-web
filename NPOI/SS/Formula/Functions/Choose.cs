using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200042B RID: 1067
	public class Choose : Function
	{
		// Token: 0x0600285F RID: 10335 RVA: 0x00082F30 File Offset: 0x00081130
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			if (args.Length < 2)
			{
				return ErrorEval.VALUE_INVALID;
			}
			ValueEval result;
			try
			{
				int num = Choose.EvaluateFirstArg(args[0], srcRowIndex, srcColumnIndex);
				if (num < 1 || num >= args.Length)
				{
					result = ErrorEval.VALUE_INVALID;
				}
				else
				{
					ValueEval singleValue = OperandResolver.GetSingleValue(args[num], srcRowIndex, srcColumnIndex);
					if (singleValue == MissingArgEval.instance)
					{
						result = BlankEval.instance;
					}
					else
					{
						result = singleValue;
					}
				}
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x06002860 RID: 10336 RVA: 0x00082FA0 File Offset: 0x000811A0
		public static int EvaluateFirstArg(ValueEval arg0, int srcRowIndex, int srcColumnIndex)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg0, srcRowIndex, srcColumnIndex);
			return OperandResolver.CoerceValueToInt(singleValue);
		}
	}
}
