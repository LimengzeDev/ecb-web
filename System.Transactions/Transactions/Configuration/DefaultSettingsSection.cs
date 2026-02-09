using System;
using System.Configuration;
using System.Globalization;

namespace System.Transactions.Configuration
{
	// Token: 0x020000B2 RID: 178
	public sealed class DefaultSettingsSection : ConfigurationSection
	{
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x00018D18 File Offset: 0x00018118
		// (set) Token: 0x06000517 RID: 1303 RVA: 0x00018D38 File Offset: 0x00018138
		[ConfigurationProperty("distributedTransactionManagerName", DefaultValue = "")]
		public string DistributedTransactionManagerName
		{
			get
			{
				return (string)base["distributedTransactionManagerName"];
			}
			set
			{
				base["distributedTransactionManagerName"] = value;
			}
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00018D54 File Offset: 0x00018154
		internal static DefaultSettingsSection GetSection()
		{
			DefaultSettingsSection defaultSettingsSection = (DefaultSettingsSection)PrivilegedConfigurationManager.GetSection(ConfigurationStrings.DefaultSettingsSectionPath);
			if (defaultSettingsSection == null)
			{
				throw new ConfigurationErrorsException(string.Format(CultureInfo.CurrentCulture, SR.GetString("ConfigurationSectionNotFound"), new object[]
				{
					ConfigurationStrings.DefaultSettingsSectionPath
				}));
			}
			return defaultSettingsSection;
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x00018DA0 File Offset: 0x000181A0
		// (set) Token: 0x0600051A RID: 1306 RVA: 0x00018DC0 File Offset: 0x000181C0
		[TimeSpanValidator(MinValueString = "00:00:00", MaxValueString = "10675199.02:48:05.4775807")]
		[ConfigurationProperty("timeout", DefaultValue = "00:01:00")]
		public TimeSpan Timeout
		{
			get
			{
				return (TimeSpan)base["timeout"];
			}
			set
			{
				if (!ConfigurationStrings.IsValidTimeSpan(value))
				{
					throw new ArgumentOutOfRangeException("Timeout", SR.GetString("ConfigInvalidTimeSpanValue"));
				}
				base["timeout"] = value;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x00018DFC File Offset: 0x000181FC
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return new ConfigurationPropertyCollection
				{
					new ConfigurationProperty("distributedTransactionManagerName", typeof(string), "", ConfigurationPropertyOptions.None),
					new ConfigurationProperty("timeout", typeof(TimeSpan), "00:01:00", null, new TimeSpanValidator(TimeSpan.Zero, TimeSpan.MaxValue), ConfigurationPropertyOptions.None)
				};
			}
		}
	}
}
