using System;
using System.Security.Permissions;

namespace System.Configuration
{
	// Token: 0x020000BC RID: 188
	[ConfigurationPermission(SecurityAction.Assert, Unrestricted = true)]
	internal static class PrivilegedConfigurationManager
	{
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x0002425C File Offset: 0x0002245C
		internal static ConnectionStringSettingsCollection ConnectionStrings
		{
			get
			{
				return ConfigurationManager.ConnectionStrings;
			}
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00024263 File Offset: 0x00022463
		internal static object GetSection(string sectionName)
		{
			return ConfigurationManager.GetSection(sectionName);
		}
	}
}
