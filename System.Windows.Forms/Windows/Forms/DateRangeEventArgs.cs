using System;

namespace System.Windows.Forms
{
	// Token: 0x02000218 RID: 536
	public class DateRangeEventArgs : EventArgs
	{
		// Token: 0x06002083 RID: 8323 RVA: 0x000A2993 File Offset: 0x000A0B93
		public DateRangeEventArgs(DateTime start, DateTime end)
		{
			this.start = start;
			this.end = end;
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06002084 RID: 8324 RVA: 0x000A29A9 File Offset: 0x000A0BA9
		public DateTime Start
		{
			get
			{
				return this.start;
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06002085 RID: 8325 RVA: 0x000A29B1 File Offset: 0x000A0BB1
		public DateTime End
		{
			get
			{
				return this.end;
			}
		}

		// Token: 0x04000E01 RID: 3585
		private readonly DateTime start;

		// Token: 0x04000E02 RID: 3586
		private readonly DateTime end;
	}
}
