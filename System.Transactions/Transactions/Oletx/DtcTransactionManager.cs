using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Transactions.Diagnostics;

namespace System.Transactions.Oletx
{
	// Token: 0x020000C7 RID: 199
	internal class DtcTransactionManager
	{
		// Token: 0x0600054C RID: 1356 RVA: 0x0001928C File Offset: 0x0001868C
		internal DtcTransactionManager(string nodeName, OletxTransactionManager oletxTm)
		{
			this.nodeName = nodeName;
			this.oletxTm = oletxTm;
			this.initialized = false;
			this.proxyShimFactory = OletxTransactionManager.proxyShimFactory;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x000192C0 File Offset: 0x000186C0
		private void Initialize()
		{
			if (this.initialized)
			{
				return;
			}
			OletxInternalResourceManager internalResourceManager = this.oletxTm.internalResourceManager;
			IntPtr intPtr = IntPtr.Zero;
			IResourceManagerShim resourceManagerShim = null;
			bool flag = false;
			CoTaskMemHandle coTaskMemHandle = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				intPtr = HandleTable.AllocHandle(internalResourceManager);
				this.proxyShimFactory.ConnectToProxy(this.nodeName, internalResourceManager.Identifier, intPtr, out flag, out this.whereaboutsSize, out coTaskMemHandle, out resourceManagerShim);
				if (!flag)
				{
					throw new NotSupportedException(SR.GetString("ProxyCannotSupportMultipleNodeNames"));
				}
				if (coTaskMemHandle != null && this.whereaboutsSize != 0U)
				{
					this.whereabouts = new byte[this.whereaboutsSize];
					Marshal.Copy(coTaskMemHandle.DangerousGetHandle(), this.whereabouts, 0, Convert.ToInt32(this.whereaboutsSize));
				}
				internalResourceManager.resourceManagerShim = resourceManagerShim;
				internalResourceManager.CallReenlistComplete();
				this.initialized = true;
			}
			catch (COMException ex)
			{
				if (NativeMethods.XACT_E_NOTSUPPORTED == ex.ErrorCode)
				{
					throw new NotSupportedException(SR.GetString("CannotSupportNodeNameSpecification"));
				}
				OletxTransactionManager.ProxyException(ex);
				throw TransactionManagerCommunicationException.Create(SR.GetString("TraceSourceOletx"), SR.GetString("TransactionManagerCommunicationException"), ex);
			}
			finally
			{
				if (coTaskMemHandle != null)
				{
					coTaskMemHandle.Close();
				}
				if (!this.initialized)
				{
					if (intPtr != IntPtr.Zero && resourceManagerShim == null)
					{
						HandleTable.FreeHandle(intPtr);
					}
					if (this.whereabouts != null)
					{
						this.whereabouts = null;
						this.whereaboutsSize = 0U;
					}
				}
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x00019440 File Offset: 0x00018840
		internal IDtcProxyShimFactory ProxyShimFactory
		{
			get
			{
				if (!this.initialized)
				{
					lock (this)
					{
						this.Initialize();
					}
				}
				return this.proxyShimFactory;
			}
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00019498 File Offset: 0x00018898
		internal void ReleaseProxy()
		{
			lock (this)
			{
				this.whereabouts = null;
				this.whereaboutsSize = 0U;
				this.initialized = false;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x000194F0 File Offset: 0x000188F0
		internal byte[] Whereabouts
		{
			get
			{
				if (!this.initialized)
				{
					lock (this)
					{
						this.Initialize();
					}
				}
				return this.whereabouts;
			}
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00019548 File Offset: 0x00018948
		internal static uint AdjustTimeout(TimeSpan timeout)
		{
			uint result = 0U;
			try
			{
				result = Convert.ToUInt32(timeout.TotalMilliseconds, CultureInfo.CurrentCulture);
			}
			catch (OverflowException exception)
			{
				if (DiagnosticTrace.Verbose)
				{
					ExceptionConsumedTraceRecord.Trace(SR.GetString("TraceSourceOletx"), exception);
				}
				result = uint.MaxValue;
			}
			return result;
		}

		// Token: 0x040002B3 RID: 691
		private string nodeName;

		// Token: 0x040002B4 RID: 692
		private OletxTransactionManager oletxTm;

		// Token: 0x040002B5 RID: 693
		private IDtcProxyShimFactory proxyShimFactory;

		// Token: 0x040002B6 RID: 694
		private uint whereaboutsSize;

		// Token: 0x040002B7 RID: 695
		private byte[] whereabouts;

		// Token: 0x040002B8 RID: 696
		private bool initialized;
	}
}
