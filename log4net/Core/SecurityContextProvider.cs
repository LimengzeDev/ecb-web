using System;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x02000074 RID: 116
	public class SecurityContextProvider
	{
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x00011628 File Offset: 0x00010628
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x0001163F File Offset: 0x0001063F
		public static SecurityContextProvider DefaultProvider
		{
			get
			{
				return SecurityContextProvider.s_defaultProvider;
			}
			set
			{
				SecurityContextProvider.s_defaultProvider = value;
			}
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00011648 File Offset: 0x00010648
		protected SecurityContextProvider()
		{
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00011654 File Offset: 0x00010654
		public virtual SecurityContext CreateSecurityContext(object consumer)
		{
			return NullSecurityContext.Instance;
		}

		// Token: 0x040001C9 RID: 457
		private static SecurityContextProvider s_defaultProvider = new SecurityContextProvider();
	}
}
