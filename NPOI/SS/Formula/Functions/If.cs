using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000451 RID: 1105
	public class If : Var2or3ArgFunction
	{
		// Token: 0x060028EA RID: 10474 RVA: 0x000848FC File Offset: 0x00082AFC
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1)
		{
			bool flag;
			try
			{
				flag = If.EvaluateFirstArg(arg0, srcRowIndex, srcColumnIndex);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			if (!flag)
			{
				return BoolEval.FALSE;
			}
			if (arg1 == MissingArgEval.instance)
			{
				return BlankEval.instance;
			}
			return arg1;
		}

		// Token: 0x060028EB RID: 10475 RVA: 0x0008494C File Offset: 0x00082B4C
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2)
		{
			bool flag;
			try
			{
				flag = If.EvaluateFirstArg(arg0, srcRowIndex, srcColumnIndex);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			if (flag)
			{
				if (arg1 == MissingArgEval.instance)
				{
					return BlankEval.instance;
				}
				return arg1;
			}
			else
			{
				if (arg2 == MissingArgEval.instance)
				{
					return BlankEval.instance;
				}
				return arg2;
			}
			ValueEval result;
			return result;
		}

		// Token: 0x060028EC RID: 10476 RVA: 0x000849A8 File Offset: 0x00082BA8
		public static bool EvaluateFirstArg(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg, srcCellRow, srcCellCol);
			bool? flag = OperandResolver.CoerceValueToBoolean(singleValue, false);
			return flag != null && flag.Value;
		}
	}
}
