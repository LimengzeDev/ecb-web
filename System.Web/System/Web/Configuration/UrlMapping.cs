using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x02000768 RID: 1896
	public sealed class UrlMapping : ConfigurationElement
	{
		// Token: 0x06005B72 RID: 23410 RVA: 0x0013D05C File Offset: 0x0013B25C
		static UrlMapping()
		{
			UrlMapping._properties = new ConfigurationPropertyCollection();
			UrlMapping._properties.Add(UrlMapping._propUrl);
			UrlMapping._properties.Add(UrlMapping._propMappedUrl);
		}

		// Token: 0x06005B73 RID: 23411 RVA: 0x00117C72 File Offset: 0x00115E72
		internal UrlMapping()
		{
		}

		// Token: 0x06005B74 RID: 23412 RVA: 0x0013D0F1 File Offset: 0x0013B2F1
		public UrlMapping(string url, string mappedUrl)
		{
			base[UrlMapping._propUrl] = url;
			base[UrlMapping._propMappedUrl] = mappedUrl;
		}

		// Token: 0x17001ACF RID: 6863
		// (get) Token: 0x06005B75 RID: 23413 RVA: 0x0013D111 File Offset: 0x0013B311
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return UrlMapping._properties;
			}
		}

		// Token: 0x17001AD0 RID: 6864
		// (get) Token: 0x06005B76 RID: 23414 RVA: 0x0013D118 File Offset: 0x0013B318
		[ConfigurationProperty("url", IsRequired = true, IsKey = true)]
		public string Url
		{
			get
			{
				return (string)base[UrlMapping._propUrl];
			}
		}

		// Token: 0x17001AD1 RID: 6865
		// (get) Token: 0x06005B77 RID: 23415 RVA: 0x0013D12A File Offset: 0x0013B32A
		[ConfigurationProperty("mappedUrl", IsRequired = true)]
		public string MappedUrl
		{
			get
			{
				return (string)base[UrlMapping._propMappedUrl];
			}
		}

		// Token: 0x06005B78 RID: 23416 RVA: 0x0013D13C File Offset: 0x0013B33C
		private static void ValidateUrl(object value)
		{
			StdValidatorsAndConverters.NonEmptyStringValidator.Validate(value);
			string text = (string)value;
			if (!UrlPath.IsAppRelativePath(text))
			{
				throw new ConfigurationErrorsException(SR.GetString("UrlMappings_only_app_relative_url_allowed", new object[]
				{
					text
				}));
			}
		}

		// Token: 0x04003035 RID: 12341
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04003036 RID: 12342
		private static readonly ConfigurationProperty _propUrl = new ConfigurationProperty("url", typeof(string), null, StdValidatorsAndConverters.WhiteSpaceTrimStringConverter, new CallbackValidator(typeof(string), new ValidatorCallback(UrlMapping.ValidateUrl)), ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04003037 RID: 12343
		private static readonly ConfigurationProperty _propMappedUrl = new ConfigurationProperty("mappedUrl", typeof(string), null, StdValidatorsAndConverters.WhiteSpaceTrimStringConverter, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);
	}
}
