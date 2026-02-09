using System;

namespace System.Windows.Forms
{
	// Token: 0x02000183 RID: 387
	public class DataGridViewAutoSizeColumnsModeEventArgs : EventArgs
	{
		// Token: 0x0600196F RID: 6511 RVA: 0x0007E9F2 File Offset: 0x0007CBF2
		public DataGridViewAutoSizeColumnsModeEventArgs(DataGridViewAutoSizeColumnMode[] previousModes)
		{
			this.previousModes = previousModes;
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06001970 RID: 6512 RVA: 0x0007EA01 File Offset: 0x0007CC01
		public DataGridViewAutoSizeColumnMode[] PreviousModes
		{
			get
			{
				return this.previousModes;
			}
		}

		// Token: 0x04000B82 RID: 2946
		private DataGridViewAutoSizeColumnMode[] previousModes;
	}
}
