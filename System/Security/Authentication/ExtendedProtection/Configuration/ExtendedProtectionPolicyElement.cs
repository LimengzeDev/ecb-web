using System;
using System.Collections.Generic;
using System.Configuration;

namespace System.Security.Authentication.ExtendedProtection.Configuration
{
	// Token: 0x02000449 RID: 1097
	public sealed class ExtendedProtectionPolicyElement : ConfigurationElement
	{
		// Token: 0x06002894 RID: 10388 RVA: 0x000BA2D4 File Offset: 0x000B84D4
		public ExtendedProtectionPolicyElement()
		{
			this.properties.Add(this.policyEnforcement);
			this.properties.Add(this.protectionScenario);
			this.properties.Add(this.customServiceNames);
		}

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06002895 RID: 10389 RVA: 0x000BA387 File Offset: 0x000B8587
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x06002896 RID: 10390 RVA: 0x000BA38F File Offset: 0x000B858F
		// (set) Token: 0x06002897 RID: 10391 RVA: 0x000BA3A2 File Offset: 0x000B85A2
		[ConfigurationProperty("policyEnforcement")]
		public PolicyEnforcement PolicyEnforcement
		{
			get
			{
				return (PolicyEnforcement)base[this.policyEnforcement];
			}
			set
			{
				base[this.policyEnforcement] = value;
			}
		}

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x06002898 RID: 10392 RVA: 0x000BA3B6 File Offset: 0x000B85B6
		// (set) Token: 0x06002899 RID: 10393 RVA: 0x000BA3C9 File Offset: 0x000B85C9
		[ConfigurationProperty("protectionScenario", DefaultValue = ProtectionScenario.TransportSelected)]
		public ProtectionScenario ProtectionScenario
		{
			get
			{
				return (ProtectionScenario)base[this.protectionScenario];
			}
			set
			{
				base[this.protectionScenario] = value;
			}
		}

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x0600289A RID: 10394 RVA: 0x000BA3DD File Offset: 0x000B85DD
		[ConfigurationProperty("customServiceNames")]
		public ServiceNameElementCollection CustomServiceNames
		{
			get
			{
				return (ServiceNameElementCollection)base[this.customServiceNames];
			}
		}

		// Token: 0x0600289B RID: 10395 RVA: 0x000BA3F0 File Offset: 0x000B85F0
		public ExtendedProtectionPolicy BuildPolicy()
		{
			if (this.PolicyEnforcement == PolicyEnforcement.Never)
			{
				return new ExtendedProtectionPolicy(PolicyEnforcement.Never);
			}
			ServiceNameCollection serviceNameCollection = null;
			ServiceNameElementCollection serviceNameElementCollection = this.CustomServiceNames;
			if (serviceNameElementCollection != null && serviceNameElementCollection.Count > 0)
			{
				List<string> list = new List<string>(serviceNameElementCollection.Count);
				foreach (object obj in serviceNameElementCollection)
				{
					ServiceNameElement serviceNameElement = (ServiceNameElement)obj;
					list.Add(serviceNameElement.Name);
				}
				serviceNameCollection = new ServiceNameCollection(list);
			}
			return new ExtendedProtectionPolicy(this.PolicyEnforcement, this.ProtectionScenario, serviceNameCollection);
		}

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x0600289C RID: 10396 RVA: 0x000BA498 File Offset: 0x000B8698
		private static PolicyEnforcement DefaultPolicyEnforcement
		{
			get
			{
				return PolicyEnforcement.Never;
			}
		}

		// Token: 0x0400225A RID: 8794
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x0400225B RID: 8795
		private readonly ConfigurationProperty policyEnforcement = new ConfigurationProperty("policyEnforcement", typeof(PolicyEnforcement), ExtendedProtectionPolicyElement.DefaultPolicyEnforcement, ConfigurationPropertyOptions.None);

		// Token: 0x0400225C RID: 8796
		private readonly ConfigurationProperty protectionScenario = new ConfigurationProperty("protectionScenario", typeof(ProtectionScenario), ProtectionScenario.TransportSelected, ConfigurationPropertyOptions.None);

		// Token: 0x0400225D RID: 8797
		private readonly ConfigurationProperty customServiceNames = new ConfigurationProperty("customServiceNames", typeof(ServiceNameElementCollection), null, ConfigurationPropertyOptions.None);
	}
}
