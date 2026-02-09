using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x02000336 RID: 822
	public sealed class Ipv6Element : ConfigurationElement
	{
		// Token: 0x06001D62 RID: 7522 RVA: 0x0008B8D0 File Offset: 0x00089AD0
		public Ipv6Element()
		{
			this.properties.Add(this.enabled);
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06001D63 RID: 7523 RVA: 0x0008B920 File Offset: 0x00089B20
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06001D64 RID: 7524 RVA: 0x0008B928 File Offset: 0x00089B28
		// (set) Token: 0x06001D65 RID: 7525 RVA: 0x0008B93B File Offset: 0x00089B3B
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

		// Token: 0x04001C2E RID: 7214
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C2F RID: 7215
		private readonly ConfigurationProperty enabled = new ConfigurationProperty("enabled", typeof(bool), false, ConfigurationPropertyOptions.None);
	}
}
