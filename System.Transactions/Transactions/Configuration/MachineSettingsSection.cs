using System;
using System.Configuration;
using System.Globalization;

namespace System.Transactions.Configuration
{
	// Token: 0x020000B3 RID: 179
	public sealed class MachineSettingsSection : ConfigurationSection
	{
		// Token: 0x0600051D RID: 1309 RVA: 0x00018E74 File Offset: 0x00018274
		internal static MachineSettingsSection GetSection()
		{
			MachineSettingsSection machineSettingsSection = (MachineSettingsSection)PrivilegedConfigurationManager.GetSection(ConfigurationStrings.MachineSettingsSectionPath);
			if (machineSettingsSection == null)
			{
				throw new ConfigurationErrorsException(string.Format(CultureInfo.CurrentCulture, SR.GetString("ConfigurationSectionNotFound"), new object[]
				{
					ConfigurationStrings.MachineSettingsSectionPath
				}));
			}
			return machineSettingsSection;
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x00018EC0 File Offset: 0x000182C0
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x00018EE0 File Offset: 0x000182E0
		[TimeSpanValidator(MinValueString = "00:00:00", MaxValueString = "10675199.02:48:05.4775807")]
		[ConfigurationProperty("maxTimeout", DefaultValue = "00:10:00")]
		public TimeSpan MaxTimeout
		{
			get
			{
				return (TimeSpan)base["maxTimeout"];
			}
			set
			{
				if (!ConfigurationStrings.IsValidTimeSpan(value))
				{
					throw new ArgumentOutOfRangeException("MaxTimeout", SR.GetString("ConfigInvalidTimeSpanValue"));
				}
				base["maxTimeout"] = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x00018F1C File Offset: 0x0001831C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return new ConfigurationPropertyCollection
				{
					new ConfigurationProperty("maxTimeout", typeof(TimeSpan), "00:10:00", null, new TimeSpanValidator(TimeSpan.Zero, TimeSpan.MaxValue), ConfigurationPropertyOptions.None)
				};
			}
		}
	}
}
