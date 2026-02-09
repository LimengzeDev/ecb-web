using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x02000328 RID: 808
	public sealed class BypassElement : ConfigurationElement
	{
		// Token: 0x06001CEA RID: 7402 RVA: 0x0008A5DA File Offset: 0x000887DA
		public BypassElement()
		{
			this.properties.Add(this.address);
		}

		// Token: 0x06001CEB RID: 7403 RVA: 0x0008A61A File Offset: 0x0008881A
		public BypassElement(string address) : this()
		{
			this.Address = address;
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06001CEC RID: 7404 RVA: 0x0008A629 File Offset: 0x00088829
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06001CED RID: 7405 RVA: 0x0008A631 File Offset: 0x00088831
		// (set) Token: 0x06001CEE RID: 7406 RVA: 0x0008A644 File Offset: 0x00088844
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

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06001CEF RID: 7407 RVA: 0x0008A653 File Offset: 0x00088853
		internal string Key
		{
			get
			{
				return this.Address;
			}
		}

		// Token: 0x04001BAB RID: 7083
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001BAC RID: 7084
		private readonly ConfigurationProperty address = new ConfigurationProperty("address", typeof(string), null, ConfigurationPropertyOptions.IsKey);
	}
}
