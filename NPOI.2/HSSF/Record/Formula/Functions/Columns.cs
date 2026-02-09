using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200026B RID: 619
	public class Columns : Fixed1ArgFunction
	{
		// Token: 0x0600166E RID: 5742 RVA: 0x0003CE74 File Offset: 0x0003B074
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			int num;
			if (arg0 is AreaEval)
			{
				num = ((AreaEval)arg0).Width;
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
