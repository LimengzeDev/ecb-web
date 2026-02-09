using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000A9 RID: 169
	public class Hex2Dec : Fixed1ArgFunction, FreeRefFunction
	{
		// Token: 0x060003DF RID: 991 RVA: 0x0000F018 File Offset: 0x0000D218
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval numberVE)
		{
			string value;
			if (numberVE is RefEval)
			{
				RefEval refEval = (RefEval)numberVE;
				value = OperandResolver.CoerceValueToString(refEval.GetInnerValueEval(refEval.FirstSheetIndex));
			}
			else
			{
				value = OperandResolver.CoerceValueToString(numberVE);
			}
			ValueEval result;
			try
			{
				result = new NumberEval(BaseNumberUtils.ConvertToDecimal(value, Hex2Dec.HEXADECIMAL_BASE, Hex2Dec.MAX_NUMBER_OF_PLACES));
			}
			catch (ArgumentException)
			{
				result = ErrorEval.NUM_ERROR;
			}
			return result;
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0000F084 File Offset: 0x0000D284
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length != 1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return this.Evaluate(ec.RowIndex, ec.ColumnIndex, args[0]);
		}

		// Token: 0x0400031C RID: 796
		public static FreeRefFunction instance = new Hex2Dec();

		// Token: 0x0400031D RID: 797
		private static int HEXADECIMAL_BASE = 16;

		// Token: 0x0400031E RID: 798
		private static int MAX_NUMBER_OF_PLACES = 10;
	}
}
