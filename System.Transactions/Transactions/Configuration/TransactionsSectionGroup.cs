using System;
using System.Configuration;

namespace System.Transactions.Configuration
{
	// Token: 0x020000B4 RID: 180
	public sealed class TransactionsSectionGroup : ConfigurationSectionGroup
	{
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x00018F74 File Offset: 0x00018374
		[ConfigurationProperty("defaultSettings")]
		public DefaultSettingsSection DefaultSettings
		{
			get
			{
				return (DefaultSettingsSection)base.Sections["defaultSettings"];
			}
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00018F98 File Offset: 0x00018398
		public static TransactionsSectionGroup GetSectionGroup(Configuration config)
		{
			if (config == null)
			{
				throw new ArgumentNullException("config");
			}
			return (TransactionsSectionGroup)config.GetSectionGroup("system.transactions");
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x00018FC4 File Offset: 0x000183C4
		[ConfigurationProperty("machineSettings")]
		public MachineSettingsSection MachineSettings
		{
			get
			{
				return (MachineSettingsSection)base.Sections["machineSettings"];
			}
		}
	}
}
