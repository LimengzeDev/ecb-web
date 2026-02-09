using System;
using NPOI.HSSF.Record.Formula.Eval;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x02000031 RID: 49
	public class Na : Fixed0ArgFunction
	{
		// Token: 0x06000185 RID: 389 RVA: 0x00004CBD File Offset: 0x00002EBD
		public override ValueEval Evaluate(int srcCellRow, int srcCellCol)
		{
			return ErrorEval.NA;
		}
	}
}
