using System;

namespace System.Timers
{
	// Token: 0x0200006B RID: 107
	public class ElapsedEventArgs : EventArgs
	{
		// Token: 0x0600046F RID: 1135 RVA: 0x0001EEF4 File Offset: 0x0001D0F4
		internal ElapsedEventArgs(int low, int high)
		{
			long fileTime = (long)high << 32 | ((long)low & (long)((ulong)-1));
			this.signalTime = DateTime.FromFileTime(fileTime);
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x0001EF1F File Offset: 0x0001D11F
		public DateTime SignalTime
		{
			get
			{
				return this.signalTime;
			}
		}

		// Token: 0x04000BCA RID: 3018
		private DateTime signalTime;
	}
}
