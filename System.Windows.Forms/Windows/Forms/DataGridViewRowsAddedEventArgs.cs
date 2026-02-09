using System;

namespace System.Windows.Forms
{
	// Token: 0x02000204 RID: 516
	public class DataGridViewRowsAddedEventArgs : EventArgs
	{
		// Token: 0x06001F80 RID: 8064 RVA: 0x0009EE9D File Offset: 0x0009D09D
		public DataGridViewRowsAddedEventArgs(int rowIndex, int rowCount)
		{
			this.rowIndex = rowIndex;
			this.rowCount = rowCount;
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06001F81 RID: 8065 RVA: 0x0009EEB3 File Offset: 0x0009D0B3
		public int RowIndex
		{
			get
			{
				return this.rowIndex;
			}
		}

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06001F82 RID: 8066 RVA: 0x0009EEBB File Offset: 0x0009D0BB
		public int RowCount
		{
			get
			{
				return this.rowCount;
			}
		}

		// Token: 0x04000DAB RID: 3499
		private int rowIndex;

		// Token: 0x04000DAC RID: 3500
		private int rowCount;
	}
}
