using System;
using NPOI.SS.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x0200032A RID: 810
	[Serializable]
	public class RefPtg : Ref2DPtgBase
	{
		// Token: 0x06001E15 RID: 7701 RVA: 0x00056CD4 File Offset: 0x00054ED4
		public RefPtg(string cellref) : base(cellref)
		{
		}

		// Token: 0x06001E16 RID: 7702 RVA: 0x00056CDD File Offset: 0x00054EDD
		public RefPtg(int row, int column, bool isRowRelative, bool isColumnRelative) : base(row, column, isRowRelative, isColumnRelative)
		{
			base.Row = row;
			base.Column = column;
			base.IsRowRelative = isRowRelative;
			base.IsColRelative = isColumnRelative;
		}

		// Token: 0x06001E17 RID: 7703 RVA: 0x00056D07 File Offset: 0x00054F07
		public RefPtg(LittleEndianInput in1) : base(in1)
		{
		}

		// Token: 0x06001E18 RID: 7704 RVA: 0x00056D10 File Offset: 0x00054F10
		public RefPtg(CellReference cr) : base(cr)
		{
		}

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06001E19 RID: 7705 RVA: 0x00056D19 File Offset: 0x00054F19
		protected override byte Sid
		{
			get
			{
				return 36;
			}
		}

		// Token: 0x04000E7E RID: 3710
		public const byte sid = 36;
	}
}
