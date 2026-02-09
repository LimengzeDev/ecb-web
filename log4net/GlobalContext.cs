using System;
using log4net.Util;

namespace log4net
{
	// Token: 0x02000089 RID: 137
	public sealed class GlobalContext
	{
		// Token: 0x0600046D RID: 1133 RVA: 0x000124C4 File Offset: 0x000114C4
		private GlobalContext()
		{
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x000124CF File Offset: 0x000114CF
		static GlobalContext()
		{
			GlobalContext.Properties["log4net:HostName"] = SystemInfo.HostName;
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x000124F4 File Offset: 0x000114F4
		public static GlobalContextProperties Properties
		{
			get
			{
				return GlobalContext.s_properties;
			}
		}

		// Token: 0x040001F0 RID: 496
		private static readonly GlobalContextProperties s_properties = new GlobalContextProperties();
	}
}
