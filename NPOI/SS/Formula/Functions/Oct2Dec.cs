using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000BA RID: 186
	public class Oct2Dec : Fixed1ArgFunction, FreeRefFunction
	{
		// Token: 0x0600041B RID: 1051 RVA: 0x0001012C File Offset: 0x0000E32C
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval numberVE)
		{
			string value = OperandResolver.CoerceValueToString(numberVE);
			ValueEval result;
			try
			{
				result = new NumberEval(BaseNumberUtils.ConvertToDecimal(value, Oct2Dec.OCTAL_BASE, Oct2Dec.MAX_NUMBER_OF_PLACES));
			}
			catch (ArgumentException)
			{
				result = ErrorEval.NUM_ERROR;
			}
			return result;
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00010174 File Offset: 0x0000E374
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length != 1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return this.Evaluate(ec.RowIndex, ec.ColumnIndex, args[0]);
		}

		// Token: 0x04000364 RID: 868
		public static FreeRefFunction instance = new Oct2Dec();

		// Token: 0x04000365 RID: 869
		private static int MAX_NUMBER_OF_PLACES = 10;

		// Token: 0x04000366 RID: 870
		private static int OCTAL_BASE = 8;
	}
}
