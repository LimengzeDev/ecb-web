using System;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000180 RID: 384
	public abstract class ControlPtg : Ptg
	{
		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000E29 RID: 3625 RVA: 0x000245F8 File Offset: 0x000227F8
		public override bool IsBaseToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000E2A RID: 3626 RVA: 0x000245FB File Offset: 0x000227FB
		public override byte DefaultOperandClass
		{
			get
			{
				throw new NotImplementedException("Control tokens are not classified");
			}
		}
	}
}
