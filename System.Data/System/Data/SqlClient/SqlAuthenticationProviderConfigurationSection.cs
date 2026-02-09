using System;
using System.Configuration;

namespace System.Data.SqlClient
{
	// Token: 0x020001DD RID: 477
	internal class SqlAuthenticationProviderConfigurationSection : ConfigurationSection
	{
		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06001E1B RID: 7707 RVA: 0x000D4EDC File Offset: 0x000D42DC
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base["providers"];
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06001E1C RID: 7708 RVA: 0x000D4EFC File Offset: 0x000D42FC
		[ConfigurationProperty("initializerType")]
		public string InitializerType
		{
			get
			{
				return base["initializerType"] as string;
			}
		}

		// Token: 0x0400112A RID: 4394
		public const string Name = "SqlAuthenticationProviders";
	}
}
