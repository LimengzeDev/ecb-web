using System;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000023 RID: 35
	[Serializable]
	public abstract class OperandPtg : Ptg
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00004604 File Offset: 0x00002804
		public override bool IsBaseToken
		{
			get
			{
				return false;
			}
		}
	}
}
