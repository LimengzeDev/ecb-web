using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000092 RID: 146
	public abstract class Fixed1ArgFunction : Function1Arg, Function
	{
		// Token: 0x0600037D RID: 893 RVA: 0x0000D96C File Offset: 0x0000BB6C
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			if (args.Length != 1)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return this.Evaluate(srcRowIndex, srcColumnIndex, args[0]);
		}

		// Token: 0x0600037E RID: 894
		public abstract ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0);
	}
}
