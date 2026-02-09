using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000097 RID: 151
	public abstract class Var2or3ArgFunction : Function2Arg, Function3Arg, Function
	{
		// Token: 0x0600038A RID: 906 RVA: 0x0000DBB4 File Offset: 0x0000BDB4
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

		// Token: 0x0600038B RID: 907
		public abstract ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1);

		// Token: 0x0600038C RID: 908
		public abstract ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1, ValueEval arg2);
	}
}
