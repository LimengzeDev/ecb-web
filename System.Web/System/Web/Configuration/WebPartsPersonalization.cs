using System;
using System.Collections.Specialized;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000779 RID: 1913
	public sealed class WebPartsPersonalization : ConfigurationElement
	{
		// Token: 0x06005C21 RID: 23585 RVA: 0x0013EE18 File Offset: 0x0013D018
		static WebPartsPersonalization()
		{
			WebPartsPersonalization._properties = new ConfigurationPropertyCollection();
			WebPartsPersonalization._properties.Add(WebPartsPersonalization._propDefaultProvider);
			WebPartsPersonalization._properties.Add(WebPartsPersonalization._propProviders);
			WebPartsPersonalization._properties.Add(WebPartsPersonalization._propAuthorization);
		}

		// Token: 0x17001AF3 RID: 6899
		// (get) Token: 0x06005C23 RID: 23587 RVA: 0x0013EEB7 File Offset: 0x0013D0B7
		[ConfigurationProperty("authorization")]
		public WebPartsPersonalizationAuthorization Authorization
		{
			get
			{
				return (WebPartsPersonalizationAuthorization)base[WebPartsPersonalization._propAuthorization];
			}
		}

		// Token: 0x17001AF4 RID: 6900
		// (get) Token: 0x06005C24 RID: 23588 RVA: 0x0013EEC9 File Offset: 0x0013D0C9
		// (set) Token: 0x06005C25 RID: 23589 RVA: 0x0013EEDB File Offset: 0x0013D0DB
		[ConfigurationProperty("defaultProvider", DefaultValue = "AspNetSqlPersonalizationProvider")]
		[StringValidator(MinLength = 1)]
		public string DefaultProvider
		{
			get
			{
				return (string)base[WebPartsPersonalization._propDefaultProvider];
			}
			set
			{
				base[WebPartsPersonalization._propDefaultProvider] = value;
			}
		}

		// Token: 0x17001AF5 RID: 6901
		// (get) Token: 0x06005C26 RID: 23590 RVA: 0x0013EEE9 File Offset: 0x0013D0E9
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return WebPartsPersonalization._properties;
			}
		}

		// Token: 0x17001AF6 RID: 6902
		// (get) Token: 0x06005C27 RID: 23591 RVA: 0x0013EEF0 File Offset: 0x0013D0F0
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base[WebPartsPersonalization._propProviders];
			}
		}

		// Token: 0x06005C28 RID: 23592 RVA: 0x0013EF04 File Offset: 0x0013D104
		internal void ValidateAuthorization()
		{
			foreach (object obj in this.Authorization.Rules)
			{
				AuthorizationRule authorizationRule = (AuthorizationRule)obj;
				StringCollection verbs = authorizationRule.Verbs;
				if (verbs.Count == 0)
				{
					throw new ConfigurationErrorsException(SR.GetString("WebPartsSection_NoVerbs"), authorizationRule.ElementInformation.Properties["verbs"].Source, authorizationRule.ElementInformation.Properties["verbs"].LineNumber);
				}
				foreach (string text in verbs)
				{
					if (text != "enterSharedScope" && text != "modifyState")
					{
						throw new ConfigurationErrorsException(SR.GetString("WebPartsSection_InvalidVerb", new object[]
						{
							text
						}), authorizationRule.ElementInformation.Properties["verbs"].Source, authorizationRule.ElementInformation.Properties["verbs"].LineNumber);
					}
				}
			}
		}

		// Token: 0x04003071 RID: 12401
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04003072 RID: 12402
		private static readonly ConfigurationProperty _propDefaultProvider = new ConfigurationProperty("defaultProvider", typeof(string), "AspNetSqlPersonalizationProvider", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04003073 RID: 12403
		private static readonly ConfigurationProperty _propProviders = new ConfigurationProperty("providers", typeof(ProviderSettingsCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04003074 RID: 12404
		private static readonly ConfigurationProperty _propAuthorization = new ConfigurationProperty("authorization", typeof(WebPartsPersonalizationAuthorization), null, ConfigurationPropertyOptions.None);
	}
}
