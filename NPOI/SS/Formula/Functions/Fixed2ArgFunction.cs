using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200009D RID: 157
	public abstract class Fixed2ArgFunction : Function2Arg, Function
	{
		// Token: 0x060003A5 RID: 933 RVA: 0x0000E340 File Offset: 0x0000C540
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			if (args.Length != 2)
			{
				return ErrorEval.VALUE_INVALID;
			}
			return this.Evaluate(srcRowIndex, srcColumnIndex, args[0], args[1]);
		}

		// Token: 0x060003A6 RID: 934
		public abstract ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0, ValueEval arg1);
	}
}
