using System;

namespace System.Configuration
{
	// Token: 0x02000077 RID: 119
	public sealed class IriParsingElement : ConfigurationElement
	{
		// Token: 0x060004C2 RID: 1218 RVA: 0x0001FE2C File Offset: 0x0001E02C
		public IriParsingElement()
		{
			this.properties.Add(this.enabled);
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x0001FE7C File Offset: 0x0001E07C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x0001FE84 File Offset: 0x0001E084
		// (set) Token: 0x060004C5 RID: 1221 RVA: 0x0001FE97 File Offset: 0x0001E097
		[ConfigurationProperty("enabled", DefaultValue = false)]
		public bool Enabled
		{
			get
			{
				return (bool)base[this.enabled];
			}
			set
			{
				base[this.enabled] = value;
			}
		}

		// Token: 0x04000BF5 RID: 3061
		internal const bool EnabledDefaultValue = false;

		// Token: 0x04000BF6 RID: 3062
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04000BF7 RID: 3063
		private readonly ConfigurationProperty enabled = new ConfigurationProperty("enabled", typeof(bool), false, ConfigurationPropertyOptions.None);
	}
}
