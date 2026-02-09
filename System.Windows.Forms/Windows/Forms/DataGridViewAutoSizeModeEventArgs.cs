using System;

namespace System.Windows.Forms
{
	// Token: 0x0200018D RID: 397
	public class DataGridViewAutoSizeModeEventArgs : EventArgs
	{
		// Token: 0x06001971 RID: 6513 RVA: 0x0007EA09 File Offset: 0x0007CC09
		public DataGridViewAutoSizeModeEventArgs(bool previousModeAutoSized)
		{
			this.previousModeAutoSized = previousModeAutoSized;
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06001972 RID: 6514 RVA: 0x0007EA18 File Offset: 0x0007CC18
		public bool PreviousModeAutoSized
		{
			get
			{
				return this.previousModeAutoSized;
			}
		}

		// Token: 0x04000BBA RID: 3002
		private bool previousModeAutoSized;
	}
}
