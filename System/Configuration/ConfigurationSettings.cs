using System;
using System.Collections.Specialized;

namespace System.Configuration
{
	// Token: 0x02000083 RID: 131
	public sealed class ConfigurationSettings
	{
		// Token: 0x06000522 RID: 1314 RVA: 0x0002142F File Offset: 0x0001F62F
		private ConfigurationSettings()
		{
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x00021437 File Offset: 0x0001F637
		[Obsolete("This method is obsolete, it has been replaced by System.Configuration!System.Configuration.ConfigurationManager.AppSettings")]
		public static NameValueCollection AppSettings
		{
			get
			{
				return ConfigurationManager.AppSettings;
			}
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0002143E File Offset: 0x0001F63E
		[Obsolete("This method is obsolete, it has been replaced by System.Configuration!System.Configuration.ConfigurationManager.GetSection")]
		public static object GetConfig(string sectionName)
		{
			return ConfigurationManager.GetSection(sectionName);
		}
	}
}
