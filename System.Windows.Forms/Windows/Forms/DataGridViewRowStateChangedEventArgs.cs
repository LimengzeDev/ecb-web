using System;

namespace System.Windows.Forms
{
	// Token: 0x02000206 RID: 518
	public class DataGridViewRowStateChangedEventArgs : EventArgs
	{
		// Token: 0x06001F86 RID: 8070 RVA: 0x0009EF83 File Offset: 0x0009D183
		public DataGridViewRowStateChangedEventArgs(DataGridViewRow dataGridViewRow, DataGridViewElementStates stateChanged)
		{
			this.dataGridViewRow = dataGridViewRow;
			this.stateChanged = stateChanged;
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06001F87 RID: 8071 RVA: 0x0009EF99 File Offset: 0x0009D199
		public DataGridViewRow Row
		{
			get
			{
				return this.dataGridViewRow;
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06001F88 RID: 8072 RVA: 0x0009EFA1 File Offset: 0x0009D1A1
		public DataGridViewElementStates StateChanged
		{
			get
			{
				return this.stateChanged;
			}
		}

		// Token: 0x04000DAF RID: 3503
		private DataGridViewRow dataGridViewRow;

		// Token: 0x04000DB0 RID: 3504
		private DataGridViewElementStates stateChanged;
	}
}
