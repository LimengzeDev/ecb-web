using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x0200032D RID: 813
	public sealed class ConnectionManagementSection : ConfigurationSection
	{
		// Token: 0x06001D1C RID: 7452 RVA: 0x0008A971 File Offset: 0x00088B71
		public ConnectionManagementSection()
		{
			this.properties.Add(this.connectionManagement);
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06001D1D RID: 7453 RVA: 0x0008A9AD File Offset: 0x00088BAD
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public ConnectionManagementElementCollection ConnectionManagement
		{
			get
			{
				return (ConnectionManagementElementCollection)base[this.connectionManagement];
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06001D1E RID: 7454 RVA: 0x0008A9C0 File Offset: 0x00088BC0
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04001C09 RID: 7177
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C0A RID: 7178
		private readonly ConfigurationProperty connectionManagement = new ConfigurationProperty(null, typeof(ConnectionManagementElementCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
