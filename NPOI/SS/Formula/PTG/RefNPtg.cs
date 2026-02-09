using System;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x02000507 RID: 1287
	public class RefNPtg : Ref2DPtgBase
	{
		// Token: 0x06002C59 RID: 11353 RVA: 0x0008E026 File Offset: 0x0008C226
		public RefNPtg(ILittleEndianInput in1) : base(in1)
		{
		}

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x06002C5A RID: 11354 RVA: 0x0008E02F File Offset: 0x0008C22F
		protected override byte Sid
		{
			get
			{
				return 44;
			}
		}

		// Token: 0x040014B4 RID: 5300
		public const byte sid = 44;
	}
}
