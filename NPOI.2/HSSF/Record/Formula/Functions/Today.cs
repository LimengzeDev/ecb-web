using System;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020001AA RID: 426
	public class Today : Fixed0ArgFunction
	{
		// Token: 0x06001073 RID: 4211 RVA: 0x0002BC62 File Offset: 0x00029E62
		public override ValueEval Evaluate(int srcRowIndex, int srcColumnIndex)
		{
			return new NumberEval(DateUtil.GetExcelDate(DateTime.Today));
		}
	}
}
