using System;
using System.Collections;

namespace log4net.Repository
{
	// Token: 0x020000C7 RID: 199
	public class ConfigurationChangedEventArgs : EventArgs
	{
		// Token: 0x060005C1 RID: 1473 RVA: 0x000167B7 File Offset: 0x000157B7
		public ConfigurationChangedEventArgs(ICollection configurationMessages)
		{
			this.configurationMessages = configurationMessages;
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x000167CC File Offset: 0x000157CC
		public ICollection ConfigurationMessages
		{
			get
			{
				return this.configurationMessages;
			}
		}

		// Token: 0x0400024C RID: 588
		private readonly ICollection configurationMessages;
	}
}
