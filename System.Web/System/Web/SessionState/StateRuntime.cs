using System;
using System.Security.Permissions;
using System.Web.Configuration;

namespace System.Web.SessionState
{
	// Token: 0x02000138 RID: 312
	[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
	public sealed class StateRuntime : IStateRuntime
	{
		// Token: 0x060012BB RID: 4795 RVA: 0x000358D0 File Offset: 0x00033AD0
		static StateRuntime()
		{
			WebConfigurationFileMap fileMap = new WebConfigurationFileMap();
			UserMapPath configMapPath = new UserMapPath(fileMap);
			HttpConfigurationSystem.EnsureInit(configMapPath, false, true);
			StateApplication customApplication = new StateApplication();
			HttpApplicationFactory.SetCustomApplication(customApplication);
			PerfCounters.OpenStateCounters();
			StateRuntime.ResetStateServerCounters();
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x00035908 File Offset: 0x00033B08
		public void StopProcessing()
		{
			StateRuntime.ResetStateServerCounters();
			HttpRuntime.Close();
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x00035914 File Offset: 0x00033B14
		private static void ResetStateServerCounters()
		{
			PerfCounters.SetStateServiceCounter(StateServicePerfCounter.STATE_SERVICE_SESSIONS_TOTAL, 0);
			PerfCounters.SetStateServiceCounter(StateServicePerfCounter.STATE_SERVICE_SESSIONS_ACTIVE, 0);
			PerfCounters.SetStateServiceCounter(StateServicePerfCounter.STATE_SERVICE_SESSIONS_TIMED_OUT, 0);
			PerfCounters.SetStateServiceCounter(StateServicePerfCounter.STATE_SERVICE_SESSIONS_ABANDONED, 0);
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x00035938 File Offset: 0x00033B38
		public void ProcessRequest(IntPtr tracker, int verb, string uri, int exclusive, int timeout, int lockCookieExists, int lockCookie, int contentLength, IntPtr content)
		{
			this.ProcessRequest(tracker, verb, uri, exclusive, 0, timeout, lockCookieExists, lockCookie, contentLength, content);
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x0003595C File Offset: 0x00033B5C
		public void ProcessRequest(IntPtr tracker, int verb, string uri, int exclusive, int extraFlags, int timeout, int lockCookieExists, int lockCookie, int contentLength, IntPtr content)
		{
			StateHttpWorkerRequest wr = new StateHttpWorkerRequest(tracker, (UnsafeNativeMethods.StateProtocolVerb)verb, uri, (UnsafeNativeMethods.StateProtocolExclusive)exclusive, extraFlags, timeout, lockCookieExists, lockCookie, contentLength, content);
			HttpRuntime.ProcessRequest(wr);
		}
	}
}
