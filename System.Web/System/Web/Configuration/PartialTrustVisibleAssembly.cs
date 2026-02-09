using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000725 RID: 1829
	public sealed class PartialTrustVisibleAssembly : ConfigurationElement
	{
		// Token: 0x0600583A RID: 22586 RVA: 0x00134BB0 File Offset: 0x00132DB0
		static PartialTrustVisibleAssembly()
		{
			PartialTrustVisibleAssembly._properties = new ConfigurationPropertyCollection();
			PartialTrustVisibleAssembly._properties.Add(PartialTrustVisibleAssembly._propAssemblyName);
			PartialTrustVisibleAssembly._properties.Add(PartialTrustVisibleAssembly._propPublicKey);
		}

		// Token: 0x0600583B RID: 22587 RVA: 0x00117C72 File Offset: 0x00115E72
		internal PartialTrustVisibleAssembly()
		{
		}

		// Token: 0x0600583C RID: 22588 RVA: 0x00134C27 File Offset: 0x00132E27
		public PartialTrustVisibleAssembly(string assemblyName, string publicKey)
		{
			this.AssemblyName = assemblyName;
			this.PublicKey = publicKey;
		}

		// Token: 0x17001983 RID: 6531
		// (get) Token: 0x0600583D RID: 22589 RVA: 0x00134C3D File Offset: 0x00132E3D
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return PartialTrustVisibleAssembly._properties;
			}
		}

		// Token: 0x17001984 RID: 6532
		// (get) Token: 0x0600583E RID: 22590 RVA: 0x00134C44 File Offset: 0x00132E44
		// (set) Token: 0x0600583F RID: 22591 RVA: 0x00134C56 File Offset: 0x00132E56
		[ConfigurationProperty("assemblyName", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string AssemblyName
		{
			get
			{
				return (string)base[PartialTrustVisibleAssembly._propAssemblyName];
			}
			set
			{
				base[PartialTrustVisibleAssembly._propAssemblyName] = value;
			}
		}

		// Token: 0x17001985 RID: 6533
		// (get) Token: 0x06005840 RID: 22592 RVA: 0x00134C64 File Offset: 0x00132E64
		// (set) Token: 0x06005841 RID: 22593 RVA: 0x00134C76 File Offset: 0x00132E76
		[ConfigurationProperty("publicKey", IsRequired = true, IsKey = false, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string PublicKey
		{
			get
			{
				return (string)base[PartialTrustVisibleAssembly._propPublicKey];
			}
			set
			{
				base[PartialTrustVisibleAssembly._propPublicKey] = value;
			}
		}

		// Token: 0x04002EE3 RID: 12003
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002EE4 RID: 12004
		private static readonly ConfigurationProperty _propAssemblyName = new ConfigurationProperty("assemblyName", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002EE5 RID: 12005
		private static readonly ConfigurationProperty _propPublicKey = new ConfigurationProperty("publicKey", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);
	}
}
