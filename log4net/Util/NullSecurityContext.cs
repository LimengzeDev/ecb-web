using System;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x020000F3 RID: 243
	public sealed class NullSecurityContext : SecurityContext
	{
		// Token: 0x06000760 RID: 1888 RVA: 0x0001CEEE File Offset: 0x0001BEEE
		private NullSecurityContext()
		{
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x0001CEFC File Offset: 0x0001BEFC
		public override IDisposable Impersonate(object state)
		{
			return null;
		}

		// Token: 0x040002BE RID: 702
		public static readonly NullSecurityContext Instance = new NullSecurityContext();
	}
}
