using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x0200032B RID: 811
	public sealed class ConnectionManagementElement : ConfigurationElement
	{
		// Token: 0x06001D07 RID: 7431 RVA: 0x0008A7C4 File Offset: 0x000889C4
		public ConnectionManagementElement()
		{
			this.properties.Add(this.address);
			this.properties.Add(this.maxconnection);
		}

		// Token: 0x06001D08 RID: 7432 RVA: 0x0008A841 File Offset: 0x00088A41
		public ConnectionManagementElement(string address, int maxConnection) : this()
		{
			this.Address = address;
			this.MaxConnection = maxConnection;
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06001D09 RID: 7433 RVA: 0x0008A857 File Offset: 0x00088A57
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06001D0A RID: 7434 RVA: 0x0008A85F File Offset: 0x00088A5F
		// (set) Token: 0x06001D0B RID: 7435 RVA: 0x0008A872 File Offset: 0x00088A72
		[ConfigurationProperty("address", IsRequired = true, IsKey = true)]
		public string Address
		{
			get
			{
				return (string)base[this.address];
			}
			set
			{
				base[this.address] = value;
			}
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06001D0C RID: 7436 RVA: 0x0008A881 File Offset: 0x00088A81
		// (set) Token: 0x06001D0D RID: 7437 RVA: 0x0008A894 File Offset: 0x00088A94
		[ConfigurationProperty("maxconnection", IsRequired = true, DefaultValue = 1)]
		public int MaxConnection
		{
			get
			{
				return (int)base[this.maxconnection];
			}
			set
			{
				base[this.maxconnection] = value;
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06001D0E RID: 7438 RVA: 0x0008A8A8 File Offset: 0x00088AA8
		internal string Key
		{
			get
			{
				return this.Address;
			}
		}

		// Token: 0x04001C06 RID: 7174
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C07 RID: 7175
		private readonly ConfigurationProperty address = new ConfigurationProperty("address", typeof(string), null, ConfigurationPropertyOptions.IsKey);

		// Token: 0x04001C08 RID: 7176
		private readonly ConfigurationProperty maxconnection = new ConfigurationProperty("maxconnection", typeof(int), 1, ConfigurationPropertyOptions.None);
	}
}
