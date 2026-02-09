using System;

namespace System.Windows.Forms
{
	// Token: 0x020001A1 RID: 417
	public class DataGridViewCellStateChangedEventArgs : EventArgs
	{
		// Token: 0x06001B24 RID: 6948 RVA: 0x000877E4 File Offset: 0x000859E4
		public DataGridViewCellStateChangedEventArgs(DataGridViewCell dataGridViewCell, DataGridViewElementStates stateChanged)
		{
			if (dataGridViewCell == null)
			{
				throw new ArgumentNullException("dataGridViewCell");
			}
			this.dataGridViewCell = dataGridViewCell;
			this.stateChanged = stateChanged;
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06001B25 RID: 6949 RVA: 0x00087808 File Offset: 0x00085A08
		public DataGridViewCell Cell
		{
			get
			{
				return this.dataGridViewCell;
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06001B26 RID: 6950 RVA: 0x00087810 File Offset: 0x00085A10
		public DataGridViewElementStates StateChanged
		{
			get
			{
				return this.stateChanged;
			}
		}

		// Token: 0x04000C2D RID: 3117
		private DataGridViewCell dataGridViewCell;

		// Token: 0x04000C2E RID: 3118
		private DataGridViewElementStates stateChanged;
	}
}
