using System;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200053D RID: 1341
	public class CT_MdxKPI
	{
		// Token: 0x170013A8 RID: 5032
		// (get) Token: 0x06003570 RID: 13680 RVA: 0x00085640 File Offset: 0x00083840
		// (set) Token: 0x06003571 RID: 13681 RVA: 0x00085648 File Offset: 0x00083848
		public uint n
		{
			get
			{
				return this.nField;
			}
			set
			{
				this.nField = value;
			}
		}

		// Token: 0x170013A9 RID: 5033
		// (get) Token: 0x06003572 RID: 13682 RVA: 0x00085651 File Offset: 0x00083851
		// (set) Token: 0x06003573 RID: 13683 RVA: 0x00085659 File Offset: 0x00083859
		public uint np
		{
			get
			{
				return this.npField;
			}
			set
			{
				this.npField = value;
			}
		}

		// Token: 0x170013AA RID: 5034
		// (get) Token: 0x06003574 RID: 13684 RVA: 0x00085662 File Offset: 0x00083862
		// (set) Token: 0x06003575 RID: 13685 RVA: 0x0008566A File Offset: 0x0008386A
		public ST_MdxKPIProperty p
		{
			get
			{
				return this.pField;
			}
			set
			{
				this.pField = value;
			}
		}

		// Token: 0x040021CF RID: 8655
		private uint nField;

		// Token: 0x040021D0 RID: 8656
		private uint npField;

		// Token: 0x040021D1 RID: 8657
		private ST_MdxKPIProperty pField;
	}
}
