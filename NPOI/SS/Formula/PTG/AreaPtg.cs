using System;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004DD RID: 1245
	[Serializable]
	public class AreaPtg : Area2DPtgBase
	{
		// Token: 0x06002B36 RID: 11062 RVA: 0x0008BB04 File Offset: 0x00089D04
		public AreaPtg(int firstRow, int lastRow, int firstColumn, int lastColumn, bool firstRowRelative, bool lastRowRelative, bool firstColRelative, bool lastColRelative) : base(firstRow, lastRow, firstColumn, lastColumn, firstRowRelative, lastRowRelative, firstColRelative, lastColRelative)
		{
		}

		// Token: 0x06002B37 RID: 11063 RVA: 0x0008BB24 File Offset: 0x00089D24
		public AreaPtg(ILittleEndianInput in1) : base(in1)
		{
		}

		// Token: 0x06002B38 RID: 11064 RVA: 0x0008BB2D File Offset: 0x00089D2D
		public AreaPtg(string arearef) : base(arearef)
		{
		}

		// Token: 0x06002B39 RID: 11065 RVA: 0x0008BB36 File Offset: 0x00089D36
		public AreaPtg(AreaReference areaRef) : base(areaRef)
		{
		}

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x06002B3A RID: 11066 RVA: 0x0008BB3F File Offset: 0x00089D3F
		protected override byte Sid
		{
			get
			{
				return 37;
			}
		}

		// Token: 0x0400141F RID: 5151
		public const byte sid = 37;
	}
}
