using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x0200049B RID: 1179
	public class Rows : Fixed1ArgFunction
	{
		// Token: 0x060029F1 RID: 10737 RVA: 0x00087B24 File Offset: 0x00085D24
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex, ValueEval arg0)
		{
			int num;
			if (arg0 is TwoDEval)
			{
				num = ((TwoDEval)arg0).Height;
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
