using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020003A7 RID: 935
	public class AreaNPtg : Area2DPtgBase
	{
		// Token: 0x060021E2 RID: 8674 RVA: 0x00063103 File Offset: 0x00061303
		public AreaNPtg(LittleEndianInput in1) : base(in1)
		{
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x060021E3 RID: 8675 RVA: 0x0006310C File Offset: 0x0006130C
		protected override byte Sid
		{
			get
			{
				return 45;
			}
		}

		// Token: 0x0400100A RID: 4106
		public const short sid = 45;
	}
}
