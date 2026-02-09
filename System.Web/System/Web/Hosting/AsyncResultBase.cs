using System;
using System.Runtime.ExceptionServices;
using System.Threading;

namespace System.Web.Hosting
{
	// Token: 0x020007A7 RID: 1959
	internal abstract class AsyncResultBase : IAsyncResult
	{
		// Token: 0x06005D0D RID: 23821 RVA: 0x00142BF8 File Offset: 0x00140DF8
		protected AsyncResultBase(AsyncCallback cb, object state)
		{
			this._callback = cb;
			this._asyncState = state;
			this._mre = new ManualResetEventSlim();
		}

		// Token: 0x06005D0E RID: 23822
		internal abstract void Complete(int bytesCompleted, int hresult, IntPtr pAsyncCompletionContext, bool synchronous);

		// Token: 0x06005D0F RID: 23823 RVA: 0x00142C1C File Offset: 0x00140E1C
		protected void Complete(int hresult, bool synchronous)
		{
			if (Volatile.Read<Thread>(ref this._threadWhichStartedOperation) == Thread.CurrentThread)
			{
				synchronous = true;
			}
			this._hresult = hresult;
			this._completed = true;
			this._completedSynchronously = synchronous;
			this._mre.Set();
			if (this._callback != null)
			{
				this._callback(this);
			}
		}

		// Token: 0x06005D10 RID: 23824 RVA: 0x00142C78 File Offset: 0x00140E78
		internal void MarkCallToBeginMethodStarted()
		{
			Thread thread = Interlocked.CompareExchange<Thread>(ref this._threadWhichStartedOperation, Thread.CurrentThread, null);
		}

		// Token: 0x06005D11 RID: 23825 RVA: 0x00142C98 File Offset: 0x00140E98
		internal void MarkCallToBeginMethodCompleted()
		{
			Thread thread = Interlocked.Exchange<Thread>(ref this._threadWhichStartedOperation, null);
		}

		// Token: 0x06005D12 RID: 23826 RVA: 0x00142CB4 File Offset: 0x00140EB4
		internal void ReleaseWaitHandleWhenSignaled()
		{
			try
			{
				this._mre.Wait();
			}
			finally
			{
				this._mre.Dispose();
			}
		}

		// Token: 0x06005D13 RID: 23827 RVA: 0x00142CEC File Offset: 0x00140EEC
		internal void SetError(Exception error)
		{
			this._error = ExceptionDispatchInfo.Capture(error);
		}

		// Token: 0x17001B19 RID: 6937
		// (get) Token: 0x06005D14 RID: 23828 RVA: 0x00142CFC File Offset: 0x00140EFC
		// (set) Token: 0x06005D15 RID: 23829 RVA: 0x00142D06 File Offset: 0x00140F06
		internal int HResult
		{
			get
			{
				return this._hresult;
			}
			set
			{
				this._hresult = value;
			}
		}

		// Token: 0x17001B1A RID: 6938
		// (get) Token: 0x06005D16 RID: 23830 RVA: 0x00142D11 File Offset: 0x00140F11
		internal ExceptionDispatchInfo Error
		{
			get
			{
				return this._error;
			}
		}

		// Token: 0x17001B1B RID: 6939
		// (get) Token: 0x06005D17 RID: 23831 RVA: 0x00142D1B File Offset: 0x00140F1B
		public bool IsCompleted
		{
			get
			{
				return this._completed;
			}
		}

		// Token: 0x17001B1C RID: 6940
		// (get) Token: 0x06005D18 RID: 23832 RVA: 0x00142D25 File Offset: 0x00140F25
		public bool CompletedSynchronously
		{
			get
			{
				return this._completedSynchronously;
			}
		}

		// Token: 0x17001B1D RID: 6941
		// (get) Token: 0x06005D19 RID: 23833 RVA: 0x00142D2F File Offset: 0x00140F2F
		public object AsyncState
		{
			get
			{
				return this._asyncState;
			}
		}

		// Token: 0x17001B1E RID: 6942
		// (get) Token: 0x06005D1A RID: 23834 RVA: 0x00142D37 File Offset: 0x00140F37
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				return this._mre.WaitHandle;
			}
		}

		// Token: 0x040030ED RID: 12525
		private ManualResetEventSlim _mre;

		// Token: 0x040030EE RID: 12526
		private AsyncCallback _callback;

		// Token: 0x040030EF RID: 12527
		private object _asyncState;

		// Token: 0x040030F0 RID: 12528
		private volatile bool _completed;

		// Token: 0x040030F1 RID: 12529
		private volatile bool _completedSynchronously;

		// Token: 0x040030F2 RID: 12530
		private volatile int _hresult;

		// Token: 0x040030F3 RID: 12531
		private Thread _threadWhichStartedOperation;

		// Token: 0x040030F4 RID: 12532
		private volatile ExceptionDispatchInfo _error;
	}
}
