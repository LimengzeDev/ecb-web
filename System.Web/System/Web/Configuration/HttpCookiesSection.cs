using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006F7 RID: 1783
	public sealed class HttpCookiesSection : ConfigurationSection
	{
		// Token: 0x0600561C RID: 22044 RVA: 0x0012DDBC File Offset: 0x0012BFBC
		static HttpCookiesSection()
		{
			HttpCookiesSection._properties = new ConfigurationPropertyCollection();
			HttpCookiesSection._properties.Add(HttpCookiesSection._propHttpOnlyCookies);
			HttpCookiesSection._properties.Add(HttpCookiesSection._propRequireSSL);
			HttpCookiesSection._properties.Add(HttpCookiesSection._propDomain);
			HttpCookiesSection._properties.Add(HttpCookiesSection._propSameSite);
		}

		// Token: 0x170018D6 RID: 6358
		// (get) Token: 0x0600561E RID: 22046 RVA: 0x0012DE94 File Offset: 0x0012C094
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpCookiesSection._properties;
			}
		}

		// Token: 0x170018D7 RID: 6359
		// (get) Token: 0x0600561F RID: 22047 RVA: 0x0012DE9B File Offset: 0x0012C09B
		// (set) Token: 0x06005620 RID: 22048 RVA: 0x0012DEAD File Offset: 0x0012C0AD
		[ConfigurationProperty("httpOnlyCookies", DefaultValue = false)]
		public bool HttpOnlyCookies
		{
			get
			{
				return (bool)base[HttpCookiesSection._propHttpOnlyCookies];
			}
			set
			{
				base[HttpCookiesSection._propHttpOnlyCookies] = value;
			}
		}

		// Token: 0x170018D8 RID: 6360
		// (get) Token: 0x06005621 RID: 22049 RVA: 0x0012DEC0 File Offset: 0x0012C0C0
		// (set) Token: 0x06005622 RID: 22050 RVA: 0x0012DED2 File Offset: 0x0012C0D2
		[ConfigurationProperty("requireSSL", DefaultValue = false)]
		public bool RequireSSL
		{
			get
			{
				return (bool)base[HttpCookiesSection._propRequireSSL];
			}
			set
			{
				base[HttpCookiesSection._propRequireSSL] = value;
			}
		}

		// Token: 0x170018D9 RID: 6361
		// (get) Token: 0x06005623 RID: 22051 RVA: 0x0012DEE5 File Offset: 0x0012C0E5
		// (set) Token: 0x06005624 RID: 22052 RVA: 0x0012DEF7 File Offset: 0x0012C0F7
		[ConfigurationProperty("domain", DefaultValue = "")]
		public string Domain
		{
			get
			{
				return (string)base[HttpCookiesSection._propDomain];
			}
			set
			{
				base[HttpCookiesSection._propDomain] = value;
			}
		}

		// Token: 0x170018DA RID: 6362
		// (get) Token: 0x06005625 RID: 22053 RVA: 0x0012DF05 File Offset: 0x0012C105
		// (set) Token: 0x06005626 RID: 22054 RVA: 0x0012DF17 File Offset: 0x0012C117
		[ConfigurationProperty("sameSite", DefaultValue = (SameSiteMode)(-1))]
		public SameSiteMode SameSite
		{
			get
			{
				return (SameSiteMode)base[HttpCookiesSection._propSameSite];
			}
			set
			{
				base[HttpCookiesSection._propSameSite] = value;
			}
		}

		// Token: 0x04002DC0 RID: 11712
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002DC1 RID: 11713
		private static readonly ConfigurationProperty _propHttpOnlyCookies = new ConfigurationProperty("httpOnlyCookies", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002DC2 RID: 11714
		private static readonly ConfigurationProperty _propRequireSSL = new ConfigurationProperty("requireSSL", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002DC3 RID: 11715
		private static readonly ConfigurationProperty _propDomain = new ConfigurationProperty("domain", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002DC4 RID: 11716
		private static readonly ConfigurationProperty _propSameSite = new ConfigurationProperty("sameSite", typeof(SameSiteMode), (SameSiteMode)(-1), new SameSiteConverter(), null, ConfigurationPropertyOptions.None);
	}
}
