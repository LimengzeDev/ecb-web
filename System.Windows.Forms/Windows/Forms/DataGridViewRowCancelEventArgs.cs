using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x020001F8 RID: 504
	public class DataGridViewRowCancelEventArgs : CancelEventArgs
	{
		// Token: 0x06001EC4 RID: 7876 RVA: 0x00099D26 File Offset: 0x00097F26
		public DataGridViewRowCancelEventArgs(DataGridViewRow dataGridViewRow)
		{
			this.dataGridViewRow = dataGridViewRow;
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06001EC5 RID: 7877 RVA: 0x00099D35 File Offset: 0x00097F35
		public DataGridViewRow Row
		{
			get
			{
				return this.dataGridViewRow;
			}
		}

		// Token: 0x04000D70 RID: 3440
		private DataGridViewRow dataGridViewRow;
	}
}
