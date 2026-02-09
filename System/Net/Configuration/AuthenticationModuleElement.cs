using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x02000324 RID: 804
	public sealed class AuthenticationModuleElement : ConfigurationElement
	{
		// Token: 0x06001CCD RID: 7373 RVA: 0x0008A17E File Offset: 0x0008837E
		public AuthenticationModuleElement()
		{
			this.properties.Add(this.type);
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x0008A1BE File Offset: 0x000883BE
		public AuthenticationModuleElement(string typeName) : this()
		{
			if (typeName != (string)this.type.DefaultValue)
			{
				this.Type = typeName;
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06001CCF RID: 7375 RVA: 0x0008A1E5 File Offset: 0x000883E5
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06001CD0 RID: 7376 RVA: 0x0008A1ED File Offset: 0x000883ED
		// (set) Token: 0x06001CD1 RID: 7377 RVA: 0x0008A200 File Offset: 0x00088400
		[ConfigurationProperty("type", IsRequired = true, IsKey = true)]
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

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06001CD2 RID: 7378 RVA: 0x0008A20F File Offset: 0x0008840F
		internal string Key
		{
			get
			{
				return this.Type;
			}
		}

		// Token: 0x04001BA5 RID: 7077
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001BA6 RID: 7078
		private readonly ConfigurationProperty type = new ConfigurationProperty("type", typeof(string), null, ConfigurationPropertyOptions.IsKey);
	}
}
