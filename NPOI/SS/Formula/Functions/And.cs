using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000421 RID: 1057
	public class And : BooleanFunction
	{
		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06002846 RID: 10310 RVA: 0x00082C78 File Offset: 0x00080E78
		protected override bool InitialResultValue
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002847 RID: 10311 RVA: 0x00082C7B File Offset: 0x00080E7B
		protected override bool PartialEvaluate(bool cumulativeResult, bool currentValue)
		{
			return cumulativeResult && currentValue;
		}
	}
}
