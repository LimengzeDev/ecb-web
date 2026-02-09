using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x0200008A RID: 138
	public class And : BooleanFunction
	{
		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x0000A030 File Offset: 0x00008230
		protected override bool InitialResultValue
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0000A033 File Offset: 0x00008233
		protected override bool PartialEvaluate(bool cumulativeResult, bool currentValue)
		{
			return cumulativeResult && currentValue;
		}
	}
}
