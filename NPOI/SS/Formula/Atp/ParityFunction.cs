using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.Formula.Functions;

namespace NPOI.SS.Formula.Atp
{
	// Token: 0x020003C5 RID: 965
	public class ParityFunction : FreeRefFunction
	{
		// Token: 0x06002690 RID: 9872 RVA: 0x0007B988 File Offset: 0x00079B88
		private ParityFunction(int desiredParity)
		{
			this._desiredParity = desiredParity;
		}

		// Token: 0x06002691 RID: 9873 RVA: 0x0007B998 File Offset: 0x00079B98
		public ValueEval Evaluate(ValueEval[] args, OperationEvaluationContext ec)
		{
			if (args.Length != 1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			int num;
			try
			{
				num = ParityFunction.EvaluateArgParity(args[0], ec.RowIndex, ec.ColumnIndex);
			}
			catch (EvaluationException ex)
			{
				return ex.GetErrorEval();
			}
			return BoolEval.ValueOf(num == this._desiredParity);
		}

		// Token: 0x06002692 RID: 9874 RVA: 0x0007B9F4 File Offset: 0x00079BF4
		private static int EvaluateArgParity(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg, srcCellRow, srcCellCol);
			double num = OperandResolver.CoerceValueToDouble(singleValue);
			if (num < 0.0)
			{
				num = -num;
			}
			long num2 = (long)Math.Floor(num);
			return (int)(num2 & 1L);
		}

		// Token: 0x040012A5 RID: 4773
		public static readonly FreeRefFunction IS_EVEN = new ParityFunction(0);

		// Token: 0x040012A6 RID: 4774
		public static readonly FreeRefFunction IS_ODD = new ParityFunction(1);

		// Token: 0x040012A7 RID: 4775
		private int _desiredParity;
	}
}
