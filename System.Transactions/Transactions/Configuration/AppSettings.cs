using System;
using System.Collections.Specialized;
using System.Configuration;

namespace System.Transactions.Configuration
{
	// Token: 0x020000B5 RID: 181
	internal static class AppSettings
	{
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x00018FE8 File Offset: 0x000183E8
		internal static bool IncludeDistributedTxIdInExceptionMessage
		{
			get
			{
				AppSettings.EnsureSettingsLoaded();
				return AppSettings.includeDistributedTxIdInExceptionMessage;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x00019000 File Offset: 0x00018400
		internal static int ContextKeyRemotingLeaseLifetimeInMinutes
		{
			get
			{
				AppSettings.EnsureSettingsLoaded();
				return AppSettings.contextKeyRemotingLeaseLifetimeInMinutes;
			}
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00019018 File Offset: 0x00018418
		private static void EnsureSettingsLoaded()
		{
			if (!AppSettings.settingsInitalized)
			{
				object obj = AppSettings.appSettingsLock;
				lock (obj)
				{
					if (!AppSettings.settingsInitalized)
					{
						NameValueCollection nameValueCollection = null;
						try
						{
							nameValueCollection = ConfigurationManager.AppSettings;
						}
						catch (ConfigurationErrorsException)
						{
						}
						finally
						{
							if (nameValueCollection == null || !bool.TryParse(nameValueCollection["Transactions:IncludeDistributedTransactionIdInExceptionMessage"], out AppSettings.includeDistributedTxIdInExceptionMessage))
							{
								AppSettings.includeDistributedTxIdInExceptionMessage = false;
							}
							if (nameValueCollection == null || !int.TryParse(nameValueCollection["Transactions:ContextKeyRemotingLeaseLifetimeInMinutes"], out AppSettings.contextKeyRemotingLeaseLifetimeInMinutes))
							{
								AppSettings.contextKeyRemotingLeaseLifetimeInMinutes = -1;
							}
							else if (AppSettings.contextKeyRemotingLeaseLifetimeInMinutes == 0)
							{
								AppSettings.contextKeyRemotingLeaseLifetimeInMinutes = -1;
							}
							AppSettings.settingsInitalized = true;
						}
					}
				}
			}
		}

		// Token: 0x04000249 RID: 585
		private const int DefaultContextKeyRemotingLeaseLifetimeInMinutes = -1;

		// Token: 0x0400024A RID: 586
		private static volatile bool settingsInitalized = false;

		// Token: 0x0400024B RID: 587
		private static object appSettingsLock = new object();

		// Token: 0x0400024C RID: 588
		private static bool includeDistributedTxIdInExceptionMessage;

		// Token: 0x0400024D RID: 589
		private static int contextKeyRemotingLeaseLifetimeInMinutes;
	}
}
