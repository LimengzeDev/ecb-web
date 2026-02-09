using System;

namespace System.Windows.Forms
{
	// Token: 0x020001B6 RID: 438
	public class DataGridViewColumnStateChangedEventArgs : EventArgs
	{
		// Token: 0x06001C76 RID: 7286 RVA: 0x0008F5A5 File Offset: 0x0008D7A5
		public DataGridViewColumnStateChangedEventArgs(DataGridViewColumn dataGridViewColumn, DataGridViewElementStates stateChanged)
		{
			this.dataGridViewColumn = dataGridViewColumn;
			this.stateChanged = stateChanged;
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06001C77 RID: 7287 RVA: 0x0008F5BB File Offset: 0x0008D7BB
		public DataGridViewColumn Column
		{
			get
			{
				return this.dataGridViewColumn;
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06001C78 RID: 7288 RVA: 0x0008F5C3 File Offset: 0x0008D7C3
		public DataGridViewElementStates StateChanged
		{
			get
			{
				return this.stateChanged;
			}
		}

		// Token: 0x04000CAD RID: 3245
		private DataGridViewColumn dataGridViewColumn;

		// Token: 0x04000CAE RID: 3246
		private DataGridViewElementStates stateChanged;
	}
}
