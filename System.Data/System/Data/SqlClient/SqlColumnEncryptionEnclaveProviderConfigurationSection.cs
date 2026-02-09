using System;
using System.Configuration;

namespace System.Data.SqlClient
{
	// Token: 0x0200023C RID: 572
	internal class SqlColumnEncryptionEnclaveProviderConfigurationSection : ConfigurationSection
	{
		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06002347 RID: 9031 RVA: 0x000F4D80 File Offset: 0x000F4180
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base["providers"];
			}
		}
	}
}
