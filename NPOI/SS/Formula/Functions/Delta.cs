using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Util;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200009E RID: 158
	public class Delta : Fixed2ArgFunction, FreeRefFunction
	{
		// Token: 0x060003A8 RID: 936 RVA: 0x0000E364 File Offset: 0x0000C564
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg1, ValueEval arg2)
		{
			ValueEval singleValue;
			try
			{
				singleValue = OperandResolver.GetSingleValue(arg1, srcRowIndex, srcColumnIndex);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			string pText = OperandResolver.CoerceValueToString(singleValue);
			double num = OperandResolver.ParseDouble(pText);
			if (double.IsNaN(num))
			{
				return ErrorEval.VALUE_INVALID;
			}
			ValueEval singleValue2;
			try
			{
				singleValue2 = OperandResolver.GetSingleValue(arg2, srcRowIndex, srcColumnIndex);
			}
			catch (EvaluationException ex2)
			{
				return ex2.GetErrorEval();
			}
			string pText2 = OperandResolver.CoerceValueToString(singleValue2);
			double num2 = OperandResolver.ParseDouble(pText2);
			if (double.IsNaN(num2))
			{
				return ErrorEval.VALUE_INVALID;
			}
			int num3 = NumberComparer.Compare(num, num2);
			if (num3 != 0)
			{
				return Delta.ZERO;
			}
			return Delta.ONE;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0000E418 File Offset: 0x0000C618
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length == 2)
			{
				return this.Evaluate(ec.RowIndex, ec.ColumnIndex, args[0], args[1]);
			}
			return ErrorEval.VALUE_INVALID;
		}

		// Token: 0x0400030D RID: 781
		public static FreeRefFunction instance = new Delta();

		// Token: 0x0400030E RID: 782
		private static NumberEval ONE = new NumberEval(1.0);

		// Token: 0x0400030F RID: 783
		private static NumberEval ZERO = new NumberEval(0.0);
	}
}
