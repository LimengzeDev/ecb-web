using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006E2 RID: 1762
	public sealed class FullTrustAssembliesSection : ConfigurationSection
	{
		// Token: 0x060054C8 RID: 21704 RVA: 0x00128676 File Offset: 0x00126876
		static FullTrustAssembliesSection()
		{
			FullTrustAssembliesSection._properties = new ConfigurationPropertyCollection();
			FullTrustAssembliesSection._properties.Add(FullTrustAssembliesSection._propFullTrustAssemblies);
		}

		// Token: 0x1700182E RID: 6190
		// (get) Token: 0x060054CA RID: 21706 RVA: 0x001286A8 File Offset: 0x001268A8
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FullTrustAssembliesSection._properties;
			}
		}

		// Token: 0x1700182F RID: 6191
		// (get) Token: 0x060054CB RID: 21707 RVA: 0x001286AF File Offset: 0x001268AF
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public FullTrustAssemblyCollection FullTrustAssemblies
		{
			get
			{
				return this.GetFullTrustAssembliesCollection();
			}
		}

		// Token: 0x060054CC RID: 21708 RVA: 0x001286B7 File Offset: 0x001268B7
		private FullTrustAssemblyCollection GetFullTrustAssembliesCollection()
		{
			return (FullTrustAssemblyCollection)base[FullTrustAssembliesSection._propFullTrustAssemblies];
		}

		// Token: 0x04002C79 RID: 11385
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002C7A RID: 11386
		private static readonly ConfigurationProperty _propFullTrustAssemblies = new ConfigurationProperty(null, typeof(FullTrustAssemblyCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
