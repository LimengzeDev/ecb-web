using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006AF RID: 1711
	public sealed class CacheSection : ConfigurationSection
	{
		// Token: 0x06005301 RID: 21249 RVA: 0x00123EEC File Offset: 0x001220EC
		static CacheSection()
		{
			CacheSection._propDisableMemoryCollection = new ConfigurationProperty("disableMemoryCollection", typeof(bool), false, ConfigurationPropertyOptions.None);
			CacheSection._propDisableExpiration = new ConfigurationProperty("disableExpiration", typeof(bool), false, ConfigurationPropertyOptions.None);
			CacheSection._propPrivateBytesLimit = new ConfigurationProperty("privateBytesLimit", typeof(long), 0L, null, new LongValidator(0L, long.MaxValue), ConfigurationPropertyOptions.None);
			CacheSection._propPercentagePhysicalMemoryUsedLimit = new ConfigurationProperty("percentagePhysicalMemoryUsedLimit", typeof(int), 0, null, new IntegerValidator(0, 100), ConfigurationPropertyOptions.None);
			CacheSection._propPrivateBytesPollTime = new ConfigurationProperty("privateBytesPollTime", typeof(TimeSpan), CacheSection.DefaultPrivateBytesPollTime, StdValidatorsAndConverters.InfiniteTimeSpanConverter, StdValidatorsAndConverters.PositiveTimeSpanValidator, ConfigurationPropertyOptions.None);
			CacheSection._properties = new ConfigurationPropertyCollection();
			CacheSection._properties.Add(CacheSection._propProviders);
			CacheSection._properties.Add(CacheSection._propDefaultProvider);
			CacheSection._properties.Add(CacheSection._propDisableMemoryCollection);
			CacheSection._properties.Add(CacheSection._propDisableExpiration);
			CacheSection._properties.Add(CacheSection._propPrivateBytesLimit);
			CacheSection._properties.Add(CacheSection._propPercentagePhysicalMemoryUsedLimit);
			CacheSection._properties.Add(CacheSection._propPrivateBytesPollTime);
		}

		// Token: 0x1700179C RID: 6044
		// (get) Token: 0x06005303 RID: 21251 RVA: 0x0012407E File Offset: 0x0012227E
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base[CacheSection._propProviders];
			}
		}

		// Token: 0x1700179D RID: 6045
		// (get) Token: 0x06005304 RID: 21252 RVA: 0x00124090 File Offset: 0x00122290
		// (set) Token: 0x06005305 RID: 21253 RVA: 0x001240A2 File Offset: 0x001222A2
		[ConfigurationProperty("defaultProvider", DefaultValue = null)]
		[StringValidator(MinLength = 1)]
		public string DefaultProvider
		{
			get
			{
				return (string)base[CacheSection._propDefaultProvider];
			}
			set
			{
				base[CacheSection._propDefaultProvider] = value;
			}
		}

		// Token: 0x1700179E RID: 6046
		// (get) Token: 0x06005306 RID: 21254 RVA: 0x001240B0 File Offset: 0x001222B0
		// (set) Token: 0x06005307 RID: 21255 RVA: 0x001240C2 File Offset: 0x001222C2
		[ConfigurationProperty("disableMemoryCollection", DefaultValue = false)]
		public bool DisableMemoryCollection
		{
			get
			{
				return (bool)base[CacheSection._propDisableMemoryCollection];
			}
			set
			{
				base[CacheSection._propDisableMemoryCollection] = value;
			}
		}

		// Token: 0x1700179F RID: 6047
		// (get) Token: 0x06005308 RID: 21256 RVA: 0x001240D5 File Offset: 0x001222D5
		// (set) Token: 0x06005309 RID: 21257 RVA: 0x001240E7 File Offset: 0x001222E7
		[ConfigurationProperty("disableExpiration", DefaultValue = false)]
		public bool DisableExpiration
		{
			get
			{
				return (bool)base[CacheSection._propDisableExpiration];
			}
			set
			{
				base[CacheSection._propDisableExpiration] = value;
			}
		}

		// Token: 0x170017A0 RID: 6048
		// (get) Token: 0x0600530A RID: 21258 RVA: 0x001240FA File Offset: 0x001222FA
		// (set) Token: 0x0600530B RID: 21259 RVA: 0x0012410C File Offset: 0x0012230C
		[ConfigurationProperty("privateBytesLimit", DefaultValue = 0L)]
		[LongValidator(MinValue = 0L)]
		public long PrivateBytesLimit
		{
			get
			{
				return (long)base[CacheSection._propPrivateBytesLimit];
			}
			set
			{
				base[CacheSection._propPrivateBytesLimit] = value;
			}
		}

		// Token: 0x170017A1 RID: 6049
		// (get) Token: 0x0600530C RID: 21260 RVA: 0x0012411F File Offset: 0x0012231F
		// (set) Token: 0x0600530D RID: 21261 RVA: 0x00124131 File Offset: 0x00122331
		[ConfigurationProperty("percentagePhysicalMemoryUsedLimit", DefaultValue = 0)]
		[IntegerValidator(MinValue = 0, MaxValue = 100)]
		public int PercentagePhysicalMemoryUsedLimit
		{
			get
			{
				return (int)base[CacheSection._propPercentagePhysicalMemoryUsedLimit];
			}
			set
			{
				base[CacheSection._propPercentagePhysicalMemoryUsedLimit] = value;
			}
		}

		// Token: 0x170017A2 RID: 6050
		// (get) Token: 0x0600530E RID: 21262 RVA: 0x00124144 File Offset: 0x00122344
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return CacheSection._properties;
			}
		}

		// Token: 0x170017A3 RID: 6051
		// (get) Token: 0x0600530F RID: 21263 RVA: 0x0012414B File Offset: 0x0012234B
		// (set) Token: 0x06005310 RID: 21264 RVA: 0x0012415D File Offset: 0x0012235D
		[ConfigurationProperty("privateBytesPollTime", DefaultValue = "00:02:00")]
		[TypeConverter(typeof(InfiniteTimeSpanConverter))]
		public TimeSpan PrivateBytesPollTime
		{
			get
			{
				return (TimeSpan)base[CacheSection._propPrivateBytesPollTime];
			}
			set
			{
				base[CacheSection._propPrivateBytesPollTime] = value;
			}
		}

		// Token: 0x04002B7B RID: 11131
		internal static TimeSpan DefaultPrivateBytesPollTime = new TimeSpan(0, 2, 0);

		// Token: 0x04002B7C RID: 11132
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002B7D RID: 11133
		private static readonly ConfigurationProperty _propDisableMemoryCollection;

		// Token: 0x04002B7E RID: 11134
		private static readonly ConfigurationProperty _propDisableExpiration;

		// Token: 0x04002B7F RID: 11135
		private static readonly ConfigurationProperty _propPrivateBytesLimit;

		// Token: 0x04002B80 RID: 11136
		private static readonly ConfigurationProperty _propPercentagePhysicalMemoryUsedLimit;

		// Token: 0x04002B81 RID: 11137
		private static readonly ConfigurationProperty _propPrivateBytesPollTime;

		// Token: 0x04002B82 RID: 11138
		private static readonly ConfigurationProperty _propProviders = new ConfigurationProperty("providers", typeof(ProviderSettingsCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002B83 RID: 11139
		private static readonly ConfigurationProperty _propDefaultProvider = new ConfigurationProperty("defaultProvider", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);
	}
}
