using System;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x020004BE RID: 1214
	public class Today : Fixed0ArgFunction
	{
		// Token: 0x06002A61 RID: 10849 RVA: 0x000891B8 File Offset: 0x000873B8
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex)
		{
			return new NumberEval(DateUtil.GetExcelDate(DateTime.Today));
		}
	}
}
