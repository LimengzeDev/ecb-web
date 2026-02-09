using System;

namespace System.Configuration
{
	// Token: 0x02000070 RID: 112
	public sealed class SchemeSettingElement : ConfigurationElement
	{
		// Token: 0x0600048E RID: 1166 RVA: 0x0001F3C0 File Offset: 0x0001D5C0
		static SchemeSettingElement()
		{
			SchemeSettingElement.properties = new ConfigurationPropertyCollection();
			SchemeSettingElement.properties.Add(SchemeSettingElement.name);
			SchemeSettingElement.properties.Add(SchemeSettingElement.genericUriParserOptions);
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x0001F430 File Offset: 0x0001D630
		[ConfigurationProperty("name", DefaultValue = null, IsRequired = true, IsKey = true)]
		public string Name
		{
			get
			{
				return (string)base[SchemeSettingElement.name];
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x0001F442 File Offset: 0x0001D642
		[ConfigurationProperty("genericUriParserOptions", DefaultValue = ConfigurationPropertyOptions.None, IsRequired = true)]
		public GenericUriParserOptions GenericUriParserOptions
		{
			get
			{
				return (GenericUriParserOptions)base[SchemeSettingElement.genericUriParserOptions];
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x0001F454 File Offset: 0x0001D654
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SchemeSettingElement.properties;
			}
		}

		// Token: 0x04000BDE RID: 3038
		private static readonly ConfigurationPropertyCollection properties;

		// Token: 0x04000BDF RID: 3039
		private static readonly ConfigurationProperty name = new ConfigurationProperty("name", typeof(string), null, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04000BE0 RID: 3040
		private static readonly ConfigurationProperty genericUriParserOptions = new ConfigurationProperty("genericUriParserOptions", typeof(GenericUriParserOptions), GenericUriParserOptions.Default, ConfigurationPropertyOptions.IsRequired);
	}
}
