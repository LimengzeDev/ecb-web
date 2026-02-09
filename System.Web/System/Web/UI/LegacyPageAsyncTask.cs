using System;
using System.Threading;

namespace System.Web.UI
{
	// Token: 0x020002D5 RID: 725
	internal sealed class LegacyPageAsyncTask
	{
		// Token: 0x060021B8 RID: 8632 RVA: 0x0006E051 File Offset: 0x0006C251
		internal LegacyPageAsyncTask(BeginEventHandler beginHandler, EndEventHandler endHandler, EndEventHandler timeoutHandler, object state, bool executeInParallel)
		{
			this._beginHandler = beginHandler;
			this._endHandler = endHandler;
			this._timeoutHandler = timeoutHandler;
			this._state = state;
			this._executeInParallel = executeInParallel;
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x060021B9 RID: 8633 RVA: 0x0006E07E File Offset: 0x0006C27E
		public BeginEventHandler BeginHandler
		{
			get
			{
				return this._beginHandler;
			}
		}

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x060021BA RID: 8634 RVA: 0x0006E086 File Offset: 0x0006C286
		public EndEventHandler EndHandler
		{
			get
			{
				return this._endHandler;
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x060021BB RID: 8635 RVA: 0x0006E08E File Offset: 0x0006C28E
		public EndEventHandler TimeoutHandler
		{
			get
			{
				return this._timeoutHandler;
			}
		}

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x060021BC RID: 8636 RVA: 0x0006E096 File Offset: 0x0006C296
		public object State
		{
			get
			{
				return this._state;
			}
		}

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x060021BD RID: 8637 RVA: 0x0006E09E File Offset: 0x0006C29E
		public bool ExecuteInParallel
		{
			get
			{
				return this._executeInParallel;
			}
		}

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x060021BE RID: 8638 RVA: 0x0006E0A6 File Offset: 0x0006C2A6
		internal bool Started
		{
			get
			{
				return this._started;
			}
		}

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x060021BF RID: 8639 RVA: 0x0006E0AE File Offset: 0x0006C2AE
		internal bool CompletedSynchronously
		{
			get
			{
				return this._completedSynchronously;
			}
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x060021C0 RID: 8640 RVA: 0x0006E0B6 File Offset: 0x0006C2B6
		internal bool Completed
		{
			get
			{
				return this._completed;
			}
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x060021C1 RID: 8641 RVA: 0x0006E0BE File Offset: 0x0006C2BE
		internal IAsyncResult AsyncResult
		{
			get
			{
				return this._asyncResult;
			}
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x060021C2 RID: 8642 RVA: 0x0006E0C6 File Offset: 0x0006C2C6
		internal Exception Error
		{
			get
			{
				return this._error;
			}
		}

		// Token: 0x060021C3 RID: 8643 RVA: 0x0006E0D0 File Offset: 0x0006C2D0
		internal void Start(LegacyPageAsyncTaskManager manager, object source, EventArgs args)
		{
			this._taskManager = manager;
			this._completionCallback = new AsyncCallback(this.OnAsyncTaskCompletion);
			this._started = true;
			try
			{
				IAsyncResult asyncResult = this._beginHandler(source, args, this._completionCallback, this._state);
				if (asyncResult == null)
				{
					throw new InvalidOperationException(SR.GetString("Async_null_asyncresult"));
				}
				if (this._asyncResult == null)
				{
					this._asyncResult = asyncResult;
				}
			}
			catch (Exception error)
			{
				this._error = error;
				this._completed = true;
				this._completedSynchronously = true;
				this._taskManager.TaskCompleted(true);
			}
		}

		// Token: 0x060021C4 RID: 8644 RVA: 0x0006E170 File Offset: 0x0006C370
		private void OnAsyncTaskCompletion(IAsyncResult ar)
		{
			if (this._asyncResult == null)
			{
				this._asyncResult = ar;
			}
			this.CompleteTask(false);
		}

		// Token: 0x060021C5 RID: 8645 RVA: 0x0006E188 File Offset: 0x0006C388
		internal void ForceTimeout(bool syncCaller)
		{
			this.CompleteTask(true, syncCaller);
		}

		// Token: 0x060021C6 RID: 8646 RVA: 0x0006E192 File Offset: 0x0006C392
		private void CompleteTask(bool timedOut)
		{
			this.CompleteTask(timedOut, false);
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x0006E19C File Offset: 0x0006C39C
		private void CompleteTask(bool timedOut, bool syncTimeoutCaller)
		{
			if (Interlocked.Exchange(ref this._completionMethodLock, 1) != 0)
			{
				return;
			}
			bool flag = false;
			bool flag2;
			if (timedOut)
			{
				flag2 = !syncTimeoutCaller;
			}
			else
			{
				this._completedSynchronously = this._asyncResult.CompletedSynchronously;
				flag2 = !this._completedSynchronously;
			}
			HttpApplication application = this._taskManager.Application;
			try
			{
				if (flag2)
				{
					using (application.Context.SyncContext.AcquireThreadLock())
					{
						ThreadContext threadContext = null;
						try
						{
							threadContext = application.OnThreadEnter();
							if (timedOut)
							{
								if (this._timeoutHandler != null)
								{
									this._timeoutHandler(this._asyncResult);
								}
							}
							else
							{
								this._endHandler(this._asyncResult);
							}
						}
						finally
						{
							if (threadContext != null)
							{
								threadContext.DisassociateFromCurrentThread();
							}
						}
						goto IL_D9;
					}
				}
				if (timedOut)
				{
					if (this._timeoutHandler != null)
					{
						this._timeoutHandler(this._asyncResult);
					}
				}
				else
				{
					this._endHandler(this._asyncResult);
				}
				IL_D9:;
			}
			catch (ThreadAbortException ex)
			{
				this._error = ex;
				HttpApplication.CancelModuleException ex2 = ex.ExceptionState as HttpApplication.CancelModuleException;
				if (ex2 != null && !ex2.Timeout)
				{
					using (application.Context.SyncContext.AcquireThreadLock())
					{
						if (!application.IsRequestCompleted)
						{
							flag = true;
							application.CompleteRequest();
						}
					}
					this._error = null;
				}
				Thread.ResetAbort();
			}
			catch (Exception error)
			{
				this._error = error;
			}
			this._completed = true;
			this._taskManager.TaskCompleted(this._completedSynchronously);
			if (flag)
			{
				this._taskManager.CompleteAllTasksNow(false);
			}
		}

		// Token: 0x04001BE0 RID: 7136
		private BeginEventHandler _beginHandler;

		// Token: 0x04001BE1 RID: 7137
		private EndEventHandler _endHandler;

		// Token: 0x04001BE2 RID: 7138
		private EndEventHandler _timeoutHandler;

		// Token: 0x04001BE3 RID: 7139
		private object _state;

		// Token: 0x04001BE4 RID: 7140
		private bool _executeInParallel;

		// Token: 0x04001BE5 RID: 7141
		private LegacyPageAsyncTaskManager _taskManager;

		// Token: 0x04001BE6 RID: 7142
		private int _completionMethodLock;

		// Token: 0x04001BE7 RID: 7143
		private bool _started;

		// Token: 0x04001BE8 RID: 7144
		private bool _completed;

		// Token: 0x04001BE9 RID: 7145
		private bool _completedSynchronously;

		// Token: 0x04001BEA RID: 7146
		private AsyncCallback _completionCallback;

		// Token: 0x04001BEB RID: 7147
		private IAsyncResult _asyncResult;

		// Token: 0x04001BEC RID: 7148
		private Exception _error;
	}
}
