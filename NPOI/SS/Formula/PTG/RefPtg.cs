using System;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x02000508 RID: 1288
	[Serializable]
	public class RefPtg : Ref2DPtgBase
	{
		// Token: 0x06002C5B RID: 11355 RVA: 0x0008E033 File Offset: 0x0008C233
		public RefPtg(string cellref) : base(new CellReference(cellref))
		{
		}

		// Token: 0x06002C5C RID: 11356 RVA: 0x0008E041 File Offset: 0x0008C241
		public RefPtg(int row, int column, bool isRowRelative, bool isColumnRelative) : base(row, column, isRowRelative, isColumnRelative)
		{
			base.Row = row;
			base.Column = column;
			base.IsRowRelative = isRowRelative;
			base.IsColRelative = isColumnRelative;
		}

		// Token: 0x06002C5D RID: 11357 RVA: 0x0008E06B File Offset: 0x0008C26B
		public RefPtg(ILittleEndianInput in1) : base(in1)
		{
		}

		// Token: 0x06002C5E RID: 11358 RVA: 0x0008E074 File Offset: 0x0008C274
		public RefPtg(CellReference cr) : base(cr)
		{
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x06002C5F RID: 11359 RVA: 0x0008E07D File Offset: 0x0008C27D
		protected override byte Sid
		{
			get
			{
				return 36;
			}
		}

		// Token: 0x040014B5 RID: 5301
		public const byte sid = 36;
	}
}
