using System;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004E3 RID: 1251
	public abstract class ScalarConstantPtg : Ptg
	{
		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x06002B71 RID: 11121 RVA: 0x0008C674 File Offset: 0x0008A874
		public override bool IsBaseToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x06002B72 RID: 11122 RVA: 0x0008C677 File Offset: 0x0008A877
		public override byte DefaultOperandClass
		{
			get
			{
				return 32;
			}
		}
	}
}
