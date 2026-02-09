using System;

namespace System.Windows.Forms
{
	// Token: 0x020001B3 RID: 435
	public class DataGridViewColumnEventArgs : EventArgs
	{
		// Token: 0x06001C61 RID: 7265 RVA: 0x0008DA4D File Offset: 0x0008BC4D
		public DataGridViewColumnEventArgs(DataGridViewColumn dataGridViewColumn)
		{
			if (dataGridViewColumn == null)
			{
				throw new ArgumentNullException("dataGridViewColumn");
			}
			this.dataGridViewColumn = dataGridViewColumn;
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06001C62 RID: 7266 RVA: 0x0008DA6A File Offset: 0x0008BC6A
		public DataGridViewColumn Column
		{
			get
			{
				return this.dataGridViewColumn;
			}
		}

		// Token: 0x04000C99 RID: 3225
		private DataGridViewColumn dataGridViewColumn;
	}
}
