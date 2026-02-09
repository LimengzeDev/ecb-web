using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Util;

namespace System.Web
{
	// Token: 0x02000038 RID: 56
	internal sealed class AspNetSynchronizationContext : AspNetSynchronizationContextBase
	{
		// Token: 0x060004CD RID: 1229 RVA: 0x00005FF5 File Offset: 0x000041F5
		internal AspNetSynchronizationContext(ISyncContext syncContext) : this(new AspNetSynchronizationContext.State(new SynchronizationHelper(syncContext)))
		{
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00006008 File Offset: 0x00004208
		private AspNetSynchronizationContext(AspNetSynchronizationContext.State state)
		{
			this._state = state;
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x00006017 File Offset: 0x00004217
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x00006024 File Offset: 0x00004224
		internal override bool AllowAsyncDuringSyncStages
		{
			get
			{
				return this._state.AllowAsyncDuringSyncStages;
			}
			set
			{
				this._state.AllowAsyncDuringSyncStages = value;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x00006032 File Offset: 0x00004232
		internal override bool Enabled
		{
			get
			{
				return this._state.Enabled;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x0000603F File Offset: 0x0000423F
		internal override ExceptionDispatchInfo ExceptionDispatchInfo
		{
			get
			{
				return this._state.Helper.Error;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x00006051 File Offset: 0x00004251
		internal override int PendingOperationsCount
		{
			get
			{
				return this._state.Helper.PendingCount;
			}
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00006063 File Offset: 0x00004263
		internal override void AllowVoidAsyncOperations()
		{
			this._state.AllowVoidAsyncOperations = true;
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00006074 File Offset: 0x00004274
		internal override void AssociateWithCurrentThread()
		{
			IDisposable item = this._state.Helper.EnterSynchronousControl();
			this._state.SyncControlDisassociationActions.Push(item);
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x000060A3 File Offset: 0x000042A3
		internal override void ClearError()
		{
			this._state.Helper.Error = null;
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x000060B6 File Offset: 0x000042B6
		public override SynchronizationContext CreateCopy()
		{
			return new AspNetSynchronizationContext(this._state);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x000060C3 File Offset: 0x000042C3
		internal override void Disable()
		{
			this._state.Enabled = false;
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x000060D4 File Offset: 0x000042D4
		internal override void DisassociateFromCurrentThread()
		{
			IDisposable disposable = this._state.SyncControlDisassociationActions.Pop();
			disposable.Dispose();
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x000060F8 File Offset: 0x000042F8
		internal override void Enable()
		{
			this._state.Enabled = true;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00006106 File Offset: 0x00004306
		public override void OperationCompleted()
		{
			Interlocked.Decrement(ref this._state.VoidAsyncOutstandingOperationCount);
			this._state.Helper.ChangeOperationCount(-1);
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x0000612C File Offset: 0x0000432C
		public override void OperationStarted()
		{
			if (!this.AllowAsyncDuringSyncStages && !this._state.AllowVoidAsyncOperations)
			{
				InvalidOperationException ex = new InvalidOperationException(SR.GetString("Async_operation_cannot_be_started"));
				throw ex;
			}
			this._state.Helper.ChangeOperationCount(1);
			Interlocked.Increment(ref this._state.VoidAsyncOutstandingOperationCount);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00006188 File Offset: 0x00004388
		internal override bool PendingCompletion(WaitCallback callback)
		{
			return this._state.Helper.TrySetCompletionContinuation(delegate
			{
				callback(null);
			});
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x000061C0 File Offset: 0x000043C0
		public override void Post(SendOrPostCallback callback, object state)
		{
			this._state.Helper.QueueAsynchronous(delegate
			{
				callback(state);
			});
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x000061FD File Offset: 0x000043FD
		internal void PostAsync(Func<object, Task> callback, object state)
		{
			this._state.Helper.QueueAsynchronousAsync(callback, state);
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00006214 File Offset: 0x00004414
		internal override void ProhibitVoidAsyncOperations()
		{
			this._state.AllowVoidAsyncOperations = false;
			if (!this.AllowAsyncDuringSyncStages && Volatile.Read(ref this._state.VoidAsyncOutstandingOperationCount) > 0)
			{
				InvalidOperationException source = new InvalidOperationException(SR.GetString("Async_operation_cannot_be_pending"));
				this._state.Helper.Error = ExceptionDispatchInfo.Capture(source);
			}
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00003A85 File Offset: 0x00001C85
		internal override void ResetSyncCaller()
		{
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00003A85 File Offset: 0x00001C85
		internal override void SetSyncCaller()
		{
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00006270 File Offset: 0x00004470
		public override void Send(SendOrPostCallback callback, object state)
		{
			this._state.Helper.QueueSynchronous(delegate
			{
				callback(state);
			});
		}

		// Token: 0x04000112 RID: 274
		private readonly AspNetSynchronizationContext.State _state;

		// Token: 0x020008B5 RID: 2229
		private sealed class State
		{
			// Token: 0x060067B0 RID: 26544 RVA: 0x00170244 File Offset: 0x0016E444
			internal State(SynchronizationHelper helper)
			{
				this.Helper = helper;
			}

			// Token: 0x040035D4 RID: 13780
			internal bool AllowAsyncDuringSyncStages = AppSettings.AllowAsyncDuringSyncStages;

			// Token: 0x040035D5 RID: 13781
			internal volatile bool AllowVoidAsyncOperations;

			// Token: 0x040035D6 RID: 13782
			internal bool Enabled = true;

			// Token: 0x040035D7 RID: 13783
			internal readonly SynchronizationHelper Helper;

			// Token: 0x040035D8 RID: 13784
			internal Stack<IDisposable> SyncControlDisassociationActions = new Stack<IDisposable>(1);

			// Token: 0x040035D9 RID: 13785
			internal int VoidAsyncOutstandingOperationCount;
		}
	}
}
