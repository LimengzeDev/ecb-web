using System;
using System.Configuration;
using System.Net.Mail;

namespace System.Net.Configuration
{
	// Token: 0x02000344 RID: 836
	public sealed class SmtpNetworkElement : ConfigurationElement
	{
		// Token: 0x06001DF8 RID: 7672 RVA: 0x0008CE5C File Offset: 0x0008B05C
		public SmtpNetworkElement()
		{
			this.properties.Add(this.defaultCredentials);
			this.properties.Add(this.host);
			this.properties.Add(this.clientDomain);
			this.properties.Add(this.password);
			this.properties.Add(this.port);
			this.properties.Add(this.userName);
			this.properties.Add(this.targetName);
			this.properties.Add(this.enableSsl);
		}

		// Token: 0x06001DF9 RID: 7673 RVA: 0x0008D000 File Offset: 0x0008B200
		protected override void PostDeserialize()
		{
			if (base.EvaluationContext.IsMachineLevel)
			{
				return;
			}
			PropertyInformation propertyInformation = base.ElementInformation.Properties["port"];
			if (propertyInformation.ValueOrigin == PropertyValueOrigin.SetHere && (int)propertyInformation.Value != (int)propertyInformation.DefaultValue)
			{
				try
				{
					new SmtpPermission(SmtpAccess.ConnectToUnrestrictedPort).Demand();
				}
				catch (Exception inner)
				{
					throw new ConfigurationErrorsException(SR.GetString("net_config_property_permission", new object[]
					{
						propertyInformation.Name
					}), inner);
				}
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06001DFA RID: 7674 RVA: 0x0008D090 File Offset: 0x0008B290
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06001DFB RID: 7675 RVA: 0x0008D098 File Offset: 0x0008B298
		// (set) Token: 0x06001DFC RID: 7676 RVA: 0x0008D0AB File Offset: 0x0008B2AB
		[ConfigurationProperty("defaultCredentials", DefaultValue = false)]
		public bool DefaultCredentials
		{
			get
			{
				return (bool)base[this.defaultCredentials];
			}
			set
			{
				base[this.defaultCredentials] = value;
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06001DFD RID: 7677 RVA: 0x0008D0BF File Offset: 0x0008B2BF
		// (set) Token: 0x06001DFE RID: 7678 RVA: 0x0008D0D2 File Offset: 0x0008B2D2
		[ConfigurationProperty("host")]
		public string Host
		{
			get
			{
				return (string)base[this.host];
			}
			set
			{
				base[this.host] = value;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06001DFF RID: 7679 RVA: 0x0008D0E1 File Offset: 0x0008B2E1
		// (set) Token: 0x06001E00 RID: 7680 RVA: 0x0008D0F4 File Offset: 0x0008B2F4
		[ConfigurationProperty("targetName")]
		public string TargetName
		{
			get
			{
				return (string)base[this.targetName];
			}
			set
			{
				base[this.targetName] = value;
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06001E01 RID: 7681 RVA: 0x0008D103 File Offset: 0x0008B303
		// (set) Token: 0x06001E02 RID: 7682 RVA: 0x0008D116 File Offset: 0x0008B316
		[ConfigurationProperty("clientDomain")]
		public string ClientDomain
		{
			get
			{
				return (string)base[this.clientDomain];
			}
			set
			{
				base[this.clientDomain] = value;
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06001E03 RID: 7683 RVA: 0x0008D125 File Offset: 0x0008B325
		// (set) Token: 0x06001E04 RID: 7684 RVA: 0x0008D138 File Offset: 0x0008B338
		[ConfigurationProperty("password")]
		public string Password
		{
			get
			{
				return (string)base[this.password];
			}
			set
			{
				base[this.password] = value;
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06001E05 RID: 7685 RVA: 0x0008D147 File Offset: 0x0008B347
		// (set) Token: 0x06001E06 RID: 7686 RVA: 0x0008D15A File Offset: 0x0008B35A
		[ConfigurationProperty("port", DefaultValue = 25)]
		public int Port
		{
			get
			{
				return (int)base[this.port];
			}
			set
			{
				base[this.port] = value;
			}
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06001E07 RID: 7687 RVA: 0x0008D16E File Offset: 0x0008B36E
		// (set) Token: 0x06001E08 RID: 7688 RVA: 0x0008D181 File Offset: 0x0008B381
		[ConfigurationProperty("userName")]
		public string UserName
		{
			get
			{
				return (string)base[this.userName];
			}
			set
			{
				base[this.userName] = value;
			}
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06001E09 RID: 7689 RVA: 0x0008D190 File Offset: 0x0008B390
		// (set) Token: 0x06001E0A RID: 7690 RVA: 0x0008D1A3 File Offset: 0x0008B3A3
		[ConfigurationProperty("enableSsl", DefaultValue = false)]
		public bool EnableSsl
		{
			get
			{
				return (bool)base[this.enableSsl];
			}
			set
			{
				base[this.enableSsl] = value;
			}
		}

		// Token: 0x04001C83 RID: 7299
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C84 RID: 7300
		private readonly ConfigurationProperty defaultCredentials = new ConfigurationProperty("defaultCredentials", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04001C85 RID: 7301
		private readonly ConfigurationProperty host = new ConfigurationProperty("host", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C86 RID: 7302
		private readonly ConfigurationProperty clientDomain = new ConfigurationProperty("clientDomain", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C87 RID: 7303
		private readonly ConfigurationProperty password = new ConfigurationProperty("password", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C88 RID: 7304
		private readonly ConfigurationProperty port = new ConfigurationProperty("port", typeof(int), 25, null, new IntegerValidator(1, 65535), ConfigurationPropertyOptions.None);

		// Token: 0x04001C89 RID: 7305
		private readonly ConfigurationProperty userName = new ConfigurationProperty("userName", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C8A RID: 7306
		private readonly ConfigurationProperty targetName = new ConfigurationProperty("targetName", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C8B RID: 7307
		private readonly ConfigurationProperty enableSsl = new ConfigurationProperty("enableSsl", typeof(bool), false, ConfigurationPropertyOptions.None);
	}
}
