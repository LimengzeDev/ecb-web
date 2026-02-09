using System;
using System.Security;
using System.Threading;

namespace Microsoft.Web.Infrastructure
{
	// Token: 0x02000008 RID: 8
	internal static class ModuleInitializer
	{
		// Token: 0x0600001D RID: 29 RVA: 0x0000265C File Offset: 0x0000085C
		[SecuritySafeCritical]
		public static void Initialize()
		{
			ModuleInitializer.CriticalInitializer.Initialize();
		}

		// Token: 0x02000009 RID: 9
		[SecurityCritical]
		private static class CriticalInitializer
		{
			// Token: 0x0600001E RID: 30 RVA: 0x00002663 File Offset: 0x00000863
			public static void Initialize()
			{
				if (Interlocked.Exchange(ref ModuleInitializer.CriticalInitializer._initializeCalled, 1) != 0)
				{
					return;
				}
				ModuleInitializer.CriticalInitializer.CheckKillBit();
			}

			// Token: 0x0600001F RID: 31 RVA: 0x00002678 File Offset: 0x00000878
			private static void CheckKillBit()
			{
				using (KillBitHelper killBitHelper = new KillBitHelper())
				{
					killBitHelper.ThrowIfKillBitIsSet();
				}
			}

			// Token: 0x0400000F RID: 15
			private static int _initializeCalled;
		}
	}
}
