using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020000C2 RID: 194
	public class RefNPtg : Ref2DPtgBase
	{
		// Token: 0x06000682 RID: 1666 RVA: 0x0000EC9C File Offset: 0x0000CE9C
		public RefNPtg(LittleEndianInput in1) : base(in1)
		{
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x0000ECA5 File Offset: 0x0000CEA5
		protected override byte Sid
		{
			get
			{
				return 44;
			}
		}

		// Token: 0x040002D3 RID: 723
		public const byte sid = 44;
	}
}
