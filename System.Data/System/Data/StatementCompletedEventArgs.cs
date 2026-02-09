using System;

namespace System.Data
{
	// Token: 0x0200011E RID: 286
	public sealed class StatementCompletedEventArgs : EventArgs
	{
		// Token: 0x06001153 RID: 4435 RVA: 0x00086D20 File Offset: 0x00086120
		public StatementCompletedEventArgs(int recordCount)
		{
			this._recordCount = recordCount;
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06001154 RID: 4436 RVA: 0x00086D3C File Offset: 0x0008613C
		public int RecordCount
		{
			get
			{
				return this._recordCount;
			}
		}

		// Token: 0x040005CB RID: 1483
		private readonly int _recordCount;
	}
}
