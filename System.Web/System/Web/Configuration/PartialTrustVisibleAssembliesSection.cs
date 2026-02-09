using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000724 RID: 1828
	public sealed class PartialTrustVisibleAssembliesSection : ConfigurationSection
	{
		// Token: 0x06005835 RID: 22581 RVA: 0x00134B5D File Offset: 0x00132D5D
		static PartialTrustVisibleAssembliesSection()
		{
			PartialTrustVisibleAssembliesSection._properties = new ConfigurationPropertyCollection();
			PartialTrustVisibleAssembliesSection._properties.Add(PartialTrustVisibleAssembliesSection._propPartialTrustVisibleAssemblies);
		}

		// Token: 0x17001981 RID: 6529
		// (get) Token: 0x06005837 RID: 22583 RVA: 0x00134B8F File Offset: 0x00132D8F
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return PartialTrustVisibleAssembliesSection._properties;
			}
		}

		// Token: 0x17001982 RID: 6530
		// (get) Token: 0x06005838 RID: 22584 RVA: 0x00134B96 File Offset: 0x00132D96
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public PartialTrustVisibleAssemblyCollection PartialTrustVisibleAssemblies
		{
			get
			{
				return this.GetPartialTrustVisibleAssembliesCollection();
			}
		}

		// Token: 0x06005839 RID: 22585 RVA: 0x00134B9E File Offset: 0x00132D9E
		private PartialTrustVisibleAssemblyCollection GetPartialTrustVisibleAssembliesCollection()
		{
			return (PartialTrustVisibleAssemblyCollection)base[PartialTrustVisibleAssembliesSection._propPartialTrustVisibleAssemblies];
		}

		// Token: 0x04002EE1 RID: 12001
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002EE2 RID: 12002
		private static readonly ConfigurationProperty _propPartialTrustVisibleAssemblies = new ConfigurationProperty(null, typeof(PartialTrustVisibleAssemblyCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
