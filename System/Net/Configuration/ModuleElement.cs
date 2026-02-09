using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x02000339 RID: 825
	public sealed class ModuleElement : ConfigurationElement
	{
		// Token: 0x06001D6B RID: 7531 RVA: 0x0008B990 File Offset: 0x00089B90
		public ModuleElement()
		{
			this.properties.Add(this.type);
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06001D6C RID: 7532 RVA: 0x0008B9D0 File Offset: 0x00089BD0
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06001D6D RID: 7533 RVA: 0x0008B9D8 File Offset: 0x00089BD8
		// (set) Token: 0x06001D6E RID: 7534 RVA: 0x0008B9EB File Offset: 0x00089BEB
		[ConfigurationProperty("type")]
		public string Type
		{
			get
			{
				return (string)base[this.type];
			}
			set
			{
				base[this.type] = value;
			}
		}

		// Token: 0x04001C31 RID: 7217
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C32 RID: 7218
		private readonly ConfigurationProperty type = new ConfigurationProperty("type", typeof(string), null, ConfigurationPropertyOptions.None);
	}
}
