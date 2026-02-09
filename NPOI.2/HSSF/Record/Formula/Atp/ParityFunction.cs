using System;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.HSSF.Record.Formula.Functions;
using NPOI.SS.Formula;

namespace NPOI.HSSF.Record.Formula.Atp
{
	// Token: 0x02000270 RID: 624
	public class ParityFunction : FreeRefFunction
	{
		// Token: 0x0600167F RID: 5759 RVA: 0x0003CFFD File Offset: 0x0003B1FD
		private ParityFunction(int desiredParity)
		{
			this._desiredParity = desiredParity;
		}

		// Token: 0x06001680 RID: 5760 RVA: 0x0003D00C File Offset: 0x0003B20C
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

		// Token: 0x06001681 RID: 5761 RVA: 0x0003D068 File Offset: 0x0003B268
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

		// Token: 0x040009F2 RID: 2546
		public static FreeRefFunction IS_EVEN = new ParityFunction(0);

		// Token: 0x040009F3 RID: 2547
		public static FreeRefFunction IS_ODD = new ParityFunction(1);

		// Token: 0x040009F4 RID: 2548
		private int _desiredParity;
	}
}
