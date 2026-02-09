using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x02000332 RID: 818
	public sealed class HttpListenerElement : ConfigurationElement
	{
		// Token: 0x06001D3E RID: 7486 RVA: 0x0008B37C File Offset: 0x0008957C
		static HttpListenerElement()
		{
			HttpListenerElement.properties = new ConfigurationPropertyCollection();
			HttpListenerElement.properties.Add(HttpListenerElement.unescapeRequestUrl);
			HttpListenerElement.properties.Add(HttpListenerElement.timeouts);
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06001D3F RID: 7487 RVA: 0x0008B3EC File Offset: 0x000895EC
		[ConfigurationProperty("unescapeRequestUrl", DefaultValue = true, IsRequired = false)]
		public bool UnescapeRequestUrl
		{
			get
			{
				return (bool)base[HttpListenerElement.unescapeRequestUrl];
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001D40 RID: 7488 RVA: 0x0008B3FE File Offset: 0x000895FE
		[ConfigurationProperty("timeouts")]
		public HttpListenerTimeoutsElement Timeouts
		{
			get
			{
				return (HttpListenerTimeoutsElement)base[HttpListenerElement.timeouts];
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06001D41 RID: 7489 RVA: 0x0008B410 File Offset: 0x00089610
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpListenerElement.properties;
			}
		}

		// Token: 0x04001C1A RID: 7194
		internal const bool UnescapeRequestUrlDefaultValue = true;

		// Token: 0x04001C1B RID: 7195
		private static ConfigurationPropertyCollection properties;

		// Token: 0x04001C1C RID: 7196
		private static readonly ConfigurationProperty unescapeRequestUrl = new ConfigurationProperty("unescapeRequestUrl", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04001C1D RID: 7197
		private static readonly ConfigurationProperty timeouts = new ConfigurationProperty("timeouts", typeof(HttpListenerTimeoutsElement), null, ConfigurationPropertyOptions.None);
	}
}
