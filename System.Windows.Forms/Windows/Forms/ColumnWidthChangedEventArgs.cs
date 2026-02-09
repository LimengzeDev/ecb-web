using System;

namespace System.Windows.Forms
{
	// Token: 0x0200014B RID: 331
	public class ColumnWidthChangedEventArgs : EventArgs
	{
		// Token: 0x06000A81 RID: 2689 RVA: 0x0001FB65 File Offset: 0x0001DD65
		public ColumnWidthChangedEventArgs(int columnIndex)
		{
			this.columnIndex = columnIndex;
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000A82 RID: 2690 RVA: 0x0001FB74 File Offset: 0x0001DD74
		public int ColumnIndex
		{
			get
			{
				return this.columnIndex;
			}
		}

		// Token: 0x040006F5 RID: 1781
		private readonly int columnIndex;
	}
}
