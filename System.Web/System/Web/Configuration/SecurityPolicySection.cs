using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x0200074E RID: 1870
	public sealed class SecurityPolicySection : ConfigurationSection
	{
		// Token: 0x06005A39 RID: 23097 RVA: 0x0013A59C File Offset: 0x0013879C
		static SecurityPolicySection()
		{
			SecurityPolicySection._properties = new ConfigurationPropertyCollection();
			SecurityPolicySection._properties.Add(SecurityPolicySection._propTrustLevels);
		}

		// Token: 0x17001A34 RID: 6708
		// (get) Token: 0x06005A3B RID: 23099 RVA: 0x0013A5CE File Offset: 0x001387CE
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SecurityPolicySection._properties;
			}
		}

		// Token: 0x17001A35 RID: 6709
		// (get) Token: 0x06005A3C RID: 23100 RVA: 0x0013A5D5 File Offset: 0x001387D5
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public TrustLevelCollection TrustLevels
		{
			get
			{
				return (TrustLevelCollection)base[SecurityPolicySection._propTrustLevels];
			}
		}

		// Token: 0x04002FC3 RID: 12227
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002FC4 RID: 12228
		private static readonly ConfigurationProperty _propTrustLevels = new ConfigurationProperty(null, typeof(TrustLevelCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
