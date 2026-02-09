using System;
using System.Web.Util;

namespace System.Web
{
	// Token: 0x020000E5 RID: 229
	internal sealed class PerfCounters
	{
		// Token: 0x06000E45 RID: 3653 RVA: 0x000031C1 File Offset: 0x000013C1
		private PerfCounters()
		{
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x0002890D File Offset: 0x00026B0D
		internal static void Open(string appName)
		{
			PerfCounters.OpenCounter(appName);
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x00028915 File Offset: 0x00026B15
		internal static void OpenStateCounters()
		{
			PerfCounters.OpenCounter(null);
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x00028920 File Offset: 0x00026B20
		private static void OpenCounter(string appName)
		{
			try
			{
				if (HttpRuntime.IsEngineLoaded)
				{
					if (PerfCounters._global == IntPtr.Zero)
					{
						PerfCounters._global = UnsafeNativeMethods.PerfOpenGlobalCounters();
					}
					if (appName == null)
					{
						if (PerfCounters._stateService == IntPtr.Zero)
						{
							PerfCounters._stateService = UnsafeNativeMethods.PerfOpenStateCounters();
						}
					}
					else if (appName != null)
					{
						PerfCounters._instance = UnsafeNativeMethods.PerfOpenAppCounters(appName);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x00028994 File Offset: 0x00026B94
		internal static void IncrementCounter(AppPerfCounter counter)
		{
			if (PerfCounters._instance != null)
			{
				UnsafeNativeMethods.PerfIncrementCounter(PerfCounters._instance.UnsafeHandle, (int)counter);
			}
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x000289AD File Offset: 0x00026BAD
		internal static void DecrementCounter(AppPerfCounter counter)
		{
			if (PerfCounters._instance != null)
			{
				UnsafeNativeMethods.PerfDecrementCounter(PerfCounters._instance.UnsafeHandle, (int)counter);
			}
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x000289C6 File Offset: 0x00026BC6
		internal static void IncrementCounterEx(AppPerfCounter counter, int delta)
		{
			if (PerfCounters._instance != null)
			{
				UnsafeNativeMethods.PerfIncrementCounterEx(PerfCounters._instance.UnsafeHandle, (int)counter, delta);
			}
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x000289E0 File Offset: 0x00026BE0
		internal static void SetCounter(AppPerfCounter counter, int value)
		{
			if (PerfCounters._instance != null)
			{
				UnsafeNativeMethods.PerfSetCounter(PerfCounters._instance.UnsafeHandle, (int)counter, value);
			}
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x000289FA File Offset: 0x00026BFA
		internal static int GetGlobalCounter(GlobalPerfCounter counter)
		{
			if (PerfCounters._global != IntPtr.Zero)
			{
				return UnsafeNativeMethods.PerfGetCounter(PerfCounters._global, (int)counter);
			}
			return -1;
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x00028A1A File Offset: 0x00026C1A
		internal static void IncrementGlobalCounter(GlobalPerfCounter counter)
		{
			if (PerfCounters._global != IntPtr.Zero)
			{
				UnsafeNativeMethods.PerfIncrementCounter(PerfCounters._global, (int)counter);
			}
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x00028A38 File Offset: 0x00026C38
		internal static void DecrementGlobalCounter(GlobalPerfCounter counter)
		{
			if (PerfCounters._global != IntPtr.Zero)
			{
				UnsafeNativeMethods.PerfDecrementCounter(PerfCounters._global, (int)counter);
			}
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x00028A56 File Offset: 0x00026C56
		internal static void SetGlobalCounter(GlobalPerfCounter counter, int value)
		{
			if (PerfCounters._global != IntPtr.Zero)
			{
				UnsafeNativeMethods.PerfSetCounter(PerfCounters._global, (int)counter, value);
			}
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x00028A78 File Offset: 0x00026C78
		internal static void IncrementStateServiceCounter(StateServicePerfCounter counter)
		{
			if (PerfCounters._stateService == IntPtr.Zero)
			{
				return;
			}
			UnsafeNativeMethods.PerfIncrementCounter(PerfCounters._stateService, (int)counter);
			switch (counter)
			{
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_ACTIVE:
				PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_ACTIVE);
				return;
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_ABANDONED:
				PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_ABANDONED);
				return;
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_TIMED_OUT:
				PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_TIMED_OUT);
				return;
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_TOTAL:
				PerfCounters.IncrementGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_TOTAL);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x00028ADC File Offset: 0x00026CDC
		internal static void DecrementStateServiceCounter(StateServicePerfCounter counter)
		{
			if (PerfCounters._stateService == IntPtr.Zero)
			{
				return;
			}
			UnsafeNativeMethods.PerfDecrementCounter(PerfCounters._stateService, (int)counter);
			switch (counter)
			{
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_ACTIVE:
				PerfCounters.DecrementGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_ACTIVE);
				return;
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_ABANDONED:
				PerfCounters.DecrementGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_ABANDONED);
				return;
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_TIMED_OUT:
				PerfCounters.DecrementGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_TIMED_OUT);
				return;
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_TOTAL:
				PerfCounters.DecrementGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_TOTAL);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x00028B40 File Offset: 0x00026D40
		internal static void SetStateServiceCounter(StateServicePerfCounter counter, int value)
		{
			if (PerfCounters._stateService == IntPtr.Zero)
			{
				return;
			}
			UnsafeNativeMethods.PerfSetCounter(PerfCounters._stateService, (int)counter, value);
			switch (counter)
			{
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_ACTIVE:
				PerfCounters.SetGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_ACTIVE, value);
				return;
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_ABANDONED:
				PerfCounters.SetGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_ABANDONED, value);
				return;
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_TIMED_OUT:
				PerfCounters.SetGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_TIMED_OUT, value);
				return;
			case StateServicePerfCounter.STATE_SERVICE_SESSIONS_TOTAL:
				PerfCounters.SetGlobalCounter(GlobalPerfCounter.STATE_SERVER_SESSIONS_TOTAL, value);
				return;
			default:
				return;
			}
		}

		// Token: 0x04000558 RID: 1368
		internal static readonly IPerfCounters Instance = new PerfCounters.PerfCountersInstance();

		// Token: 0x04000559 RID: 1369
		private static PerfInstanceDataHandle _instance = null;

		// Token: 0x0400055A RID: 1370
		private static IntPtr _global = IntPtr.Zero;

		// Token: 0x0400055B RID: 1371
		private static IntPtr _stateService = IntPtr.Zero;

		// Token: 0x020008EA RID: 2282
		private sealed class PerfCountersInstance : IPerfCounters
		{
			// Token: 0x0600685F RID: 26719 RVA: 0x00173BCC File Offset: 0x00171DCC
			public void IncrementCounter(AppPerfCounter counter)
			{
				PerfCounters.IncrementCounter(counter);
			}

			// Token: 0x06006860 RID: 26720 RVA: 0x00173BD4 File Offset: 0x00171DD4
			public void IncrementCounter(AppPerfCounter counter, int value)
			{
				PerfCounters.IncrementCounterEx(counter, value);
			}

			// Token: 0x06006861 RID: 26721 RVA: 0x00173BDD File Offset: 0x00171DDD
			public void DecrementCounter(AppPerfCounter counter)
			{
				PerfCounters.DecrementCounter(counter);
			}

			// Token: 0x06006862 RID: 26722 RVA: 0x00173BE5 File Offset: 0x00171DE5
			public void SetCounter(AppPerfCounter counter, int value)
			{
				PerfCounters.SetCounter(counter, value);
			}
		}
	}
}
