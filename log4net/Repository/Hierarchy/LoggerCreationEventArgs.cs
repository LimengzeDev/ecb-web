using System;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x020000CD RID: 205
	public class LoggerCreationEventArgs : EventArgs
	{
		// Token: 0x060005E6 RID: 1510 RVA: 0x00016FFA File Offset: 0x00015FFA
		public LoggerCreationEventArgs(Logger log)
		{
			this.m_log = log;
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x0001700C File Offset: 0x0001600C
		public Logger Logger
		{
			get
			{
				return this.m_log;
			}
		}

		// Token: 0x04000255 RID: 597
		private Logger m_log;
	}
}
