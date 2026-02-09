using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000301 RID: 769
	public class Choose : Function
	{
		// Token: 0x06001C55 RID: 7253 RVA: 0x00050AD0 File Offset: 0x0004ECD0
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

		// Token: 0x06001C56 RID: 7254 RVA: 0x00050B40 File Offset: 0x0004ED40
		public static int EvaluateFirstArg(ValueEval arg0, int srcRowIndex, int srcColumnIndex)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg0, srcRowIndex, srcColumnIndex);
			return OperandResolver.CoerceValueToInt(singleValue);
		}
	}
}
