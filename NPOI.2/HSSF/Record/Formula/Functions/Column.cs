using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000395 RID: 917
	public class Column : Function0Arg, Function1Arg, Function
	{
		// Token: 0x060021BA RID: 8634 RVA: 0x00062D36 File Offset: 0x00060F36
		public ValueEval Evaluate(int srcRowIndex, int srcColumnIndex)
		{
			return new NumberEval((double)(srcColumnIndex + 1));
		}

		// Token: 0x060021BB RID: 8635 RVA: 0x00062D44 File Offset: 0x00060F44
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

		// Token: 0x060021BC RID: 8636 RVA: 0x00062D8C File Offset: 0x00060F8C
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
