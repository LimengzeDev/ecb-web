using System;

namespace log4net.Core
{
	// Token: 0x02000073 RID: 115
	public abstract class SecurityContext
	{
		// Token: 0x06000418 RID: 1048
		public abstract IDisposable Impersonate(object state);
	}
}
