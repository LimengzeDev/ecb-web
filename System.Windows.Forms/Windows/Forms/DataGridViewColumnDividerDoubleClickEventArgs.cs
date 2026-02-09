using System;

namespace System.Windows.Forms
{
	// Token: 0x020001B2 RID: 434
	public class DataGridViewColumnDividerDoubleClickEventArgs : HandledMouseEventArgs
	{
		// Token: 0x06001C5F RID: 7263 RVA: 0x0008D9F8 File Offset: 0x0008BBF8
		public DataGridViewColumnDividerDoubleClickEventArgs(int columnIndex, HandledMouseEventArgs e) : base(e.Button, e.Clicks, e.X, e.Y, e.Delta, e.Handled)
		{
			if (columnIndex < -1)
			{
				throw new ArgumentOutOfRangeException("columnIndex");
			}
			this.columnIndex = columnIndex;
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06001C60 RID: 7264 RVA: 0x0008DA45 File Offset: 0x0008BC45
		public int ColumnIndex
		{
			get
			{
				return this.columnIndex;
			}
		}

		// Token: 0x04000C98 RID: 3224
		private int columnIndex;
	}
}
