using System;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004DC RID: 1244
	public class AreaNPtg : Area2DPtgBase
	{
		// Token: 0x06002B34 RID: 11060 RVA: 0x0008BAF5 File Offset: 0x00089CF5
		public AreaNPtg(ILittleEndianInput in1) : base(in1)
		{
		}

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x06002B35 RID: 11061 RVA: 0x0008BAFE File Offset: 0x00089CFE
		protected override byte Sid
		{
			get
			{
				return 45;
			}
		}

		// Token: 0x0400141E RID: 5150
		public const short sid = 45;
	}
}
