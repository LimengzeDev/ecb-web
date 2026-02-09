using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200009A RID: 154
	public abstract class Var1or2ArgFunction : Function1Arg, Function2Arg, Function
	{
		// Token: 0x06000397 RID: 919 RVA: 0x0000DF50 File Offset: 0x0000C150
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

		// Token: 0x06000398 RID: 920
		public abstract ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0);

		// Token: 0x06000399 RID: 921
		public abstract ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1);
	}
}
