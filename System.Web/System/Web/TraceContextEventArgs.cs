using System;
using System.Collections;

namespace System.Web
{
	// Token: 0x02000101 RID: 257
	public sealed class TraceContextEventArgs : EventArgs
	{
		// Token: 0x06000F74 RID: 3956 RVA: 0x0002D783 File Offset: 0x0002B983
		public TraceContextEventArgs(ICollection records)
		{
			this._records = records;
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06000F75 RID: 3957 RVA: 0x0002D792 File Offset: 0x0002B992
		public ICollection TraceRecords
		{
			get
			{
				return this._records;
			}
		}

		// Token: 0x040005ED RID: 1517
		private ICollection _records;
	}
}
