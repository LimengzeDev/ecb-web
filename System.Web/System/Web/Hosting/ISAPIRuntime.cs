using System;
using System.Security.Permissions;
using System.Threading;
using System.Web.Management;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007C0 RID: 1984
	public sealed class ISAPIRuntime : MarshalByRefObject, IISAPIRuntime, IISAPIRuntime2, IRegisteredObject
	{
		// Token: 0x06005F18 RID: 24344 RVA: 0x000475B8 File Offset: 0x000457B8
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public ISAPIRuntime()
		{
			HostingEnvironment.RegisterObject(this);
		}

		// Token: 0x06005F19 RID: 24345 RVA: 0x00002AA3 File Offset: 0x00000CA3
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x06005F1A RID: 24346 RVA: 0x00003A85 File Offset: 0x00001C85
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		public void StartProcessing()
		{
		}

		// Token: 0x06005F1B RID: 24347 RVA: 0x001482BF File Offset: 0x001464BF
		void IISAPIRuntime2.StartProcessing()
		{
			this.StartProcessing();
		}

		// Token: 0x06005F1C RID: 24348 RVA: 0x0004777F File Offset: 0x0004597F
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		public void StopProcessing()
		{
			HostingEnvironment.UnregisterObject(this);
		}

		// Token: 0x06005F1D RID: 24349 RVA: 0x001482C7 File Offset: 0x001464C7
		void IISAPIRuntime2.StopProcessing()
		{
			this.StopProcessing();
		}

		// Token: 0x06005F1E RID: 24350 RVA: 0x001482D0 File Offset: 0x001464D0
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		public int ProcessRequest(IntPtr ecb, int iWRType)
		{
			IntPtr intPtr = IntPtr.Zero;
			if (iWRType == 2)
			{
				intPtr = ecb;
				ecb = UnsafeNativeMethods.GetEcb(intPtr);
			}
			ISAPIWorkerRequest isapiworkerRequest = null;
			int result;
			try
			{
				bool useOOP = iWRType == 1;
				isapiworkerRequest = ISAPIWorkerRequest.CreateWorkerRequest(ecb, useOOP);
				isapiworkerRequest.Initialize();
				string appPathTranslated = isapiworkerRequest.GetAppPathTranslated();
				string appDomainAppPathInternal = HttpRuntime.AppDomainAppPathInternal;
				if (appDomainAppPathInternal == null || StringUtil.EqualsIgnoreCase(appPathTranslated, appDomainAppPathInternal))
				{
					HttpRuntime.ProcessRequestNoDemand(isapiworkerRequest);
					result = 0;
				}
				else
				{
					HttpRuntime.ShutdownAppDomain(ApplicationShutdownReason.PhysicalApplicationPathChanged, SR.GetString("Hosting_Phys_Path_Changed", new object[]
					{
						appDomainAppPathInternal,
						appPathTranslated
					}));
					result = 1;
				}
			}
			catch (Exception ex)
			{
				try
				{
					WebBaseEvent.RaiseRuntimeError(ex, this);
				}
				catch
				{
				}
				if (isapiworkerRequest == null || !(isapiworkerRequest.Ecb == IntPtr.Zero))
				{
					throw;
				}
				if (intPtr != IntPtr.Zero)
				{
					UnsafeNativeMethods.SetDoneWithSessionCalled(intPtr);
				}
				if (ex is ThreadAbortException)
				{
					Thread.ResetAbort();
				}
				result = 0;
			}
			return result;
		}

		// Token: 0x06005F1F RID: 24351 RVA: 0x001483C0 File Offset: 0x001465C0
		int IISAPIRuntime2.ProcessRequest(IntPtr ecb, int iWRType)
		{
			return this.ProcessRequest(ecb, iWRType);
		}

		// Token: 0x06005F20 RID: 24352 RVA: 0x001483CC File Offset: 0x001465CC
		[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		public void DoGCCollect()
		{
			for (int i = 10; i > 0; i--)
			{
				GC.Collect();
			}
		}

		// Token: 0x06005F21 RID: 24353 RVA: 0x001483EB File Offset: 0x001465EB
		void IISAPIRuntime2.DoGCCollect()
		{
			this.DoGCCollect();
		}

		// Token: 0x06005F22 RID: 24354 RVA: 0x001483F3 File Offset: 0x001465F3
		void IRegisteredObject.Stop(bool immediate)
		{
			ISAPIRuntime.RemoveThisAppDomainFromUnmanagedTable();
			HostingEnvironment.UnregisterObject(this);
		}

		// Token: 0x06005F23 RID: 24355 RVA: 0x00148400 File Offset: 0x00146600
		internal static void RemoveThisAppDomainFromUnmanagedTable()
		{
			if (Interlocked.Exchange(ref ISAPIRuntime._isThisAppDomainRemovedFromUnmanagedTable, 1) != 0)
			{
				return;
			}
			try
			{
				string appDomainAppId = HttpRuntime.AppDomainAppId;
				if (appDomainAppId != null)
				{
					UnsafeNativeMethods.AppDomainRestart(appDomainAppId);
				}
				HttpRuntime.AddAppDomainTraceMessage(SR.GetString("App_Domain_Restart"));
			}
			catch
			{
			}
		}

		// Token: 0x0400318F RID: 12687
		private const int WORKER_REQUEST_TYPE_IN_PROC = 0;

		// Token: 0x04003190 RID: 12688
		private const int WORKER_REQUEST_TYPE_OOP = 1;

		// Token: 0x04003191 RID: 12689
		private const int WORKER_REQUEST_TYPE_IN_PROC_VERSION_2 = 2;

		// Token: 0x04003192 RID: 12690
		private static int _isThisAppDomainRemovedFromUnmanagedTable;
	}
}
