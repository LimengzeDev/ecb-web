using System;
using System.Globalization;

namespace System.Transactions.Configuration
{
	// Token: 0x020000B1 RID: 177
	internal static class ConfigurationStrings
	{
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x00018C8C File Offset: 0x0001808C
		internal static string DefaultSettingsSectionPath
		{
			get
			{
				return ConfigurationStrings.GetSectionPath("defaultSettings");
			}
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00018CA4 File Offset: 0x000180A4
		internal static string GetSectionPath(string sectionName)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
			{
				"system.transactions",
				sectionName
			});
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00018CD4 File Offset: 0x000180D4
		internal static bool IsValidTimeSpan(TimeSpan span)
		{
			return span >= TimeSpan.Zero;
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x00018CEC File Offset: 0x000180EC
		internal static string MachineSettingsSectionPath
		{
			get
			{
				return ConfigurationStrings.GetSectionPath("machineSettings");
			}
		}

		// Token: 0x0400023F RID: 575
		internal const string DefaultDistributedTransactionManagerName = "";

		// Token: 0x04000240 RID: 576
		internal const string DefaultMaxTimeout = "00:10:00";

		// Token: 0x04000241 RID: 577
		internal const string DefaultTimeout = "00:01:00";

		// Token: 0x04000242 RID: 578
		internal const string TimeSpanZero = "00:00:00";

		// Token: 0x04000243 RID: 579
		internal const string DefaultSettingsSectionName = "defaultSettings";

		// Token: 0x04000244 RID: 580
		internal const string DistributedTransactionManagerName = "distributedTransactionManagerName";

		// Token: 0x04000245 RID: 581
		internal const string MaxTimeout = "maxTimeout";

		// Token: 0x04000246 RID: 582
		internal const string MachineSettingsSectionName = "machineSettings";

		// Token: 0x04000247 RID: 583
		internal const string SectionGroupName = "system.transactions";

		// Token: 0x04000248 RID: 584
		internal const string Timeout = "timeout";
	}
}
