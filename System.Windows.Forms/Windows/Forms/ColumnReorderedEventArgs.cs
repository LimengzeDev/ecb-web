using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000148 RID: 328
	public class ColumnReorderedEventArgs : CancelEventArgs
	{
		// Token: 0x06000A79 RID: 2681 RVA: 0x0001FB30 File Offset: 0x0001DD30
		public ColumnReorderedEventArgs(int oldDisplayIndex, int newDisplayIndex, ColumnHeader header)
		{
			this.oldDisplayIndex = oldDisplayIndex;
			this.newDisplayIndex = newDisplayIndex;
			this.header = header;
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000A7A RID: 2682 RVA: 0x0001FB4D File Offset: 0x0001DD4D
		public int OldDisplayIndex
		{
			get
			{
				return this.oldDisplayIndex;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x0001FB55 File Offset: 0x0001DD55
		public int NewDisplayIndex
		{
			get
			{
				return this.newDisplayIndex;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000A7C RID: 2684 RVA: 0x0001FB5D File Offset: 0x0001DD5D
		public ColumnHeader Header
		{
			get
			{
				return this.header;
			}
		}

		// Token: 0x040006EE RID: 1774
		private int oldDisplayIndex;

		// Token: 0x040006EF RID: 1775
		private int newDisplayIndex;

		// Token: 0x040006F0 RID: 1776
		private ColumnHeader header;
	}
}
