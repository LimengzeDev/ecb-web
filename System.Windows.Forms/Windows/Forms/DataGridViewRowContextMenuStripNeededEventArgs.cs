using System;

namespace System.Windows.Forms
{
	// Token: 0x020001FA RID: 506
	public class DataGridViewRowContextMenuStripNeededEventArgs : EventArgs
	{
		// Token: 0x06001F21 RID: 7969 RVA: 0x0009CDF5 File Offset: 0x0009AFF5
		public DataGridViewRowContextMenuStripNeededEventArgs(int rowIndex)
		{
			if (rowIndex < -1)
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			this.rowIndex = rowIndex;
		}

		// Token: 0x06001F22 RID: 7970 RVA: 0x0009CE13 File Offset: 0x0009B013
		internal DataGridViewRowContextMenuStripNeededEventArgs(int rowIndex, ContextMenuStrip contextMenuStrip) : this(rowIndex)
		{
			this.contextMenuStrip = contextMenuStrip;
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06001F23 RID: 7971 RVA: 0x0009CE23 File Offset: 0x0009B023
		public int RowIndex
		{
			get
			{
				return this.rowIndex;
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06001F24 RID: 7972 RVA: 0x0009CE2B File Offset: 0x0009B02B
		// (set) Token: 0x06001F25 RID: 7973 RVA: 0x0009CE33 File Offset: 0x0009B033
		public ContextMenuStrip ContextMenuStrip
		{
			get
			{
				return this.contextMenuStrip;
			}
			set
			{
				this.contextMenuStrip = value;
			}
		}

		// Token: 0x04000D7A RID: 3450
		private int rowIndex;

		// Token: 0x04000D7B RID: 3451
		private ContextMenuStrip contextMenuStrip;
	}
}
