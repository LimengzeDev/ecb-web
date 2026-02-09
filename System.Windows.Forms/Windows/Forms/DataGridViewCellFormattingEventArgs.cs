using System;

namespace System.Windows.Forms
{
	// Token: 0x0200019A RID: 410
	public class DataGridViewCellFormattingEventArgs : ConvertEventArgs
	{
		// Token: 0x06001AEF RID: 6895 RVA: 0x00086FD1 File Offset: 0x000851D1
		public DataGridViewCellFormattingEventArgs(int columnIndex, int rowIndex, object value, Type desiredType, DataGridViewCellStyle cellStyle) : base(value, desiredType)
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
			this.cellStyle = cellStyle;
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001AF0 RID: 6896 RVA: 0x00087010 File Offset: 0x00085210
		// (set) Token: 0x06001AF1 RID: 6897 RVA: 0x00087018 File Offset: 0x00085218
		public DataGridViewCellStyle CellStyle
		{
			get
			{
				return this.cellStyle;
			}
			set
			{
				this.cellStyle = value;
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06001AF2 RID: 6898 RVA: 0x00087021 File Offset: 0x00085221
		public int ColumnIndex
		{
			get
			{
				return this.columnIndex;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06001AF3 RID: 6899 RVA: 0x00087029 File Offset: 0x00085229
		// (set) Token: 0x06001AF4 RID: 6900 RVA: 0x00087031 File Offset: 0x00085231
		public bool FormattingApplied
		{
			get
			{
				return this.formattingApplied;
			}
			set
			{
				this.formattingApplied = value;
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06001AF5 RID: 6901 RVA: 0x0008703A File Offset: 0x0008523A
		public int RowIndex
		{
			get
			{
				return this.rowIndex;
			}
		}

		// Token: 0x04000C0D RID: 3085
		private int columnIndex;

		// Token: 0x04000C0E RID: 3086
		private int rowIndex;

		// Token: 0x04000C0F RID: 3087
		private DataGridViewCellStyle cellStyle;

		// Token: 0x04000C10 RID: 3088
		private bool formattingApplied;
	}
}
