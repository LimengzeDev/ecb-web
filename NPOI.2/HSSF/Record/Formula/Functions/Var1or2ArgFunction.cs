using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000139 RID: 313
	public abstract class Var1or2ArgFunction : Function1Arg, Function2Arg, Function
	{
		// Token: 0x06000B50 RID: 2896 RVA: 0x0001B114 File Offset: 0x00019314
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			switch (args.Length)
			{
			case 1:
				return this.Evaluate(srcRowIndex, srcColumnIndex, args[0]);
			case 2:
				return this.Evaluate(srcRowIndex, srcColumnIndex, args[0], args[1]);
			default:
				return ErrorEval.VALUE_INVALID;
			}
		}

		// Token: 0x06000B51 RID: 2897
		public abstract ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0);

		// Token: 0x06000B52 RID: 2898
		public abstract ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1);
	}
}
