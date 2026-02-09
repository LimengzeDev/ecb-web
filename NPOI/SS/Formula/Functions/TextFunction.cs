using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020000C3 RID: 195
	public abstract class TextFunction : Function
	{
		// Token: 0x0600043F RID: 1087 RVA: 0x00010E8C File Offset: 0x0000F08C
		public static string EvaluateStringArg(ValueEval eval, int srcRow, int srcCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(eval, srcRow, srcCol);
			return OperandResolver.CoerceValueToString(singleValue);
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00010EA8 File Offset: 0x0000F0A8
		public static int EvaluateIntArg(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg, srcCellRow, srcCellCol);
			return OperandResolver.CoerceValueToInt(singleValue);
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00010EC4 File Offset: 0x0000F0C4
		public static double EvaluateDoubleArg(ValueEval arg, int srcCellRow, int srcCellCol)
		{
			ValueEval singleValue = OperandResolver.GetSingleValue(arg, srcCellRow, srcCellCol);
			return OperandResolver.CoerceValueToDouble(singleValue);
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00010EE0 File Offset: 0x0000F0E0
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

		// Token: 0x06000443 RID: 1091 RVA: 0x00010F14 File Offset: 0x0000F114
		internal static bool IsPrintable(char c)
		{
			return c >= ' ';
		}

		// Token: 0x06000444 RID: 1092
		public abstract ValueEval EvaluateFunc(ValueEval[] args, int srcCellRow, int srcCellCol);

		// Token: 0x0400036C RID: 876
		protected static string EMPTY_STRING = "";

		// Token: 0x0400036D RID: 877
		public static readonly Function LEN = new Len();

		// Token: 0x0400036E RID: 878
		public static readonly Function LOWER = new Lower();

		// Token: 0x0400036F RID: 879
		public static readonly Function UPPER = new Upper();

		// Token: 0x04000370 RID: 880
		public static readonly Function TRIM = new Trim();

		// Token: 0x04000371 RID: 881
		public static readonly Function MID = new Mid();

		// Token: 0x04000372 RID: 882
		public static readonly Function LEFT = new LeftRight(true);

		// Token: 0x04000373 RID: 883
		public static readonly Function RIGHT = new LeftRight(false);

		// Token: 0x04000374 RID: 884
		public static readonly Function CONCATENATE = new Concatenate();

		// Token: 0x04000375 RID: 885
		public static readonly Function EXACT = new Exact();

		// Token: 0x04000376 RID: 886
		public static readonly Function TEXT = new Text();

		// Token: 0x04000377 RID: 887
		public static readonly Function FIND = new SearchFind(true);

		// Token: 0x04000378 RID: 888
		public static readonly Function SEARCH = new SearchFind(false);

		// Token: 0x04000379 RID: 889
		public static readonly Function CLEAN = new Clean();

		// Token: 0x0400037A RID: 890
		public static readonly Function CHAR = new CHAR();

		// Token: 0x0400037B RID: 891
		public static readonly Function PROPER = new Proper();
	}
}
