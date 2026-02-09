using System;

namespace NPOI.SS.Util
{
	// Token: 0x020002B3 RID: 691
	public class PaneInformation
	{
		// Token: 0x0600193A RID: 6458 RVA: 0x00046AF2 File Offset: 0x00044CF2
		public PaneInformation(short x, short y, short top, short left, byte active, bool frozen)
		{
			this.x = x;
			this.y = y;
			this.topRow = top;
			this.leftColumn = left;
			this.activePane = active;
			this.frozen = frozen;
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x0600193B RID: 6459 RVA: 0x00046B27 File Offset: 0x00044D27
		public short VerticalSplitPosition
		{
			get
			{
				return this.x;
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x0600193C RID: 6460 RVA: 0x00046B2F File Offset: 0x00044D2F
		public short HorizontalSplitPosition
		{
			get
			{
				return this.y;
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x0600193D RID: 6461 RVA: 0x00046B37 File Offset: 0x00044D37
		public short HorizontalSplitTopRow
		{
			get
			{
				return this.topRow;
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x0600193E RID: 6462 RVA: 0x00046B3F File Offset: 0x00044D3F
		public short VerticalSplitLeftColumn
		{
			get
			{
				return this.leftColumn;
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x0600193F RID: 6463 RVA: 0x00046B47 File Offset: 0x00044D47
		public byte ActivePane
		{
			get
			{
				return this.activePane;
			}
		}

		// Token: 0x06001940 RID: 6464 RVA: 0x00046B4F File Offset: 0x00044D4F
		public bool IsFreezePane()
		{
			return this.frozen;
		}

		// Token: 0x04000BF3 RID: 3059
		public const byte PANE_LOWER_RIGHT = 0;

		// Token: 0x04000BF4 RID: 3060
		public const byte PANE_UPPER_RIGHT = 1;

		// Token: 0x04000BF5 RID: 3061
		public const byte PANE_LOWER_LEFT = 2;

		// Token: 0x04000BF6 RID: 3062
		public const byte PANE_UPPER_LEFT = 3;

		// Token: 0x04000BF7 RID: 3063
		private short x;

		// Token: 0x04000BF8 RID: 3064
		private short y;

		// Token: 0x04000BF9 RID: 3065
		private short topRow;

		// Token: 0x04000BFA RID: 3066
		private short leftColumn;

		// Token: 0x04000BFB RID: 3067
		private byte activePane;

		// Token: 0x04000BFC RID: 3068
		private bool frozen;
	}
}
