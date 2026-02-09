using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200009B RID: 155
	public class Dec2Bin : Var1or2ArgFunction, FreeRefFunction
	{
		// Token: 0x0600039B RID: 923 RVA: 0x0000DF9C File Offset: 0x0000C19C
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval numberVE, ValueEval placesVE)
		{
			ValueEval singleValue;
			try
			{
				singleValue = OperandResolver.GetSingleValue(numberVE, srcRowIndex, srcColumnIndex);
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
			if (num < (double)Dec2Bin.MinValue || num > (double)Dec2Bin.MaxValue)
			{
				return ErrorEval.NUM_ERROR;
			}
			int num2;
			if (num < 0.0 || placesVE == null)
			{
				num2 = Dec2Bin.DEFAULT_PLACES_VALUE;
			}
			else
			{
				ValueEval singleValue2;
				try
				{
					singleValue2 = OperandResolver.GetSingleValue(placesVE, srcRowIndex, srcColumnIndex);
				}
				catch (EvaluationException ex2)
				{
					return ex2.GetErrorEval();
				}
				string pText2 = OperandResolver.CoerceValueToString(singleValue2);
				double d = OperandResolver.ParseDouble(pText2);
				if (double.IsNaN(d))
				{
					return ErrorEval.VALUE_INVALID;
				}
				num2 = (int)Math.Floor(d);
				if (num2 < 0 || num2 == 0)
				{
					return ErrorEval.NUM_ERROR;
				}
			}
			string text = Convert.ToString((int)Math.Floor(num), 2);
			if (text.Length > Dec2Bin.DEFAULT_PLACES_VALUE)
			{
				text = text.Substring(text.Length - Dec2Bin.DEFAULT_PLACES_VALUE);
			}
			if (text.Length > num2)
			{
				return ErrorEval.NUM_ERROR;
			}
			return new StringEval(text);
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0000E0D0 File Offset: 0x0000C2D0
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval numberVE)
		{
			return this.Evaluate(srcRowIndex, srcColumnIndex, numberVE, null);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0000E0DC File Offset: 0x0000C2DC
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

		// Token: 0x04000305 RID: 773
		public static FreeRefFunction instance = new Dec2Bin();

		// Token: 0x04000306 RID: 774
		private static long MinValue = -512L;

		// Token: 0x04000307 RID: 775
		private static long MaxValue = 511L;

		// Token: 0x04000308 RID: 776
		private static int DEFAULT_PLACES_VALUE = 10;
	}
}
