using System;
using System.Configuration;

namespace System.Xml.Serialization.Configuration
{
	// Token: 0x020001D2 RID: 466
	public sealed class XmlSerializerSection : ConfigurationSection
	{
		// Token: 0x06001F73 RID: 8051 RVA: 0x000AACE0 File Offset: 0x000A8EE0
		public XmlSerializerSection()
		{
			this.properties.Add(this.checkDeserializeAdvances);
			this.properties.Add(this.tempFilesLocation);
			this.properties.Add(this.useLegacySerializerGeneration);
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06001F74 RID: 8052 RVA: 0x000AAD95 File Offset: 0x000A8F95
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06001F75 RID: 8053 RVA: 0x000AAD9D File Offset: 0x000A8F9D
		// (set) Token: 0x06001F76 RID: 8054 RVA: 0x000AADB0 File Offset: 0x000A8FB0
		[ConfigurationProperty("checkDeserializeAdvances", DefaultValue = false)]
		public bool CheckDeserializeAdvances
		{
			get
			{
				return (bool)base[this.checkDeserializeAdvances];
			}
			set
			{
				base[this.checkDeserializeAdvances] = value;
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06001F77 RID: 8055 RVA: 0x000AADC4 File Offset: 0x000A8FC4
		// (set) Token: 0x06001F78 RID: 8056 RVA: 0x000AADD7 File Offset: 0x000A8FD7
		[ConfigurationProperty("tempFilesLocation", DefaultValue = null)]
		public string TempFilesLocation
		{
			get
			{
				return (string)base[this.tempFilesLocation];
			}
			set
			{
				base[this.tempFilesLocation] = value;
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06001F79 RID: 8057 RVA: 0x000AADE6 File Offset: 0x000A8FE6
		// (set) Token: 0x06001F7A RID: 8058 RVA: 0x000AADF9 File Offset: 0x000A8FF9
		[ConfigurationProperty("useLegacySerializerGeneration", DefaultValue = false)]
		public bool UseLegacySerializerGeneration
		{
			get
			{
				return (bool)base[this.useLegacySerializerGeneration];
			}
			set
			{
				base[this.useLegacySerializerGeneration] = value;
			}
		}

		// Token: 0x04000D41 RID: 3393
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04000D42 RID: 3394
		private readonly ConfigurationProperty checkDeserializeAdvances = new ConfigurationProperty("checkDeserializeAdvances", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04000D43 RID: 3395
		private readonly ConfigurationProperty tempFilesLocation = new ConfigurationProperty("tempFilesLocation", typeof(string), null, null, new RootedPathValidator(), ConfigurationPropertyOptions.None);

		// Token: 0x04000D44 RID: 3396
		private readonly ConfigurationProperty useLegacySerializerGeneration = new ConfigurationProperty("useLegacySerializerGeneration", typeof(bool), false, ConfigurationPropertyOptions.None);
	}
}
