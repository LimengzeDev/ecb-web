using System;

namespace System.Windows.Forms
{
	// Token: 0x02000182 RID: 386
	public class DataGridViewAutoSizeColumnModeEventArgs : EventArgs
	{
		// Token: 0x0600196C RID: 6508 RVA: 0x0007E9CC File Offset: 0x0007CBCC
		public DataGridViewAutoSizeColumnModeEventArgs(DataGridViewColumn dataGridViewColumn, DataGridViewAutoSizeColumnMode previousMode)
		{
			this.dataGridViewColumn = dataGridViewColumn;
			this.previousMode = previousMode;
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x0600196D RID: 6509 RVA: 0x0007E9E2 File Offset: 0x0007CBE2
		public DataGridViewColumn Column
		{
			get
			{
				return this.dataGridViewColumn;
			}
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x0600196E RID: 6510 RVA: 0x0007E9EA File Offset: 0x0007CBEA
		public DataGridViewAutoSizeColumnMode PreviousMode
		{
			get
			{
				return this.previousMode;
			}
		}

		// Token: 0x04000B80 RID: 2944
		private DataGridViewAutoSizeColumnMode previousMode;

		// Token: 0x04000B81 RID: 2945
		private DataGridViewColumn dataGridViewColumn;
	}
}
