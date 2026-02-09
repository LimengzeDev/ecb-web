using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000721 RID: 1825
	public sealed class OutputCacheSettingsSection : ConfigurationSection
	{
		// Token: 0x060057F1 RID: 22513 RVA: 0x0013399D File Offset: 0x00131B9D
		static OutputCacheSettingsSection()
		{
			OutputCacheSettingsSection._properties.Add(OutputCacheSettingsSection._propOutputCacheProfiles);
		}

		// Token: 0x1700195B RID: 6491
		// (get) Token: 0x060057F3 RID: 22515 RVA: 0x001339D3 File Offset: 0x00131BD3
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return OutputCacheSettingsSection._properties;
			}
		}

		// Token: 0x1700195C RID: 6492
		// (get) Token: 0x060057F4 RID: 22516 RVA: 0x001339DA File Offset: 0x00131BDA
		[ConfigurationProperty("outputCacheProfiles")]
		public OutputCacheProfileCollection OutputCacheProfiles
		{
			get
			{
				return (OutputCacheProfileCollection)base[OutputCacheSettingsSection._propOutputCacheProfiles];
			}
		}

		// Token: 0x04002EB3 RID: 11955
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002EB4 RID: 11956
		private static readonly ConfigurationProperty _propOutputCacheProfiles = new ConfigurationProperty("outputCacheProfiles", typeof(OutputCacheProfileCollection), null, ConfigurationPropertyOptions.None);
	}
}
