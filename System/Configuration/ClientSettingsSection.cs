using System;

namespace System.Configuration
{
	// Token: 0x020000B7 RID: 183
	public sealed class ClientSettingsSection : ConfigurationSection
	{
		// Token: 0x06000617 RID: 1559 RVA: 0x00023DBA File Offset: 0x00021FBA
		static ClientSettingsSection()
		{
			ClientSettingsSection._properties = new ConfigurationPropertyCollection();
			ClientSettingsSection._properties.Add(ClientSettingsSection._propSettings);
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x00023DF4 File Offset: 0x00021FF4
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ClientSettingsSection._properties;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x00023DFB File Offset: 0x00021FFB
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public SettingElementCollection Settings
		{
			get
			{
				return (SettingElementCollection)base[ClientSettingsSection._propSettings];
			}
		}

		// Token: 0x04000C5D RID: 3165
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04000C5E RID: 3166
		private static readonly ConfigurationProperty _propSettings = new ConfigurationProperty(null, typeof(SettingElementCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
