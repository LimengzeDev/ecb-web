using System;

namespace System.Windows.Forms
{
	// Token: 0x020001FE RID: 510
	public class DataGridViewRowEventArgs : EventArgs
	{
		// Token: 0x06001F2F RID: 7983 RVA: 0x0009CF34 File Offset: 0x0009B134
		public DataGridViewRowEventArgs(DataGridViewRow dataGridViewRow)
		{
			if (dataGridViewRow == null)
			{
				throw new ArgumentNullException("dataGridViewRow");
			}
			this.dataGridViewRow = dataGridViewRow;
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06001F30 RID: 7984 RVA: 0x0009CF51 File Offset: 0x0009B151
		public DataGridViewRow Row
		{
			get
			{
				return this.dataGridViewRow;
			}
		}

		// Token: 0x04000D7F RID: 3455
		private DataGridViewRow dataGridViewRow;
	}
}
