using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200007C RID: 124
	public abstract class TextFunction : Function
	{
		// Token: 0x060003DE RID: 990 RVA: 0x000097B4 File Offset: 0x000079B4
		public static string EvaluateStringArg(ValueEval eval, int srcRow, int srcCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(eval, srcRow, srcCol);
			return OperandResolver.CoerceValueToString(singleValue);
		}

		// Token: 0x060003DF RID: 991 RVA: 0x000097D0 File Offset: 0x000079D0
		public static int EvaluateIntArg(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg, srcCellRow, srcCellCol);
			return OperandResolver.CoerceValueToInt(singleValue);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x000097EC File Offset: 0x000079EC
		public ValueEval Evaluate(ValueEval[] args, int srcCellRow, int srcCellCol)
		{
			ValueEval result;
			try
			{
				result = this.EvaluateFunc(args, srcCellRow, srcCellCol);
			}
			catch (EvaluationException ex)
			{
				result = ex.GetErrorEval();
			}
			return result;
		}

		// Token: 0x060003E1 RID: 993
		public abstract ValueEval EvaluateFunc(ValueEval[] args, int srcCellRow, int srcCellCol);

		// Token: 0x040001BF RID: 447
		protected static string EMPTY_STRING = "";

		// Token: 0x040001C0 RID: 448
		public static Function LEN = new Len();

		// Token: 0x040001C1 RID: 449
		public static Function LOWER = new Lower();

		// Token: 0x040001C2 RID: 450
		public static Function UPPER = new Upper();

		// Token: 0x040001C3 RID: 451
		public static Function TRIM = new Trim();

		// Token: 0x040001C4 RID: 452
		public static Function MID = new Mid();

		// Token: 0x040001C5 RID: 453
		public static Function LEFT = new LeftRight(true);

		// Token: 0x040001C6 RID: 454
		public static Function RIGHT = new LeftRight(false);

		// Token: 0x040001C7 RID: 455
		public static Function CONCATENATE = new Concatenate();

		// Token: 0x040001C8 RID: 456
		public static Function EXACT = new Exact();

		// Token: 0x040001C9 RID: 457
		public static Function FIND = new SearchFind(true);

		// Token: 0x040001CA RID: 458
		public static Function SEARCH = new SearchFind(false);
	}
}
