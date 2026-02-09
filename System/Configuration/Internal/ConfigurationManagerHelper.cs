using System;
using System.Net.Configuration;

namespace System.Configuration.Internal
{
	// Token: 0x020000BD RID: 189
	internal sealed class ConfigurationManagerHelper : IConfigurationManagerHelper
	{
		// Token: 0x06000644 RID: 1604 RVA: 0x0002426B File Offset: 0x0002246B
		private ConfigurationManagerHelper()
		{
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00024273 File Offset: 0x00022473
		void IConfigurationManagerHelper.EnsureNetConfigLoaded()
		{
			SettingsSection.EnsureConfigLoaded();
		}
	}
}
