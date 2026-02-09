using System;

namespace System.Windows.Forms
{
	// Token: 0x0200019E RID: 414
	public class DataGridViewCellMouseEventArgs : MouseEventArgs
	{
		// Token: 0x06001B08 RID: 6920 RVA: 0x00087330 File Offset: 0x00085530
		public DataGridViewCellMouseEventArgs(int columnIndex, int rowIndex, int localX, int localY, MouseEventArgs e) : base(e.Button, e.Clicks, localX, localY, e.Delta)
		{
			if (columnIndex < -1)
			{
				throw new ArgumentOutOfRangeException("columnIndex");
			}
			if (rowIndex < -1)
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			this.columnIndex = columnIndex;
			this.rowIndex = rowIndex;
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06001B09 RID: 6921 RVA: 0x00087387 File Offset: 0x00085587
		public int ColumnIndex
		{
			get
			{
				return this.columnIndex;
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06001B0A RID: 6922 RVA: 0x0008738F File Offset: 0x0008558F
		public int RowIndex
		{
			get
			{
				return this.rowIndex;
			}
		}

		// Token: 0x04000C1A RID: 3098
		private int rowIndex;

		// Token: 0x04000C1B RID: 3099
		private int columnIndex;
	}
}
