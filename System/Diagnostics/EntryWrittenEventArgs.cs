using System;

namespace System.Diagnostics
{
	// Token: 0x020004C6 RID: 1222
	public class EntryWrittenEventArgs : EventArgs
	{
		// Token: 0x06002D99 RID: 11673 RVA: 0x000CD132 File Offset: 0x000CB332
		public EntryWrittenEventArgs()
		{
		}

		// Token: 0x06002D9A RID: 11674 RVA: 0x000CD13A File Offset: 0x000CB33A
		public EntryWrittenEventArgs(EventLogEntry entry)
		{
			this.entry = entry;
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06002D9B RID: 11675 RVA: 0x000CD149 File Offset: 0x000CB349
		public EventLogEntry Entry
		{
			get
			{
				return this.entry;
			}
		}

		// Token: 0x04002713 RID: 10003
		private EventLogEntry entry;
	}
}
