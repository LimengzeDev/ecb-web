using System;
using System.ComponentModel;
using System.Configuration;
using System.Web.Security;

namespace System.Web.Configuration
{
	// Token: 0x02000743 RID: 1859
	public sealed class RoleManagerSection : ConfigurationSection
	{
		// Token: 0x060059A4 RID: 22948 RVA: 0x001391E0 File Offset: 0x001373E0
		static RoleManagerSection()
		{
			RoleManagerSection._properties = new ConfigurationPropertyCollection();
			RoleManagerSection._properties.Add(RoleManagerSection._propEnabled);
			RoleManagerSection._properties.Add(RoleManagerSection._propUseCookies);
			RoleManagerSection._properties.Add(RoleManagerSection._propCookieName);
			RoleManagerSection._properties.Add(RoleManagerSection._propCookieTimeout);
			RoleManagerSection._properties.Add(RoleManagerSection._propCookiePath);
			RoleManagerSection._properties.Add(RoleManagerSection._propCookieRequireSSL);
			RoleManagerSection._properties.Add(RoleManagerSection._propCookieSlidingExpiration);
			RoleManagerSection._properties.Add(RoleManagerSection._propCookieProtection);
			RoleManagerSection._properties.Add(RoleManagerSection._propDefaultProvider);
			RoleManagerSection._properties.Add(RoleManagerSection._propProviders);
			RoleManagerSection._properties.Add(RoleManagerSection._propCreatePersistentCookie);
			RoleManagerSection._properties.Add(RoleManagerSection._propDomain);
			RoleManagerSection._properties.Add(RoleManagerSection._propMaxCachedResults);
		}

		// Token: 0x170019EA RID: 6634
		// (get) Token: 0x060059A6 RID: 22950 RVA: 0x0013947F File Offset: 0x0013767F
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return RoleManagerSection._properties;
			}
		}

		// Token: 0x170019EB RID: 6635
		// (get) Token: 0x060059A7 RID: 22951 RVA: 0x00139486 File Offset: 0x00137686
		// (set) Token: 0x060059A8 RID: 22952 RVA: 0x00139498 File Offset: 0x00137698
		[ConfigurationProperty("enabled", DefaultValue = false)]
		public bool Enabled
		{
			get
			{
				return (bool)base[RoleManagerSection._propEnabled];
			}
			set
			{
				base[RoleManagerSection._propEnabled] = value;
			}
		}

		// Token: 0x170019EC RID: 6636
		// (get) Token: 0x060059A9 RID: 22953 RVA: 0x001394AB File Offset: 0x001376AB
		// (set) Token: 0x060059AA RID: 22954 RVA: 0x001394BD File Offset: 0x001376BD
		[ConfigurationProperty("createPersistentCookie", DefaultValue = false)]
		public bool CreatePersistentCookie
		{
			get
			{
				return (bool)base[RoleManagerSection._propCreatePersistentCookie];
			}
			set
			{
				base[RoleManagerSection._propCreatePersistentCookie] = value;
			}
		}

		// Token: 0x170019ED RID: 6637
		// (get) Token: 0x060059AB RID: 22955 RVA: 0x001394D0 File Offset: 0x001376D0
		// (set) Token: 0x060059AC RID: 22956 RVA: 0x001394E2 File Offset: 0x001376E2
		[ConfigurationProperty("cacheRolesInCookie", DefaultValue = false)]
		public bool CacheRolesInCookie
		{
			get
			{
				return (bool)base[RoleManagerSection._propUseCookies];
			}
			set
			{
				base[RoleManagerSection._propUseCookies] = value;
			}
		}

		// Token: 0x170019EE RID: 6638
		// (get) Token: 0x060059AD RID: 22957 RVA: 0x001394F5 File Offset: 0x001376F5
		// (set) Token: 0x060059AE RID: 22958 RVA: 0x00139507 File Offset: 0x00137707
		[ConfigurationProperty("cookieName", DefaultValue = ".ASPXROLES")]
		[TypeConverter(typeof(WhiteSpaceTrimStringConverter))]
		[StringValidator(MinLength = 1)]
		public string CookieName
		{
			get
			{
				return (string)base[RoleManagerSection._propCookieName];
			}
			set
			{
				base[RoleManagerSection._propCookieName] = value;
			}
		}

		// Token: 0x170019EF RID: 6639
		// (get) Token: 0x060059AF RID: 22959 RVA: 0x00139515 File Offset: 0x00137715
		// (set) Token: 0x060059B0 RID: 22960 RVA: 0x00139527 File Offset: 0x00137727
		[ConfigurationProperty("cookieTimeout", DefaultValue = "00:30:00")]
		[TypeConverter(typeof(TimeSpanMinutesOrInfiniteConverter))]
		[TimeSpanValidator(MinValueString = "00:00:00", MaxValueString = "10675199.02:48:05.4775807")]
		public TimeSpan CookieTimeout
		{
			get
			{
				return (TimeSpan)base[RoleManagerSection._propCookieTimeout];
			}
			set
			{
				base[RoleManagerSection._propCookieTimeout] = value;
			}
		}

		// Token: 0x170019F0 RID: 6640
		// (get) Token: 0x060059B1 RID: 22961 RVA: 0x0013953A File Offset: 0x0013773A
		// (set) Token: 0x060059B2 RID: 22962 RVA: 0x0013954C File Offset: 0x0013774C
		[ConfigurationProperty("cookiePath", DefaultValue = "/")]
		[TypeConverter(typeof(WhiteSpaceTrimStringConverter))]
		[StringValidator(MinLength = 1)]
		public string CookiePath
		{
			get
			{
				return (string)base[RoleManagerSection._propCookiePath];
			}
			set
			{
				base[RoleManagerSection._propCookiePath] = value;
			}
		}

		// Token: 0x170019F1 RID: 6641
		// (get) Token: 0x060059B3 RID: 22963 RVA: 0x0013955A File Offset: 0x0013775A
		// (set) Token: 0x060059B4 RID: 22964 RVA: 0x0013956C File Offset: 0x0013776C
		[ConfigurationProperty("cookieRequireSSL", DefaultValue = false)]
		public bool CookieRequireSSL
		{
			get
			{
				return (bool)base[RoleManagerSection._propCookieRequireSSL];
			}
			set
			{
				base[RoleManagerSection._propCookieRequireSSL] = value;
			}
		}

		// Token: 0x170019F2 RID: 6642
		// (get) Token: 0x060059B5 RID: 22965 RVA: 0x0013957F File Offset: 0x0013777F
		// (set) Token: 0x060059B6 RID: 22966 RVA: 0x00139591 File Offset: 0x00137791
		[ConfigurationProperty("cookieSlidingExpiration", DefaultValue = true)]
		public bool CookieSlidingExpiration
		{
			get
			{
				return (bool)base[RoleManagerSection._propCookieSlidingExpiration];
			}
			set
			{
				base[RoleManagerSection._propCookieSlidingExpiration] = value;
			}
		}

		// Token: 0x170019F3 RID: 6643
		// (get) Token: 0x060059B7 RID: 22967 RVA: 0x001395A4 File Offset: 0x001377A4
		// (set) Token: 0x060059B8 RID: 22968 RVA: 0x001395B6 File Offset: 0x001377B6
		[ConfigurationProperty("cookieProtection", DefaultValue = CookieProtection.All)]
		public CookieProtection CookieProtection
		{
			get
			{
				return (CookieProtection)base[RoleManagerSection._propCookieProtection];
			}
			set
			{
				base[RoleManagerSection._propCookieProtection] = value;
			}
		}

		// Token: 0x170019F4 RID: 6644
		// (get) Token: 0x060059B9 RID: 22969 RVA: 0x001395C9 File Offset: 0x001377C9
		// (set) Token: 0x060059BA RID: 22970 RVA: 0x001395DB File Offset: 0x001377DB
		[ConfigurationProperty("defaultProvider", DefaultValue = "AspNetSqlRoleProvider")]
		[TypeConverter(typeof(WhiteSpaceTrimStringConverter))]
		[StringValidator(MinLength = 1)]
		public string DefaultProvider
		{
			get
			{
				return (string)base[RoleManagerSection._propDefaultProvider];
			}
			set
			{
				base[RoleManagerSection._propDefaultProvider] = value;
			}
		}

		// Token: 0x170019F5 RID: 6645
		// (get) Token: 0x060059BB RID: 22971 RVA: 0x001395E9 File Offset: 0x001377E9
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base[RoleManagerSection._propProviders];
			}
		}

		// Token: 0x170019F6 RID: 6646
		// (get) Token: 0x060059BC RID: 22972 RVA: 0x001395FB File Offset: 0x001377FB
		// (set) Token: 0x060059BD RID: 22973 RVA: 0x0013960D File Offset: 0x0013780D
		[ConfigurationProperty("domain")]
		public string Domain
		{
			get
			{
				return (string)base[RoleManagerSection._propDomain];
			}
			set
			{
				base[RoleManagerSection._propDomain] = value;
			}
		}

		// Token: 0x170019F7 RID: 6647
		// (get) Token: 0x060059BE RID: 22974 RVA: 0x0013961B File Offset: 0x0013781B
		// (set) Token: 0x060059BF RID: 22975 RVA: 0x0013962D File Offset: 0x0013782D
		[ConfigurationProperty("maxCachedResults", DefaultValue = 25)]
		public int MaxCachedResults
		{
			get
			{
				return (int)base[RoleManagerSection._propMaxCachedResults];
			}
			set
			{
				base[RoleManagerSection._propMaxCachedResults] = value;
			}
		}

		// Token: 0x04002F7B RID: 12155
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002F7C RID: 12156
		private static readonly ConfigurationProperty _propEnabled = new ConfigurationProperty("enabled", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002F7D RID: 12157
		private static readonly ConfigurationProperty _propUseCookies = new ConfigurationProperty("cacheRolesInCookie", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002F7E RID: 12158
		private static readonly ConfigurationProperty _propCookieName = new ConfigurationProperty("cookieName", typeof(string), ".ASPXROLES", StdValidatorsAndConverters.WhiteSpaceTrimStringConverter, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002F7F RID: 12159
		private static readonly ConfigurationProperty _propCookieTimeout = new ConfigurationProperty("cookieTimeout", typeof(TimeSpan), TimeSpan.FromMinutes(30.0), StdValidatorsAndConverters.TimeSpanMinutesOrInfiniteConverter, StdValidatorsAndConverters.PositiveTimeSpanValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002F80 RID: 12160
		private static readonly ConfigurationProperty _propCookiePath = new ConfigurationProperty("cookiePath", typeof(string), "/", StdValidatorsAndConverters.WhiteSpaceTrimStringConverter, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002F81 RID: 12161
		private static readonly ConfigurationProperty _propCookieRequireSSL = new ConfigurationProperty("cookieRequireSSL", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002F82 RID: 12162
		private static readonly ConfigurationProperty _propCookieSlidingExpiration = new ConfigurationProperty("cookieSlidingExpiration", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002F83 RID: 12163
		private static readonly ConfigurationProperty _propCookieProtection = new ConfigurationProperty("cookieProtection", typeof(CookieProtection), CookieProtection.All, ConfigurationPropertyOptions.None);

		// Token: 0x04002F84 RID: 12164
		private static readonly ConfigurationProperty _propDefaultProvider = new ConfigurationProperty("defaultProvider", typeof(string), "AspNetSqlRoleProvider", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002F85 RID: 12165
		private static readonly ConfigurationProperty _propProviders = new ConfigurationProperty("providers", typeof(ProviderSettingsCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002F86 RID: 12166
		private static readonly ConfigurationProperty _propCreatePersistentCookie = new ConfigurationProperty("createPersistentCookie", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002F87 RID: 12167
		private static readonly ConfigurationProperty _propDomain = new ConfigurationProperty("domain", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002F88 RID: 12168
		private static readonly ConfigurationProperty _propMaxCachedResults = new ConfigurationProperty("maxCachedResults", typeof(int), 25, ConfigurationPropertyOptions.None);

		// Token: 0x02000A4A RID: 2634
		private enum InheritedType
		{
			// Token: 0x04003B17 RID: 15127
			inNeither,
			// Token: 0x04003B18 RID: 15128
			inParent,
			// Token: 0x04003B19 RID: 15129
			inSelf,
			// Token: 0x04003B1A RID: 15130
			inBothSame,
			// Token: 0x04003B1B RID: 15131
			inBothDiff
		}
	}
}
