using System;
using System.Configuration;

namespace System.Security.Authentication.ExtendedProtection.Configuration
{
	// Token: 0x0200044B RID: 1099
	public sealed class ServiceNameElement : ConfigurationElement
	{
		// Token: 0x060028AA RID: 10410 RVA: 0x000BA55C File Offset: 0x000B875C
		public ServiceNameElement()
		{
			this.properties.Add(this.name);
		}

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x060028AB RID: 10411 RVA: 0x000BA59C File Offset: 0x000B879C
		// (set) Token: 0x060028AC RID: 10412 RVA: 0x000BA5AF File Offset: 0x000B87AF
		[ConfigurationProperty("name")]
		public string Name
		{
			get
			{
				return (string)base[this.name];
			}
			set
			{
				base[this.name] = value;
			}
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x060028AD RID: 10413 RVA: 0x000BA5BE File Offset: 0x000B87BE
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x060028AE RID: 10414 RVA: 0x000BA5C6 File Offset: 0x000B87C6
		internal string Key
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x0400225E RID: 8798
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x0400225F RID: 8799
		private readonly ConfigurationProperty name = new ConfigurationProperty("name", typeof(string), null, ConfigurationPropertyOptions.IsRequired);
	}
}
