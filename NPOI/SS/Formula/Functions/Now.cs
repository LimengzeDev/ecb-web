using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000475 RID: 1141
	public class Now : Fixed0ArgFunction
	{
		// Token: 0x06002987 RID: 10631 RVA: 0x00086D7E File Offset: 0x00084F7E
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex)
		{
			return new NumberEval(DateUtil.GetExcelDate(DateTime.Now));
		}
	}
}
