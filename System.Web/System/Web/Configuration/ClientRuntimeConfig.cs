using System;
using System.Configuration;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	// Token: 0x020006B7 RID: 1719
	internal class ClientRuntimeConfig : RuntimeConfig
	{
		// Token: 0x06005330 RID: 21296 RVA: 0x001247D7 File Offset: 0x001229D7
		internal ClientRuntimeConfig() : base(null, false)
		{
		}

		// Token: 0x06005331 RID: 21297 RVA: 0x001247E1 File Offset: 0x001229E1
		[ConfigurationPermission(SecurityAction.Assert, Unrestricted = true)]
		protected override object GetSectionObject(string sectionName)
		{
			return ConfigurationManager.GetSection(sectionName);
		}
	}
}
