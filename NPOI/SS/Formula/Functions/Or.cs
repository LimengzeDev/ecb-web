using System;

namespace NPOI.SS.Formula.Functions
{
	// Token: 0x02000426 RID: 1062
	public class Or : BooleanFunction
	{
		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06002851 RID: 10321 RVA: 0x00082D1C File Offset: 0x00080F1C
		protected override bool InitialResultValue
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002852 RID: 10322 RVA: 0x00082D1F File Offset: 0x00080F1F
		protected override bool PartialEvaluate(bool cumulativeResult, bool currentValue)
		{
			return cumulativeResult || currentValue;
		}
	}
}
