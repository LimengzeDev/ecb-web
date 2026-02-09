using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x0200074A RID: 1866
	public sealed class RuleSettings : ConfigurationElement
	{
		// Token: 0x060059D0 RID: 22992 RVA: 0x00139888 File Offset: 0x00137A88
		static RuleSettings()
		{
			RuleSettings._properties = new ConfigurationPropertyCollection();
			RuleSettings._properties.Add(RuleSettings._propName);
			RuleSettings._properties.Add(RuleSettings._propEventName);
			RuleSettings._properties.Add(RuleSettings._propProvider);
			RuleSettings._properties.Add(RuleSettings._propProfile);
			RuleSettings._properties.Add(RuleSettings._propMinInstances);
			RuleSettings._properties.Add(RuleSettings._propMaxLimit);
			RuleSettings._properties.Add(RuleSettings._propMinInterval);
			RuleSettings._properties.Add(RuleSettings._propCustom);
		}

		// Token: 0x060059D1 RID: 22993 RVA: 0x00117C72 File Offset: 0x00115E72
		internal RuleSettings()
		{
		}

		// Token: 0x060059D2 RID: 22994 RVA: 0x00139A56 File Offset: 0x00137C56
		public RuleSettings(string name, string eventName, string provider) : this()
		{
			this.Name = name;
			this.EventName = eventName;
			this.Provider = provider;
		}

		// Token: 0x060059D3 RID: 22995 RVA: 0x00139A73 File Offset: 0x00137C73
		public RuleSettings(string name, string eventName, string provider, string profile, int minInstances, int maxLimit, TimeSpan minInterval) : this(name, eventName, provider)
		{
			this.Profile = profile;
			this.MinInstances = minInstances;
			this.MaxLimit = maxLimit;
			this.MinInterval = minInterval;
		}

		// Token: 0x060059D4 RID: 22996 RVA: 0x00139A9E File Offset: 0x00137C9E
		public RuleSettings(string name, string eventName, string provider, string profile, int minInstances, int maxLimit, TimeSpan minInterval, string custom) : this(name, eventName, provider)
		{
			this.Profile = profile;
			this.MinInstances = minInstances;
			this.MaxLimit = maxLimit;
			this.MinInterval = minInterval;
			this.Custom = custom;
		}

		// Token: 0x170019FC RID: 6652
		// (get) Token: 0x060059D5 RID: 22997 RVA: 0x00139AD1 File Offset: 0x00137CD1
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return RuleSettings._properties;
			}
		}

		// Token: 0x170019FD RID: 6653
		// (get) Token: 0x060059D6 RID: 22998 RVA: 0x00139AD8 File Offset: 0x00137CD8
		// (set) Token: 0x060059D7 RID: 22999 RVA: 0x00139AEA File Offset: 0x00137CEA
		[ConfigurationProperty("name", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[RuleSettings._propName];
			}
			set
			{
				base[RuleSettings._propName] = value;
			}
		}

		// Token: 0x170019FE RID: 6654
		// (get) Token: 0x060059D8 RID: 23000 RVA: 0x00139AF8 File Offset: 0x00137CF8
		// (set) Token: 0x060059D9 RID: 23001 RVA: 0x00139B0A File Offset: 0x00137D0A
		[ConfigurationProperty("eventName", IsRequired = true, DefaultValue = "")]
		public string EventName
		{
			get
			{
				return (string)base[RuleSettings._propEventName];
			}
			set
			{
				base[RuleSettings._propEventName] = value;
			}
		}

		// Token: 0x170019FF RID: 6655
		// (get) Token: 0x060059DA RID: 23002 RVA: 0x00139B18 File Offset: 0x00137D18
		// (set) Token: 0x060059DB RID: 23003 RVA: 0x00139B2A File Offset: 0x00137D2A
		[ConfigurationProperty("custom", DefaultValue = "")]
		public string Custom
		{
			get
			{
				return (string)base[RuleSettings._propCustom];
			}
			set
			{
				base[RuleSettings._propCustom] = value;
			}
		}

		// Token: 0x17001A00 RID: 6656
		// (get) Token: 0x060059DC RID: 23004 RVA: 0x00139B38 File Offset: 0x00137D38
		// (set) Token: 0x060059DD RID: 23005 RVA: 0x00139B4A File Offset: 0x00137D4A
		[ConfigurationProperty("profile", DefaultValue = "")]
		public string Profile
		{
			get
			{
				return (string)base[RuleSettings._propProfile];
			}
			set
			{
				base[RuleSettings._propProfile] = value;
			}
		}

		// Token: 0x17001A01 RID: 6657
		// (get) Token: 0x060059DE RID: 23006 RVA: 0x00139B58 File Offset: 0x00137D58
		// (set) Token: 0x060059DF RID: 23007 RVA: 0x00139B6A File Offset: 0x00137D6A
		[ConfigurationProperty("provider", DefaultValue = "")]
		public string Provider
		{
			get
			{
				return (string)base[RuleSettings._propProvider];
			}
			set
			{
				base[RuleSettings._propProvider] = value;
			}
		}

		// Token: 0x17001A02 RID: 6658
		// (get) Token: 0x060059E0 RID: 23008 RVA: 0x00139B78 File Offset: 0x00137D78
		// (set) Token: 0x060059E1 RID: 23009 RVA: 0x00139B8A File Offset: 0x00137D8A
		[ConfigurationProperty("minInstances", DefaultValue = 1)]
		[IntegerValidator(MinValue = 1)]
		public int MinInstances
		{
			get
			{
				return (int)base[RuleSettings._propMinInstances];
			}
			set
			{
				base[RuleSettings._propMinInstances] = value;
			}
		}

		// Token: 0x17001A03 RID: 6659
		// (get) Token: 0x060059E2 RID: 23010 RVA: 0x00139B9D File Offset: 0x00137D9D
		// (set) Token: 0x060059E3 RID: 23011 RVA: 0x00139BAF File Offset: 0x00137DAF
		[ConfigurationProperty("maxLimit", DefaultValue = 2147483647)]
		[TypeConverter(typeof(InfiniteIntConverter))]
		[IntegerValidator(MinValue = 0)]
		public int MaxLimit
		{
			get
			{
				return (int)base[RuleSettings._propMaxLimit];
			}
			set
			{
				base[RuleSettings._propMaxLimit] = value;
			}
		}

		// Token: 0x17001A04 RID: 6660
		// (get) Token: 0x060059E4 RID: 23012 RVA: 0x00139BC2 File Offset: 0x00137DC2
		// (set) Token: 0x060059E5 RID: 23013 RVA: 0x00139BD4 File Offset: 0x00137DD4
		[ConfigurationProperty("minInterval", DefaultValue = "00:00:00")]
		[TypeConverter(typeof(InfiniteTimeSpanConverter))]
		public TimeSpan MinInterval
		{
			get
			{
				return (TimeSpan)base[RuleSettings._propMinInterval];
			}
			set
			{
				base[RuleSettings._propMinInterval] = value;
			}
		}

		// Token: 0x04002FAC RID: 12204
		internal static int DEFAULT_MIN_INSTANCES = 1;

		// Token: 0x04002FAD RID: 12205
		internal static int DEFAULT_MAX_LIMIT = int.MaxValue;

		// Token: 0x04002FAE RID: 12206
		internal static TimeSpan DEFAULT_MIN_INTERVAL = TimeSpan.Zero;

		// Token: 0x04002FAF RID: 12207
		internal static string DEFAULT_CUSTOM_EVAL = null;

		// Token: 0x04002FB0 RID: 12208
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002FB1 RID: 12209
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002FB2 RID: 12210
		private static readonly ConfigurationProperty _propEventName = new ConfigurationProperty("eventName", typeof(string), string.Empty, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04002FB3 RID: 12211
		private static readonly ConfigurationProperty _propProvider = new ConfigurationProperty("provider", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002FB4 RID: 12212
		private static readonly ConfigurationProperty _propProfile = new ConfigurationProperty("profile", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002FB5 RID: 12213
		private static readonly ConfigurationProperty _propMinInstances = new ConfigurationProperty("minInstances", typeof(int), RuleSettings.DEFAULT_MIN_INSTANCES, null, StdValidatorsAndConverters.NonZeroPositiveIntegerValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002FB6 RID: 12214
		private static readonly ConfigurationProperty _propMaxLimit = new ConfigurationProperty("maxLimit", typeof(int), RuleSettings.DEFAULT_MAX_LIMIT, new InfiniteIntConverter(), StdValidatorsAndConverters.PositiveIntegerValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002FB7 RID: 12215
		private static readonly ConfigurationProperty _propMinInterval = new ConfigurationProperty("minInterval", typeof(TimeSpan), RuleSettings.DEFAULT_MIN_INTERVAL, StdValidatorsAndConverters.InfiniteTimeSpanConverter, null, ConfigurationPropertyOptions.None);

		// Token: 0x04002FB8 RID: 12216
		private static readonly ConfigurationProperty _propCustom = new ConfigurationProperty("custom", typeof(string), string.Empty, ConfigurationPropertyOptions.None);
	}
}
