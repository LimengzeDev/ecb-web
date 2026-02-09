using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020002EB RID: 747
	public abstract class LogicalFunction : Fixed1ArgFunction
	{
		// Token: 0x06001CA2 RID: 7330 RVA: 0x000642BC File Offset: 0x000624BC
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

		// Token: 0x06001CA3 RID: 7331
		protected abstract bool Evaluate(ValueEval arg);

		// Token: 0x04001051 RID: 4177
		public static readonly Function ISLOGICAL = new Islogical();

		// Token: 0x04001052 RID: 4178
		public static readonly Function ISNONTEXT = new Isnontext();

		// Token: 0x04001053 RID: 4179
		public static readonly Function ISNUMBER = new Isnumber();

		// Token: 0x04001054 RID: 4180
		public static readonly Function ISTEXT = new Istext();

		// Token: 0x04001055 RID: 4181
		public static readonly Function ISBLANK = new Isblank();

		// Token: 0x04001056 RID: 4182
		public static readonly Function ISERROR = new Iserror();

		// Token: 0x04001057 RID: 4183
		public static readonly Function ISNA = new Isna();

		// Token: 0x04001058 RID: 4184
		public static readonly Function ISREF = new Isref();

		// Token: 0x04001059 RID: 4185
		public static readonly Function ISERR = new Iserr();
	}
}
