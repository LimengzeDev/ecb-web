using System;

namespace System.Configuration
{
	// Token: 0x02000092 RID: 146
	public interface IPersistComponentSettings
	{
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600056C RID: 1388
		// (set) Token: 0x0600056D RID: 1389
		bool SaveSettings { get; set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600056E RID: 1390
		// (set) Token: 0x0600056F RID: 1391
		string SettingsKey { get; set; }

		// Token: 0x06000570 RID: 1392
		void LoadComponentSettings();

		// Token: 0x06000571 RID: 1393
		void SaveComponentSettings();

		// Token: 0x06000572 RID: 1394
		void ResetComponentSettings();
	}
}
