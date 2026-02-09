using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006E3 RID: 1763
	public sealed class FullTrustAssembly : ConfigurationElement
	{
		// Token: 0x060054CD RID: 21709 RVA: 0x001286CC File Offset: 0x001268CC
		static FullTrustAssembly()
		{
			FullTrustAssembly._properties = new ConfigurationPropertyCollection();
			FullTrustAssembly._properties.Add(FullTrustAssembly._propAssemblyName);
			FullTrustAssembly._properties.Add(FullTrustAssembly._propVersion);
			FullTrustAssembly._properties.Add(FullTrustAssembly._propPublicKey);
		}

		// Token: 0x060054CE RID: 21710 RVA: 0x00117C72 File Offset: 0x00115E72
		internal FullTrustAssembly()
		{
		}

		// Token: 0x060054CF RID: 21711 RVA: 0x00128773 File Offset: 0x00126973
		public FullTrustAssembly(string assemblyName, string version, string publicKey)
		{
			this.AssemblyName = assemblyName;
			this.Version = version;
			this.PublicKey = publicKey;
		}

		// Token: 0x17001830 RID: 6192
		// (get) Token: 0x060054D0 RID: 21712 RVA: 0x00128790 File Offset: 0x00126990
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FullTrustAssembly._properties;
			}
		}

		// Token: 0x17001831 RID: 6193
		// (get) Token: 0x060054D1 RID: 21713 RVA: 0x00128797 File Offset: 0x00126997
		// (set) Token: 0x060054D2 RID: 21714 RVA: 0x001287A9 File Offset: 0x001269A9
		[ConfigurationProperty("assemblyName", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string AssemblyName
		{
			get
			{
				return (string)base[FullTrustAssembly._propAssemblyName];
			}
			set
			{
				base[FullTrustAssembly._propAssemblyName] = value;
			}
		}

		// Token: 0x17001832 RID: 6194
		// (get) Token: 0x060054D3 RID: 21715 RVA: 0x001287B7 File Offset: 0x001269B7
		// (set) Token: 0x060054D4 RID: 21716 RVA: 0x001287C9 File Offset: 0x001269C9
		[ConfigurationProperty("version", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Version
		{
			get
			{
				return (string)base[FullTrustAssembly._propVersion];
			}
			set
			{
				base[FullTrustAssembly._propVersion] = value;
			}
		}

		// Token: 0x17001833 RID: 6195
		// (get) Token: 0x060054D5 RID: 21717 RVA: 0x001287D7 File Offset: 0x001269D7
		// (set) Token: 0x060054D6 RID: 21718 RVA: 0x001287E9 File Offset: 0x001269E9
		[ConfigurationProperty("publicKey", IsRequired = true, IsKey = false, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string PublicKey
		{
			get
			{
				return (string)base[FullTrustAssembly._propPublicKey];
			}
			set
			{
				base[FullTrustAssembly._propPublicKey] = value;
			}
		}

		// Token: 0x04002C7B RID: 11387
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002C7C RID: 11388
		private static readonly ConfigurationProperty _propAssemblyName = new ConfigurationProperty("assemblyName", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002C7D RID: 11389
		private static readonly ConfigurationProperty _propVersion = new ConfigurationProperty("version", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002C7E RID: 11390
		private static readonly ConfigurationProperty _propPublicKey = new ConfigurationProperty("publicKey", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);
	}
}
