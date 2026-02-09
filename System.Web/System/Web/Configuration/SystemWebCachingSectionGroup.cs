using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000759 RID: 1881
	public sealed class SystemWebCachingSectionGroup : ConfigurationSectionGroup
	{
		// Token: 0x17001A6D RID: 6765
		// (get) Token: 0x06005AB5 RID: 23221 RVA: 0x0013B93C File Offset: 0x00139B3C
		[ConfigurationProperty("cache")]
		public CacheSection Cache
		{
			get
			{
				return (CacheSection)base.Sections["cache"];
			}
		}

		// Token: 0x17001A6E RID: 6766
		// (get) Token: 0x06005AB6 RID: 23222 RVA: 0x0013B953 File Offset: 0x00139B53
		[ConfigurationProperty("outputCache")]
		public OutputCacheSection OutputCache
		{
			get
			{
				return (OutputCacheSection)base.Sections["outputCache"];
			}
		}

		// Token: 0x17001A6F RID: 6767
		// (get) Token: 0x06005AB7 RID: 23223 RVA: 0x0013B96A File Offset: 0x00139B6A
		[ConfigurationProperty("outputCacheSettings")]
		public OutputCacheSettingsSection OutputCacheSettings
		{
			get
			{
				return (OutputCacheSettingsSection)base.Sections["outputCacheSettings"];
			}
		}

		// Token: 0x17001A70 RID: 6768
		// (get) Token: 0x06005AB8 RID: 23224 RVA: 0x0013B981 File Offset: 0x00139B81
		[ConfigurationProperty("sqlCacheDependency")]
		public SqlCacheDependencySection SqlCacheDependency
		{
			get
			{
				return (SqlCacheDependencySection)base.Sections["sqlCacheDependency"];
			}
		}
	}
}
