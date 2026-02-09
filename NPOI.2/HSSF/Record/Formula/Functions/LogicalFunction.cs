using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020000C7 RID: 199
	public abstract class LogicalFunction : Fixed1ArgFunction
	{
		// Token: 0x06000691 RID: 1681 RVA: 0x0000EFD8 File Offset: 0x0000D1D8
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			ValueEval arg;
			try
			{
				arg = OperandResolver.GetSingleValue(arg0, srcRowIndex, srcColumnIndex);
			}
			catch (EvaluationException ex)
			{
				arg = ex.GetErrorEval();
			}
			return BoolEval.ValueOf(this.Evaluate(arg));
		}

		// Token: 0x06000692 RID: 1682
		protected abstract bool Evaluate(ValueEval arg);

		// Token: 0x040002D5 RID: 725
		public static Function ISLOGICAL = new Islogical();

		// Token: 0x040002D6 RID: 726
		public static Function ISNONTEXT = new Isnontext();

		// Token: 0x040002D7 RID: 727
		public static Function ISNUMBER = new Isnumber();

		// Token: 0x040002D8 RID: 728
		public static Function ISTEXT = new Istext();

		// Token: 0x040002D9 RID: 729
		public static Function ISBLANK = new Isblank();

		// Token: 0x040002DA RID: 730
		public static Function ISERROR = new Iserror();

		// Token: 0x040002DB RID: 731
		public static Function ISNA = new Isna();

		// Token: 0x040002DC RID: 732
		public static Function ISREF = new Isref();
	}
}
