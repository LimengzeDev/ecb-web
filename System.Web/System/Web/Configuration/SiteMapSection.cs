using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000753 RID: 1875
	public sealed class SiteMapSection : ConfigurationSection
	{
		// Token: 0x06005A73 RID: 23155 RVA: 0x0013B0A8 File Offset: 0x001392A8
		static SiteMapSection()
		{
			SiteMapSection._properties = new ConfigurationPropertyCollection();
			SiteMapSection._properties.Add(SiteMapSection._propDefaultProvider);
			SiteMapSection._properties.Add(SiteMapSection._propEnabled);
			SiteMapSection._properties.Add(SiteMapSection._propProviders);
		}

		// Token: 0x17001A4F RID: 6735
		// (get) Token: 0x06005A75 RID: 23157 RVA: 0x0013B14C File Offset: 0x0013934C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SiteMapSection._properties;
			}
		}

		// Token: 0x17001A50 RID: 6736
		// (get) Token: 0x06005A76 RID: 23158 RVA: 0x0013B153 File Offset: 0x00139353
		// (set) Token: 0x06005A77 RID: 23159 RVA: 0x0013B165 File Offset: 0x00139365
		[ConfigurationProperty("defaultProvider", DefaultValue = "AspNetXmlSiteMapProvider")]
		[StringValidator(MinLength = 1)]
		public string DefaultProvider
		{
			get
			{
				return (string)base[SiteMapSection._propDefaultProvider];
			}
			set
			{
				base[SiteMapSection._propDefaultProvider] = value;
			}
		}

		// Token: 0x17001A51 RID: 6737
		// (get) Token: 0x06005A78 RID: 23160 RVA: 0x0013B173 File Offset: 0x00139373
		// (set) Token: 0x06005A79 RID: 23161 RVA: 0x0013B185 File Offset: 0x00139385
		[ConfigurationProperty("enabled", DefaultValue = true)]
		public bool Enabled
		{
			get
			{
				return (bool)base[SiteMapSection._propEnabled];
			}
			set
			{
				base[SiteMapSection._propEnabled] = value;
			}
		}

		// Token: 0x17001A52 RID: 6738
		// (get) Token: 0x06005A7A RID: 23162 RVA: 0x0013B198 File Offset: 0x00139398
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base[SiteMapSection._propProviders];
			}
		}

		// Token: 0x17001A53 RID: 6739
		// (get) Token: 0x06005A7B RID: 23163 RVA: 0x0013B1AC File Offset: 0x001393AC
		internal SiteMapProviderCollection ProvidersInternal
		{
			get
			{
				if (this._siteMapProviders == null)
				{
					lock (this)
					{
						if (this._siteMapProviders == null)
						{
							SiteMapProviderCollection siteMapProviderCollection = new SiteMapProviderCollection();
							ProvidersHelper.InstantiateProviders(this.Providers, siteMapProviderCollection, typeof(SiteMapProvider));
							this._siteMapProviders = siteMapProviderCollection;
						}
					}
				}
				return this._siteMapProviders;
			}
		}

		// Token: 0x06005A7C RID: 23164 RVA: 0x0013B21C File Offset: 0x0013941C
		internal void ValidateDefaultProvider()
		{
			if (!string.IsNullOrEmpty(this.DefaultProvider) && this.Providers[this.DefaultProvider] == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_provider_must_exist", new object[]
				{
					this.DefaultProvider
				}), base.ElementInformation.Properties[SiteMapSection._propDefaultProvider.Name].Source, base.ElementInformation.Properties[SiteMapSection._propDefaultProvider.Name].LineNumber);
			}
		}

		// Token: 0x04002FEA RID: 12266
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002FEB RID: 12267
		private static readonly ConfigurationProperty _propDefaultProvider = new ConfigurationProperty("defaultProvider", typeof(string), "AspNetXmlSiteMapProvider", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002FEC RID: 12268
		private static readonly ConfigurationProperty _propEnabled = new ConfigurationProperty("enabled", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002FED RID: 12269
		private static readonly ConfigurationProperty _propProviders = new ConfigurationProperty("providers", typeof(ProviderSettingsCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002FEE RID: 12270
		private SiteMapProviderCollection _siteMapProviders;
	}
}
