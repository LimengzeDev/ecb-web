using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x0200014D RID: 333
	public class ColumnWidthChangingEventArgs : CancelEventArgs
	{
		// Token: 0x06000A87 RID: 2695 RVA: 0x0001FB7C File Offset: 0x0001DD7C
		public ColumnWidthChangingEventArgs(int columnIndex, int newWidth, bool cancel) : base(cancel)
		{
			this.columnIndex = columnIndex;
			this.newWidth = newWidth;
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x0001FB93 File Offset: 0x0001DD93
		public ColumnWidthChangingEventArgs(int columnIndex, int newWidth)
		{
			this.columnIndex = columnIndex;
			this.newWidth = newWidth;
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000A89 RID: 2697 RVA: 0x0001FBA9 File Offset: 0x0001DDA9
		public int ColumnIndex
		{
			get
			{
				return this.columnIndex;
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000A8A RID: 2698 RVA: 0x0001FBB1 File Offset: 0x0001DDB1
		// (set) Token: 0x06000A8B RID: 2699 RVA: 0x0001FBB9 File Offset: 0x0001DDB9
		public int NewWidth
		{
			get
			{
				return this.newWidth;
			}
			set
			{
				this.newWidth = value;
			}
		}

		// Token: 0x040006F6 RID: 1782
		private int columnIndex;

		// Token: 0x040006F7 RID: 1783
		private int newWidth;
	}
}
