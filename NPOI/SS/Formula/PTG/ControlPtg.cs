using System;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004E0 RID: 1248
	public abstract class ControlPtg : Ptg
	{
		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x06002B51 RID: 11089 RVA: 0x0008C097 File Offset: 0x0008A297
		public override bool IsBaseToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x06002B52 RID: 11090 RVA: 0x0008C09A File Offset: 0x0008A29A
		public override byte DefaultOperandClass
		{
			get
			{
				throw new NotImplementedException("Control tokens are not classified");
			}
		}
	}
}
