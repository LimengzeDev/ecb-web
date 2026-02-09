using System;

namespace System.Windows.Forms
{
	// Token: 0x02000199 RID: 409
	public class DataGridViewCellEventArgs : EventArgs
	{
		// Token: 0x06001AEB RID: 6891 RVA: 0x00086F79 File Offset: 0x00085179
		internal DataGridViewCellEventArgs(DataGridViewCell dataGridViewCell) : this(dataGridViewCell.ColumnIndex, dataGridViewCell.RowIndex)
		{
		}

		// Token: 0x06001AEC RID: 6892 RVA: 0x00086F8D File Offset: 0x0008518D
		public DataGridViewCellEventArgs(int columnIndex, int rowIndex)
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

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001AED RID: 6893 RVA: 0x00086FC1 File Offset: 0x000851C1
		public int ColumnIndex
		{
			get
			{
				return this.columnIndex;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06001AEE RID: 6894 RVA: 0x00086FC9 File Offset: 0x000851C9
		public int RowIndex
		{
			get
			{
				return this.rowIndex;
			}
		}

		// Token: 0x04000C0B RID: 3083
		private int columnIndex;

		// Token: 0x04000C0C RID: 3084
		private int rowIndex;
	}
}
