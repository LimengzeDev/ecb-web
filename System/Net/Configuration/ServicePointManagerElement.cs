using System;
using System.Configuration;
using System.Net.Security;

namespace System.Net.Configuration
{
	// Token: 0x02000341 RID: 833
	public sealed class ServicePointManagerElement : ConfigurationElement
	{
		// Token: 0x06001DD5 RID: 7637 RVA: 0x0008C85C File Offset: 0x0008AA5C
		public ServicePointManagerElement()
		{
			this.properties.Add(this.checkCertificateName);
			this.properties.Add(this.checkCertificateRevocationList);
			this.properties.Add(this.dnsRefreshTimeout);
			this.properties.Add(this.enableDnsRoundRobin);
			this.properties.Add(this.encryptionPolicy);
			this.properties.Add(this.expect100Continue);
			this.properties.Add(this.useNagleAlgorithm);
		}

		// Token: 0x06001DD6 RID: 7638 RVA: 0x0008C9E4 File Offset: 0x0008ABE4
		protected override void PostDeserialize()
		{
			if (base.EvaluationContext.IsMachineLevel)
			{
				return;
			}
			PropertyInformation[] array = new PropertyInformation[]
			{
				base.ElementInformation.Properties["checkCertificateName"],
				base.ElementInformation.Properties["checkCertificateRevocationList"]
			};
			foreach (PropertyInformation propertyInformation in array)
			{
				if (propertyInformation.ValueOrigin == PropertyValueOrigin.SetHere)
				{
					try
					{
						ExceptionHelper.UnmanagedPermission.Demand();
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
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06001DD7 RID: 7639 RVA: 0x0008CA94 File Offset: 0x0008AC94
		// (set) Token: 0x06001DD8 RID: 7640 RVA: 0x0008CAA7 File Offset: 0x0008ACA7
		[ConfigurationProperty("checkCertificateName", DefaultValue = true)]
		public bool CheckCertificateName
		{
			get
			{
				return (bool)base[this.checkCertificateName];
			}
			set
			{
				base[this.checkCertificateName] = value;
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06001DD9 RID: 7641 RVA: 0x0008CABB File Offset: 0x0008ACBB
		// (set) Token: 0x06001DDA RID: 7642 RVA: 0x0008CACE File Offset: 0x0008ACCE
		[ConfigurationProperty("checkCertificateRevocationList", DefaultValue = false)]
		public bool CheckCertificateRevocationList
		{
			get
			{
				return (bool)base[this.checkCertificateRevocationList];
			}
			set
			{
				base[this.checkCertificateRevocationList] = value;
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06001DDB RID: 7643 RVA: 0x0008CAE2 File Offset: 0x0008ACE2
		// (set) Token: 0x06001DDC RID: 7644 RVA: 0x0008CAF5 File Offset: 0x0008ACF5
		[ConfigurationProperty("dnsRefreshTimeout", DefaultValue = 120000)]
		public int DnsRefreshTimeout
		{
			get
			{
				return (int)base[this.dnsRefreshTimeout];
			}
			set
			{
				base[this.dnsRefreshTimeout] = value;
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06001DDD RID: 7645 RVA: 0x0008CB09 File Offset: 0x0008AD09
		// (set) Token: 0x06001DDE RID: 7646 RVA: 0x0008CB1C File Offset: 0x0008AD1C
		[ConfigurationProperty("enableDnsRoundRobin", DefaultValue = false)]
		public bool EnableDnsRoundRobin
		{
			get
			{
				return (bool)base[this.enableDnsRoundRobin];
			}
			set
			{
				base[this.enableDnsRoundRobin] = value;
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06001DDF RID: 7647 RVA: 0x0008CB30 File Offset: 0x0008AD30
		// (set) Token: 0x06001DE0 RID: 7648 RVA: 0x0008CB43 File Offset: 0x0008AD43
		[ConfigurationProperty("encryptionPolicy", DefaultValue = EncryptionPolicy.RequireEncryption)]
		public EncryptionPolicy EncryptionPolicy
		{
			get
			{
				return (EncryptionPolicy)base[this.encryptionPolicy];
			}
			set
			{
				base[this.encryptionPolicy] = value;
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06001DE1 RID: 7649 RVA: 0x0008CB57 File Offset: 0x0008AD57
		// (set) Token: 0x06001DE2 RID: 7650 RVA: 0x0008CB6A File Offset: 0x0008AD6A
		[ConfigurationProperty("expect100Continue", DefaultValue = true)]
		public bool Expect100Continue
		{
			get
			{
				return (bool)base[this.expect100Continue];
			}
			set
			{
				base[this.expect100Continue] = value;
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06001DE3 RID: 7651 RVA: 0x0008CB7E File Offset: 0x0008AD7E
		// (set) Token: 0x06001DE4 RID: 7652 RVA: 0x0008CB91 File Offset: 0x0008AD91
		[ConfigurationProperty("useNagleAlgorithm", DefaultValue = true)]
		public bool UseNagleAlgorithm
		{
			get
			{
				return (bool)base[this.useNagleAlgorithm];
			}
			set
			{
				base[this.useNagleAlgorithm] = value;
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06001DE5 RID: 7653 RVA: 0x0008CBA5 File Offset: 0x0008ADA5
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04001C6F RID: 7279
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C70 RID: 7280
		private readonly ConfigurationProperty checkCertificateName = new ConfigurationProperty("checkCertificateName", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04001C71 RID: 7281
		private readonly ConfigurationProperty checkCertificateRevocationList = new ConfigurationProperty("checkCertificateRevocationList", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04001C72 RID: 7282
		private readonly ConfigurationProperty dnsRefreshTimeout = new ConfigurationProperty("dnsRefreshTimeout", typeof(int), 120000, null, new TimeoutValidator(true), ConfigurationPropertyOptions.None);

		// Token: 0x04001C73 RID: 7283
		private readonly ConfigurationProperty enableDnsRoundRobin = new ConfigurationProperty("enableDnsRoundRobin", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04001C74 RID: 7284
		private readonly ConfigurationProperty encryptionPolicy = new ConfigurationProperty("encryptionPolicy", typeof(EncryptionPolicy), EncryptionPolicy.RequireEncryption, ConfigurationPropertyOptions.None);

		// Token: 0x04001C75 RID: 7285
		private readonly ConfigurationProperty expect100Continue = new ConfigurationProperty("expect100Continue", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04001C76 RID: 7286
		private readonly ConfigurationProperty useNagleAlgorithm = new ConfigurationProperty("useNagleAlgorithm", typeof(bool), true, ConfigurationPropertyOptions.None);
	}
}
