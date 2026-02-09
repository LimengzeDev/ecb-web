using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000736 RID: 1846
	public sealed class ProfileSettings : ConfigurationElement
	{
		// Token: 0x0600591C RID: 22812 RVA: 0x00136F58 File Offset: 0x00135158
		static ProfileSettings()
		{
			ProfileSettings._properties = new ConfigurationPropertyCollection();
			ProfileSettings._properties.Add(ProfileSettings._propName);
			ProfileSettings._properties.Add(ProfileSettings._propMinInstances);
			ProfileSettings._properties.Add(ProfileSettings._propMaxLimit);
			ProfileSettings._properties.Add(ProfileSettings._propMinInterval);
			ProfileSettings._properties.Add(ProfileSettings._propCustom);
		}

		// Token: 0x0600591D RID: 22813 RVA: 0x00117C72 File Offset: 0x00115E72
		internal ProfileSettings()
		{
		}

		// Token: 0x0600591E RID: 22814 RVA: 0x0013707C File Offset: 0x0013527C
		public ProfileSettings(string name) : this()
		{
			this.Name = name;
		}

		// Token: 0x0600591F RID: 22815 RVA: 0x0013708B File Offset: 0x0013528B
		public ProfileSettings(string name, int minInstances, int maxLimit, TimeSpan minInterval) : this(name)
		{
			this.MinInstances = minInstances;
			this.MaxLimit = maxLimit;
			this.MinInterval = minInterval;
		}

		// Token: 0x06005920 RID: 22816 RVA: 0x001370AA File Offset: 0x001352AA
		public ProfileSettings(string name, int minInstances, int maxLimit, TimeSpan minInterval, string custom) : this(name)
		{
			this.MinInstances = minInstances;
			this.MaxLimit = maxLimit;
			this.MinInterval = minInterval;
			this.Custom = custom;
		}

		// Token: 0x170019CF RID: 6607
		// (get) Token: 0x06005921 RID: 22817 RVA: 0x001370D1 File Offset: 0x001352D1
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProfileSettings._properties;
			}
		}

		// Token: 0x170019D0 RID: 6608
		// (get) Token: 0x06005922 RID: 22818 RVA: 0x001370D8 File Offset: 0x001352D8
		// (set) Token: 0x06005923 RID: 22819 RVA: 0x001370EA File Offset: 0x001352EA
		[ConfigurationProperty("name", IsRequired = true, IsKey = true, DefaultValue = "")]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[ProfileSettings._propName];
			}
			set
			{
				base[ProfileSettings._propName] = value;
			}
		}

		// Token: 0x170019D1 RID: 6609
		// (get) Token: 0x06005924 RID: 22820 RVA: 0x001370F8 File Offset: 0x001352F8
		// (set) Token: 0x06005925 RID: 22821 RVA: 0x0013710A File Offset: 0x0013530A
		[ConfigurationProperty("minInstances", DefaultValue = 1)]
		[IntegerValidator(MinValue = 1)]
		public int MinInstances
		{
			get
			{
				return (int)base[ProfileSettings._propMinInstances];
			}
			set
			{
				base[ProfileSettings._propMinInstances] = value;
			}
		}

		// Token: 0x170019D2 RID: 6610
		// (get) Token: 0x06005926 RID: 22822 RVA: 0x0013711D File Offset: 0x0013531D
		// (set) Token: 0x06005927 RID: 22823 RVA: 0x0013712F File Offset: 0x0013532F
		[ConfigurationProperty("maxLimit", DefaultValue = 2147483647)]
		[TypeConverter(typeof(InfiniteIntConverter))]
		[IntegerValidator(MinValue = 0)]
		public int MaxLimit
		{
			get
			{
				return (int)base[ProfileSettings._propMaxLimit];
			}
			set
			{
				base[ProfileSettings._propMaxLimit] = value;
			}
		}

		// Token: 0x170019D3 RID: 6611
		// (get) Token: 0x06005928 RID: 22824 RVA: 0x00137142 File Offset: 0x00135342
		// (set) Token: 0x06005929 RID: 22825 RVA: 0x00137154 File Offset: 0x00135354
		[ConfigurationProperty("minInterval", DefaultValue = "00:00:00")]
		[TypeConverter(typeof(InfiniteTimeSpanConverter))]
		public TimeSpan MinInterval
		{
			get
			{
				return (TimeSpan)base[ProfileSettings._propMinInterval];
			}
			set
			{
				base[ProfileSettings._propMinInterval] = value;
			}
		}

		// Token: 0x170019D4 RID: 6612
		// (get) Token: 0x0600592A RID: 22826 RVA: 0x00137167 File Offset: 0x00135367
		// (set) Token: 0x0600592B RID: 22827 RVA: 0x00137179 File Offset: 0x00135379
		[ConfigurationProperty("custom", DefaultValue = "")]
		public string Custom
		{
			get
			{
				return (string)base[ProfileSettings._propCustom];
			}
			set
			{
				base[ProfileSettings._propCustom] = value;
			}
		}

		// Token: 0x04002F46 RID: 12102
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002F47 RID: 12103
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002F48 RID: 12104
		private static readonly ConfigurationProperty _propMinInstances = new ConfigurationProperty("minInstances", typeof(int), RuleSettings.DEFAULT_MIN_INSTANCES, null, StdValidatorsAndConverters.NonZeroPositiveIntegerValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002F49 RID: 12105
		private static readonly ConfigurationProperty _propMaxLimit = new ConfigurationProperty("maxLimit", typeof(int), RuleSettings.DEFAULT_MAX_LIMIT, new InfiniteIntConverter(), StdValidatorsAndConverters.PositiveIntegerValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002F4A RID: 12106
		private static readonly ConfigurationProperty _propMinInterval = new ConfigurationProperty("minInterval", typeof(TimeSpan), RuleSettings.DEFAULT_MIN_INTERVAL, StdValidatorsAndConverters.InfiniteTimeSpanConverter, null, ConfigurationPropertyOptions.None);

		// Token: 0x04002F4B RID: 12107
		private static readonly ConfigurationProperty _propCustom = new ConfigurationProperty("custom", typeof(string), string.Empty, ConfigurationPropertyOptions.None);
	}
}
