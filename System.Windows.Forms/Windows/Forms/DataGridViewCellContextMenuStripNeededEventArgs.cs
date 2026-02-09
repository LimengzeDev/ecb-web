using System;

namespace System.Windows.Forms
{
	// Token: 0x02000196 RID: 406
	public class DataGridViewCellContextMenuStripNeededEventArgs : DataGridViewCellEventArgs
	{
		// Token: 0x06001AE1 RID: 6881 RVA: 0x00086EB8 File Offset: 0x000850B8
		public DataGridViewCellContextMenuStripNeededEventArgs(int columnIndex, int rowIndex) : base(columnIndex, rowIndex)
		{
		}

		// Token: 0x06001AE2 RID: 6882 RVA: 0x00086EC2 File Offset: 0x000850C2
		internal DataGridViewCellContextMenuStripNeededEventArgs(int columnIndex, int rowIndex, ContextMenuStrip contextMenuStrip) : base(columnIndex, rowIndex)
		{
			this.contextMenuStrip = contextMenuStrip;
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06001AE3 RID: 6883 RVA: 0x00086ED3 File Offset: 0x000850D3
		// (set) Token: 0x06001AE4 RID: 6884 RVA: 0x00086EDB File Offset: 0x000850DB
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

		// Token: 0x04000C09 RID: 3081
		private ContextMenuStrip contextMenuStrip;
	}
}
