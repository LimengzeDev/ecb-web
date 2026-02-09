using System;

namespace NPOI.SS.Util
{
	// Token: 0x02000568 RID: 1384
	public class PaneInformation
	{
		// Token: 0x06002E56 RID: 11862 RVA: 0x00093FB2 File Offset: 0x000921B2
		public PaneInformation(short x, short y, short top, short left, byte active, bool frozen)
		{
			this.x = x;
			this.y = y;
			this.topRow = top;
			this.leftColumn = left;
			this.activePane = active;
			this.frozen = frozen;
		}

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x06002E57 RID: 11863 RVA: 0x00093FE7 File Offset: 0x000921E7
		public short VerticalSplitPosition
		{
			get
			{
				return this.x;
			}
		}

		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x06002E58 RID: 11864 RVA: 0x00093FEF File Offset: 0x000921EF
		public short HorizontalSplitPosition
		{
			get
			{
				return this.y;
			}
		}

		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x06002E59 RID: 11865 RVA: 0x00093FF7 File Offset: 0x000921F7
		public short HorizontalSplitTopRow
		{
			get
			{
				return this.topRow;
			}
		}

		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x06002E5A RID: 11866 RVA: 0x00093FFF File Offset: 0x000921FF
		public short VerticalSplitLeftColumn
		{
			get
			{
				return this.leftColumn;
			}
		}

		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x06002E5B RID: 11867 RVA: 0x00094007 File Offset: 0x00092207
		public byte ActivePane
		{
			get
			{
				return this.activePane;
			}
		}

		// Token: 0x06002E5C RID: 11868 RVA: 0x0009400F File Offset: 0x0009220F
		public bool IsFreezePane()
		{
			return this.frozen;
		}

		// Token: 0x04001753 RID: 5971
		public const byte PANE_LOWER_RIGHT = 0;

		// Token: 0x04001754 RID: 5972
		public const byte PANE_UPPER_RIGHT = 1;

		// Token: 0x04001755 RID: 5973
		public const byte PANE_LOWER_LEFT = 2;

		// Token: 0x04001756 RID: 5974
		public const byte PANE_UPPER_LEFT = 3;

		// Token: 0x04001757 RID: 5975
		private short x;

		// Token: 0x04001758 RID: 5976
		private short y;

		// Token: 0x04001759 RID: 5977
		private short topRow;

		// Token: 0x0400175A RID: 5978
		private short leftColumn;

		// Token: 0x0400175B RID: 5979
		private byte activePane;

		// Token: 0x0400175C RID: 5980
		private bool frozen;
	}
}
