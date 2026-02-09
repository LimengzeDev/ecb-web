using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200009C RID: 156
	public class Dec2Hex : Var1or2ArgFunction, FreeRefFunction
	{
		// Token: 0x060003A0 RID: 928 RVA: 0x0000E15C File Offset: 0x0000C35C
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval number, ValueEval places)
		{
			ValueEval singleValue;
			try
			{
				singleValue = OperandResolver.GetSingleValue(number, srcRowIndex, srcColumnIndex);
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
			if (num < (double)Dec2Hex.MinValue || num > (double)Dec2Hex.MaxValue)
			{
				return ErrorEval.NUM_ERROR;
			}
			int num2 = 0;
			if (num < 0.0)
			{
				num2 = Dec2Hex.DEFAULT_PLACES_VALUE;
			}
			else if (places != null)
			{
				ValueEval singleValue2;
				try
				{
					singleValue2 = OperandResolver.GetSingleValue(places, srcRowIndex, srcColumnIndex);
				}
				catch (EvaluationException ex2)
				{
					return ex2.GetErrorEval();
				}
				string pText2 = OperandResolver.CoerceValueToString(singleValue2);
				double num3 = OperandResolver.ParseDouble(pText2);
				if (double.IsNaN(num3))
				{
					return ErrorEval.VALUE_INVALID;
				}
				num2 = (int)num3;
				if (num2 < 0)
				{
					return ErrorEval.NUM_ERROR;
				}
			}
			string text;
			if (num2 != 0)
			{
				text = string.Format("{0:X" + num2 + "}", (int)num);
			}
			else
			{
				text = string.Format("{0:X}", (int)num);
			}
			if (num < 0.0)
			{
				text = "FF" + text.Substring(2);
			}
			return new StringEval(text.ToUpper());
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0000E2B0 File Offset: 0x0000C4B0
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			return this.Evaluate(srcRowIndex, srcColumnIndex, arg0, null);
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0000E2BC File Offset: 0x0000C4BC
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length == 1)
			{
				return this.Evaluate(ec.RowIndex, ec.ColumnIndex, args[0]);
			}
			if (args.Length == 2)
			{
				return this.Evaluate(ec.RowIndex, ec.ColumnIndex, args[0], args[1]);
			}
			return ErrorEval.VALUE_INVALID;
		}

		// Token: 0x04000309 RID: 777
		public static FreeRefFunction instance = new Dec2Hex();

		// Token: 0x0400030A RID: 778
		private static long MinValue = -549755813888L;

		// Token: 0x0400030B RID: 779
		private static long MaxValue = 549755813887L;

		// Token: 0x0400030C RID: 780
		private static int DEFAULT_PLACES_VALUE = 10;
	}
}
