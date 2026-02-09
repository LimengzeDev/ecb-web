using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020002C3 RID: 707
	public class Rows : Fixed1ArgFunction
	{
		// Token: 0x060019D5 RID: 6613 RVA: 0x00048A14 File Offset: 0x00046C14
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			int num;
			if (arg0 is AreaEval)
			{
				num = ((AreaEval)arg0).Height;
			}
			else
			{
				if (!(arg0 is RefEval))
				{
					return ErrorEval.VALUE_INVALID;
				}
				num = 1;
			}
			return new NumberEval((double)num);
		}
	}
}
