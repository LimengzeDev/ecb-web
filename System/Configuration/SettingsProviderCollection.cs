using System;
using System.Configuration.Provider;

namespace System.Configuration
{
	// Token: 0x020000B1 RID: 177
	public class SettingsProviderCollection : ProviderCollection
	{
		// Token: 0x0600060F RID: 1551 RVA: 0x00023C90 File Offset: 0x00021E90
		public override void Add(ProviderBase provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (!(provider is SettingsProvider))
			{
				throw new ArgumentException(SR.GetString("Config_provider_must_implement_type", new object[]
				{
					typeof(SettingsProvider).ToString()
				}), "provider");
			}
			base.Add(provider);
		}

		// Token: 0x170000FB RID: 251
		public SettingsProvider this[string name]
		{
			get
			{
				return (SettingsProvider)base[name];
			}
		}
	}
}
