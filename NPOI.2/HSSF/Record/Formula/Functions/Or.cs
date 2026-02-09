using System;

namespace NPOI.HSSF.Record.Formula.Functions
{
	// Token: 0x020003F4 RID: 1012
	public class Or : BooleanFunction
	{
		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06002463 RID: 9315 RVA: 0x0006CF49 File Offset: 0x0006B149
		protected override bool InitialResultValue
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002464 RID: 9316 RVA: 0x0006CF4C File Offset: 0x0006B14C
		protected override bool PartialEvaluate(bool cumulativeResult, bool currentValue)
		{
			return cumulativeResult || currentValue;
		}
	}
}
