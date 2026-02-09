using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000140 RID: 320
	public abstract class Var2or3ArgFunction : Function2Arg, Function3Arg, Function
	{
		// Token: 0x06000B79 RID: 2937 RVA: 0x0001BAFC File Offset: 0x00019CFC
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			switch (args.Length)
			{
			case 2:
				return this.Evaluate(srcRowIndex, srcColumnIndex, args[0], args[1]);
			case 3:
				return this.Evaluate(srcRowIndex, srcColumnIndex, args[0], args[1], args[2]);
			default:
				return ErrorEval.VALUE_INVALID;
			}
		}

		// Token: 0x06000B7A RID: 2938
		public abstract ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1);

		// Token: 0x06000B7B RID: 2939
		public abstract ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2);
	}
}
