using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200042C RID: 1068
	public class Column : Function0Arg, Function1Arg, Function
	{
		// Token: 0x06002862 RID: 10338 RVA: 0x00082FC4 File Offset: 0x000811C4
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex)
		{
			return new NumberEval((double)(srcColumnIndex + 1));
		}

		// Token: 0x06002863 RID: 10339 RVA: 0x00082FD0 File Offset: 0x000811D0
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			int num;
			if (arg0 is AreaEval)
			{
				num = ((AreaEval)arg0).FirstColumn;
			}
			else
			{
				if (!(arg0 is RefEval))
				{
					return ErrorEval.VALUE_INVALID;
				}
				num = ((RefEval)arg0).Column;
			}
			return new NumberEval((double)(num + 1));
		}

		// Token: 0x06002864 RID: 10340 RVA: 0x00083018 File Offset: 0x00081218
		public ValueEval Evaluate(ValueEval[] args, int srcRowIndex, int srcColumnIndex)
		{
			switch (args.Length)
			{
			case 0:
				return new NumberEval((double)(srcColumnIndex + 1));
			case 1:
				return this.Evaluate(srcRowIndex, srcColumnIndex, args[0]);
			default:
				return ErrorEval.VALUE_INVALID;
			}
		}
	}
}
