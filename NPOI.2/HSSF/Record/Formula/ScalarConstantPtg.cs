using System;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000079 RID: 121
	public abstract class ScalarConstantPtg : Ptg
	{
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060003CD RID: 973 RVA: 0x000096B5 File Offset: 0x000078B5
		public override bool IsBaseToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060003CE RID: 974 RVA: 0x000096B8 File Offset: 0x000078B8
		public override byte DefaultOperandClass
		{
			get
			{
				return 32;
			}
		}
	}
}
