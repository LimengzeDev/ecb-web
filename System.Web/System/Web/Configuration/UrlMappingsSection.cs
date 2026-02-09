using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x0200076A RID: 1898
	public sealed class UrlMappingsSection : ConfigurationSection
	{
		// Token: 0x06005B88 RID: 23432 RVA: 0x0013D1C0 File Offset: 0x0013B3C0
		static UrlMappingsSection()
		{
			UrlMappingsSection._properties = new ConfigurationPropertyCollection();
			UrlMappingsSection._properties.Add(UrlMappingsSection._propMappings);
			UrlMappingsSection._properties.Add(UrlMappingsSection._propEnabled);
		}

		// Token: 0x17001AD6 RID: 6870
		// (get) Token: 0x06005B89 RID: 23433 RVA: 0x0013D22C File Offset: 0x0013B42C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return UrlMappingsSection._properties;
			}
		}

		// Token: 0x17001AD7 RID: 6871
		// (get) Token: 0x06005B8A RID: 23434 RVA: 0x0013D233 File Offset: 0x0013B433
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public UrlMappingCollection UrlMappings
		{
			get
			{
				return (UrlMappingCollection)base[UrlMappingsSection._propMappings];
			}
		}

		// Token: 0x17001AD8 RID: 6872
		// (get) Token: 0x06005B8B RID: 23435 RVA: 0x0013D245 File Offset: 0x0013B445
		// (set) Token: 0x06005B8C RID: 23436 RVA: 0x0013D257 File Offset: 0x0013B457
		[ConfigurationProperty("enabled", DefaultValue = true)]
		public bool IsEnabled
		{
			get
			{
				return (bool)base[UrlMappingsSection._propEnabled];
			}
			set
			{
				base[UrlMappingsSection._propEnabled] = value;
			}
		}

		// Token: 0x06005B8D RID: 23437 RVA: 0x0013D26C File Offset: 0x0013B46C
		internal string HttpResolveMapping(string path)
		{
			string result = null;
			string name = UrlPath.MakeVirtualPathAppRelative(path);
			UrlMapping urlMapping = this.UrlMappings[name];
			if (urlMapping != null)
			{
				result = urlMapping.MappedUrl;
			}
			return result;
		}

		// Token: 0x04003039 RID: 12345
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x0400303A RID: 12346
		private static readonly ConfigurationProperty _propEnabled = new ConfigurationProperty("enabled", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x0400303B RID: 12347
		private static readonly ConfigurationProperty _propMappings = new ConfigurationProperty(null, typeof(UrlMappingCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
