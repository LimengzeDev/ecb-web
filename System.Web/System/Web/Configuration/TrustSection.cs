using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000766 RID: 1894
	public sealed class TrustSection : ConfigurationSection
	{
		// Token: 0x06005B58 RID: 23384 RVA: 0x0013CDCC File Offset: 0x0013AFCC
		static TrustSection()
		{
			TrustSection._properties = new ConfigurationPropertyCollection();
			TrustSection._properties.Add(TrustSection._propLevel);
			TrustSection._properties.Add(TrustSection._propOriginUrl);
			TrustSection._properties.Add(TrustSection._propProcessRequestInApplicationTrust);
			TrustSection._properties.Add(TrustSection._propLegacyCasModel);
			TrustSection._properties.Add(TrustSection._propPermissionSetName);
			TrustSection._properties.Add(TrustSection._propHostSecurityPolicyResolverType);
		}

		// Token: 0x17001AC0 RID: 6848
		// (get) Token: 0x06005B5A RID: 23386 RVA: 0x0013CEFF File Offset: 0x0013B0FF
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TrustSection._properties;
			}
		}

		// Token: 0x17001AC1 RID: 6849
		// (get) Token: 0x06005B5B RID: 23387 RVA: 0x0013CF06 File Offset: 0x0013B106
		// (set) Token: 0x06005B5C RID: 23388 RVA: 0x0013CF18 File Offset: 0x0013B118
		[ConfigurationProperty("level", IsRequired = true, DefaultValue = "Full")]
		[StringValidator(MinLength = 1)]
		public string Level
		{
			get
			{
				return (string)base[TrustSection._propLevel];
			}
			set
			{
				base[TrustSection._propLevel] = value;
			}
		}

		// Token: 0x17001AC2 RID: 6850
		// (get) Token: 0x06005B5D RID: 23389 RVA: 0x0013CF26 File Offset: 0x0013B126
		// (set) Token: 0x06005B5E RID: 23390 RVA: 0x0013CF38 File Offset: 0x0013B138
		[ConfigurationProperty("originUrl", DefaultValue = "")]
		public string OriginUrl
		{
			get
			{
				return (string)base[TrustSection._propOriginUrl];
			}
			set
			{
				base[TrustSection._propOriginUrl] = value;
			}
		}

		// Token: 0x17001AC3 RID: 6851
		// (get) Token: 0x06005B5F RID: 23391 RVA: 0x0013CF46 File Offset: 0x0013B146
		// (set) Token: 0x06005B60 RID: 23392 RVA: 0x0013CF58 File Offset: 0x0013B158
		[ConfigurationProperty("processRequestInApplicationTrust", DefaultValue = true)]
		public bool ProcessRequestInApplicationTrust
		{
			get
			{
				return (bool)base[TrustSection._propProcessRequestInApplicationTrust];
			}
			set
			{
				base[TrustSection._propProcessRequestInApplicationTrust] = value;
			}
		}

		// Token: 0x17001AC4 RID: 6852
		// (get) Token: 0x06005B61 RID: 23393 RVA: 0x0013CF6B File Offset: 0x0013B16B
		// (set) Token: 0x06005B62 RID: 23394 RVA: 0x0013CF7D File Offset: 0x0013B17D
		[ConfigurationProperty("legacyCasModel", DefaultValue = false)]
		public bool LegacyCasModel
		{
			get
			{
				return (bool)base[TrustSection._propLegacyCasModel];
			}
			set
			{
				base[TrustSection._propLegacyCasModel] = value;
			}
		}

		// Token: 0x17001AC5 RID: 6853
		// (get) Token: 0x06005B63 RID: 23395 RVA: 0x0013CF90 File Offset: 0x0013B190
		// (set) Token: 0x06005B64 RID: 23396 RVA: 0x0013CFA2 File Offset: 0x0013B1A2
		[ConfigurationProperty("permissionSetName", DefaultValue = "ASP.Net")]
		public string PermissionSetName
		{
			get
			{
				return (string)base[TrustSection._propPermissionSetName];
			}
			set
			{
				base[TrustSection._propPermissionSetName] = value;
			}
		}

		// Token: 0x17001AC6 RID: 6854
		// (get) Token: 0x06005B65 RID: 23397 RVA: 0x0013CFB0 File Offset: 0x0013B1B0
		// (set) Token: 0x06005B66 RID: 23398 RVA: 0x0013CFC2 File Offset: 0x0013B1C2
		[ConfigurationProperty("hostSecurityPolicyResolverType", DefaultValue = "")]
		public string HostSecurityPolicyResolverType
		{
			get
			{
				return (string)base[TrustSection._propHostSecurityPolicyResolverType];
			}
			set
			{
				base[TrustSection._propHostSecurityPolicyResolverType] = value;
			}
		}

		// Token: 0x0400302D RID: 12333
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x0400302E RID: 12334
		private static readonly ConfigurationProperty _propLevel = new ConfigurationProperty("level", typeof(string), "Full", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x0400302F RID: 12335
		private static readonly ConfigurationProperty _propOriginUrl = new ConfigurationProperty("originUrl", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04003030 RID: 12336
		private static readonly ConfigurationProperty _propProcessRequestInApplicationTrust = new ConfigurationProperty("processRequestInApplicationTrust", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04003031 RID: 12337
		private static readonly ConfigurationProperty _propLegacyCasModel = new ConfigurationProperty("legacyCasModel", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04003032 RID: 12338
		private static readonly ConfigurationProperty _propPermissionSetName = new ConfigurationProperty("permissionSetName", typeof(string), "ASP.Net", ConfigurationPropertyOptions.None);

		// Token: 0x04003033 RID: 12339
		private static readonly ConfigurationProperty _propHostSecurityPolicyResolverType = new ConfigurationProperty("hostSecurityPolicyResolverType", typeof(string), string.Empty, ConfigurationPropertyOptions.None);
	}
}
