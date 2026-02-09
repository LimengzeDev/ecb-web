using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000219 RID: 537
	public class If : Var2or3ArgFunction
	{
		// Token: 0x0600132D RID: 4909 RVA: 0x00031DFC File Offset: 0x0002FFFC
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

		// Token: 0x0600132E RID: 4910 RVA: 0x00031E4C File Offset: 0x0003004C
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

		// Token: 0x0600132F RID: 4911 RVA: 0x00031EA8 File Offset: 0x000300A8
		public static bool EvaluateFirstArg(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg, srcCellRow, srcCellCol);
			bool? flag = OperandResolver.CoerceValueToBoolean(singleValue, false);
			return flag != null && flag.Value;
		}
	}
}
