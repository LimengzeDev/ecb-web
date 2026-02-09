using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x0200033B RID: 827
	public sealed class PerformanceCountersElement : ConfigurationElement
	{
		// Token: 0x06001D78 RID: 7544 RVA: 0x0008BAC4 File Offset: 0x00089CC4
		public PerformanceCountersElement()
		{
			this.properties.Add(this.enabled);
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06001D79 RID: 7545 RVA: 0x0008BB14 File Offset: 0x00089D14
		// (set) Token: 0x06001D7A RID: 7546 RVA: 0x0008BB27 File Offset: 0x00089D27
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

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06001D7B RID: 7547 RVA: 0x0008BB3B File Offset: 0x00089D3B
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04001C33 RID: 7219
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C34 RID: 7220
		private readonly ConfigurationProperty enabled = new ConfigurationProperty("enabled", typeof(bool), false, ConfigurationPropertyOptions.None);
	}
}
