using System;

namespace System.Windows.Forms
{
	// Token: 0x020001AA RID: 426
	public class DataGridViewCellValueEventArgs : EventArgs
	{
		// Token: 0x06001B6F RID: 7023 RVA: 0x000889E0 File Offset: 0x00086BE0
		internal DataGridViewCellValueEventArgs()
		{
			this.columnIndex = (this.rowIndex = -1);
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x00088A03 File Offset: 0x00086C03
		public DataGridViewCellValueEventArgs(int columnIndex, int rowIndex)
		{
			if (columnIndex < 0)
			{
				throw new ArgumentOutOfRangeException("columnIndex");
			}
			if (rowIndex < 0)
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			this.rowIndex = rowIndex;
			this.columnIndex = columnIndex;
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001B71 RID: 7025 RVA: 0x00088A37 File Offset: 0x00086C37
		public int ColumnIndex
		{
			get
			{
				return this.columnIndex;
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06001B72 RID: 7026 RVA: 0x00088A3F File Offset: 0x00086C3F
		public int RowIndex
		{
			get
			{
				return this.rowIndex;
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06001B73 RID: 7027 RVA: 0x00088A47 File Offset: 0x00086C47
		// (set) Token: 0x06001B74 RID: 7028 RVA: 0x00088A4F File Offset: 0x00086C4F
		public object Value
		{
			get
			{
				return this.val;
			}
			set
			{
				this.val = value;
			}
		}

		// Token: 0x06001B75 RID: 7029 RVA: 0x00088A58 File Offset: 0x00086C58
		internal void SetProperties(int columnIndex, int rowIndex, object value)
		{
			this.columnIndex = columnIndex;
			this.rowIndex = rowIndex;
			this.val = value;
		}

		// Token: 0x04000C55 RID: 3157
		private int rowIndex;

		// Token: 0x04000C56 RID: 3158
		private int columnIndex;

		// Token: 0x04000C57 RID: 3159
		private object val;
	}
}
