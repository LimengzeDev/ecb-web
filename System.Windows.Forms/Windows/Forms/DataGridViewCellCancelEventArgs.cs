using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000194 RID: 404
	public class DataGridViewCellCancelEventArgs : CancelEventArgs
	{
		// Token: 0x06001AB8 RID: 6840 RVA: 0x0008672E File Offset: 0x0008492E
		internal DataGridViewCellCancelEventArgs(DataGridViewCell dataGridViewCell) : this(dataGridViewCell.ColumnIndex, dataGridViewCell.RowIndex)
		{
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x00086742 File Offset: 0x00084942
		public DataGridViewCellCancelEventArgs(int columnIndex, int rowIndex)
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

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001ABA RID: 6842 RVA: 0x00086776 File Offset: 0x00084976
		public int ColumnIndex
		{
			get
			{
				return this.columnIndex;
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001ABB RID: 6843 RVA: 0x0008677E File Offset: 0x0008497E
		public int RowIndex
		{
			get
			{
				return this.rowIndex;
			}
		}

		// Token: 0x04000C04 RID: 3076
		private int columnIndex;

		// Token: 0x04000C05 RID: 3077
		private int rowIndex;
	}
}
