using System;
using NPOI.SS.Formula.Eval;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000473 RID: 1139
	public class Na : Fixed0ArgFunction
	{
		// Token: 0x06002981 RID: 10625 RVA: 0x00086D32 File Offset: 0x00084F32
		public override ValueEval Evaluate(int srcCellRow, int srcCellCol)
		{
			return ErrorEval.NA;
		}
	}
}
