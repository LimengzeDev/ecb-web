using System;
using System.Security.Permissions;

namespace System.Configuration
{
	// Token: 0x02000334 RID: 820
	[ConfigurationPermission(SecurityAction.Assert, Unrestricted = true)]
	internal static class PrivilegedConfigurationManager
	{
		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06003381 RID: 13185 RVA: 0x0013EBA4 File Offset: 0x0013DFA4
		internal static ConnectionStringSettingsCollection ConnectionStrings
		{
			get
			{
				return ConfigurationManager.ConnectionStrings;
			}
		}

		// Token: 0x06003382 RID: 13186 RVA: 0x0013EBB8 File Offset: 0x0013DFB8
		internal static object GetSection(string sectionName)
		{
			return ConfigurationManager.GetSection(sectionName);
		}
	}
}
