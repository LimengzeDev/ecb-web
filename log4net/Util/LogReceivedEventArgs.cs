using System;

namespace log4net.Util
{
	// Token: 0x020000EF RID: 239
	public class LogReceivedEventArgs : EventArgs
	{
		// Token: 0x06000747 RID: 1863 RVA: 0x0001CC83 File Offset: 0x0001BC83
		public LogReceivedEventArgs(LogLog loglog)
		{
			this.loglog = loglog;
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x0001CC98 File Offset: 0x0001BC98
		public LogLog LogLog
		{
			get
			{
				return this.loglog;
			}
		}

		// Token: 0x040002B9 RID: 697
		private readonly LogLog loglog;
	}
}
