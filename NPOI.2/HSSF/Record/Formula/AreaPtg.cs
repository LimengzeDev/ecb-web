using System;
using NPOI.SS.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000309 RID: 777
	public class AreaPtg : Area2DPtgBase
	{
		// Token: 0x06001C85 RID: 7301 RVA: 0x000516E8 File Offset: 0x0004F8E8
		public AreaPtg(int firstRow, int lastRow, int firstColumn, int lastColumn, bool firstRowRelative, bool lastRowRelative, bool firstColRelative, bool lastColRelative) : base(firstRow, lastRow, firstColumn, lastColumn, firstRowRelative, lastRowRelative, firstColRelative, lastColRelative)
		{
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x00051708 File Offset: 0x0004F908
		public AreaPtg(LittleEndianInput in1) : base(in1)
		{
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x00051711 File Offset: 0x0004F911
		public AreaPtg(string arearef) : base(arearef)
		{
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x0005171A File Offset: 0x0004F91A
		public AreaPtg(AreaReference areaRef) : base(areaRef)
		{
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06001C89 RID: 7305 RVA: 0x00051723 File Offset: 0x0004F923
		protected override byte Sid
		{
			get
			{
				return 37;
			}
		}

		// Token: 0x04000D7C RID: 3452
		public const byte sid = 37;
	}
}
