using System;
using System.Security.Permissions;
using System.Threading;

namespace System.ComponentModel
{
	// Token: 0x02000515 RID: 1301
	[SRDescription("BackgroundWorker_Desc")]
	[DefaultEvent("DoWork")]
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class BackgroundWorker : Component
	{
		// Token: 0x06003145 RID: 12613 RVA: 0x000DEAA1 File Offset: 0x000DCCA1
		[__DynamicallyInvokable]
		public BackgroundWorker()
		{
			this.threadStart = new BackgroundWorker.WorkerThreadStartDelegate(this.WorkerThreadStart);
			this.operationCompleted = new SendOrPostCallback(this.AsyncOperationCompleted);
			this.progressReporter = new SendOrPostCallback(this.ProgressReporter);
		}

		// Token: 0x06003146 RID: 12614 RVA: 0x000DEADF File Offset: 0x000DCCDF
		private void AsyncOperationCompleted(object arg)
		{
			this.isRunning = false;
			this.cancellationPending = false;
			this.OnRunWorkerCompleted((RunWorkerCompletedEventArgs)arg);
		}

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x06003147 RID: 12615 RVA: 0x000DEAFB File Offset: 0x000DCCFB
		[Browsable(false)]
		[SRDescription("BackgroundWorker_CancellationPending")]
		[__DynamicallyInvokable]
		public bool CancellationPending
		{
			[__DynamicallyInvokable]
			get
			{
				return this.cancellationPending;
			}
		}

		// Token: 0x06003148 RID: 12616 RVA: 0x000DEB03 File Offset: 0x000DCD03
		[__DynamicallyInvokable]
		public void CancelAsync()
		{
			if (!this.WorkerSupportsCancellation)
			{
				throw new InvalidOperationException(SR.GetString("BackgroundWorker_WorkerDoesntSupportCancellation"));
			}
			this.cancellationPending = true;
		}

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x06003149 RID: 12617 RVA: 0x000DEB24 File Offset: 0x000DCD24
		// (remove) Token: 0x0600314A RID: 12618 RVA: 0x000DEB37 File Offset: 0x000DCD37
		[SRCategory("PropertyCategoryAsynchronous")]
		[SRDescription("BackgroundWorker_DoWork")]
		[__DynamicallyInvokable]
		public event DoWorkEventHandler DoWork
		{
			[__DynamicallyInvokable]
			add
			{
				base.Events.AddHandler(BackgroundWorker.doWorkKey, value);
			}
			[__DynamicallyInvokable]
			remove
			{
				base.Events.RemoveHandler(BackgroundWorker.doWorkKey, value);
			}
		}

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x0600314B RID: 12619 RVA: 0x000DEB4A File Offset: 0x000DCD4A
		[Browsable(false)]
		[SRDescription("BackgroundWorker_IsBusy")]
		[__DynamicallyInvokable]
		public bool IsBusy
		{
			[__DynamicallyInvokable]
			get
			{
				return this.isRunning;
			}
		}

		// Token: 0x0600314C RID: 12620 RVA: 0x000DEB54 File Offset: 0x000DCD54
		[__DynamicallyInvokable]
		protected virtual void OnDoWork(DoWorkEventArgs e)
		{
			DoWorkEventHandler doWorkEventHandler = (DoWorkEventHandler)base.Events[BackgroundWorker.doWorkKey];
			if (doWorkEventHandler != null)
			{
				doWorkEventHandler(this, e);
			}
		}

		// Token: 0x0600314D RID: 12621 RVA: 0x000DEB84 File Offset: 0x000DCD84
		[__DynamicallyInvokable]
		protected virtual void OnRunWorkerCompleted(RunWorkerCompletedEventArgs e)
		{
			RunWorkerCompletedEventHandler runWorkerCompletedEventHandler = (RunWorkerCompletedEventHandler)base.Events[BackgroundWorker.runWorkerCompletedKey];
			if (runWorkerCompletedEventHandler != null)
			{
				runWorkerCompletedEventHandler(this, e);
			}
		}

		// Token: 0x0600314E RID: 12622 RVA: 0x000DEBB4 File Offset: 0x000DCDB4
		[__DynamicallyInvokable]
		protected virtual void OnProgressChanged(ProgressChangedEventArgs e)
		{
			ProgressChangedEventHandler progressChangedEventHandler = (ProgressChangedEventHandler)base.Events[BackgroundWorker.progressChangedKey];
			if (progressChangedEventHandler != null)
			{
				progressChangedEventHandler(this, e);
			}
		}

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x0600314F RID: 12623 RVA: 0x000DEBE2 File Offset: 0x000DCDE2
		// (remove) Token: 0x06003150 RID: 12624 RVA: 0x000DEBF5 File Offset: 0x000DCDF5
		[SRCategory("PropertyCategoryAsynchronous")]
		[SRDescription("BackgroundWorker_ProgressChanged")]
		[__DynamicallyInvokable]
		public event ProgressChangedEventHandler ProgressChanged
		{
			[__DynamicallyInvokable]
			add
			{
				base.Events.AddHandler(BackgroundWorker.progressChangedKey, value);
			}
			[__DynamicallyInvokable]
			remove
			{
				base.Events.RemoveHandler(BackgroundWorker.progressChangedKey, value);
			}
		}

		// Token: 0x06003151 RID: 12625 RVA: 0x000DEC08 File Offset: 0x000DCE08
		private void ProgressReporter(object arg)
		{
			this.OnProgressChanged((ProgressChangedEventArgs)arg);
		}

		// Token: 0x06003152 RID: 12626 RVA: 0x000DEC16 File Offset: 0x000DCE16
		[__DynamicallyInvokable]
		public void ReportProgress(int percentProgress)
		{
			this.ReportProgress(percentProgress, null);
		}

		// Token: 0x06003153 RID: 12627 RVA: 0x000DEC20 File Offset: 0x000DCE20
		[__DynamicallyInvokable]
		public void ReportProgress(int percentProgress, object userState)
		{
			if (!this.WorkerReportsProgress)
			{
				throw new InvalidOperationException(SR.GetString("BackgroundWorker_WorkerDoesntReportProgress"));
			}
			ProgressChangedEventArgs progressChangedEventArgs = new ProgressChangedEventArgs(percentProgress, userState);
			if (this.asyncOperation != null)
			{
				this.asyncOperation.Post(this.progressReporter, progressChangedEventArgs);
				return;
			}
			this.progressReporter(progressChangedEventArgs);
		}

		// Token: 0x06003154 RID: 12628 RVA: 0x000DEC74 File Offset: 0x000DCE74
		[__DynamicallyInvokable]
		public void RunWorkerAsync()
		{
			this.RunWorkerAsync(null);
		}

		// Token: 0x06003155 RID: 12629 RVA: 0x000DEC80 File Offset: 0x000DCE80
		[__DynamicallyInvokable]
		public void RunWorkerAsync(object argument)
		{
			if (this.isRunning)
			{
				throw new InvalidOperationException(SR.GetString("BackgroundWorker_WorkerAlreadyRunning"));
			}
			this.isRunning = true;
			this.cancellationPending = false;
			this.asyncOperation = AsyncOperationManager.CreateOperation(null);
			this.threadStart.BeginInvoke(argument, null, null);
		}

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x06003156 RID: 12630 RVA: 0x000DECCE File Offset: 0x000DCECE
		// (remove) Token: 0x06003157 RID: 12631 RVA: 0x000DECE1 File Offset: 0x000DCEE1
		[SRCategory("PropertyCategoryAsynchronous")]
		[SRDescription("BackgroundWorker_RunWorkerCompleted")]
		[__DynamicallyInvokable]
		public event RunWorkerCompletedEventHandler RunWorkerCompleted
		{
			[__DynamicallyInvokable]
			add
			{
				base.Events.AddHandler(BackgroundWorker.runWorkerCompletedKey, value);
			}
			[__DynamicallyInvokable]
			remove
			{
				base.Events.RemoveHandler(BackgroundWorker.runWorkerCompletedKey, value);
			}
		}

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x06003158 RID: 12632 RVA: 0x000DECF4 File Offset: 0x000DCEF4
		// (set) Token: 0x06003159 RID: 12633 RVA: 0x000DECFC File Offset: 0x000DCEFC
		[SRCategory("PropertyCategoryAsynchronous")]
		[SRDescription("BackgroundWorker_WorkerReportsProgress")]
		[DefaultValue(false)]
		[__DynamicallyInvokable]
		public bool WorkerReportsProgress
		{
			[__DynamicallyInvokable]
			get
			{
				return this.workerReportsProgress;
			}
			[__DynamicallyInvokable]
			set
			{
				this.workerReportsProgress = value;
			}
		}

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x0600315A RID: 12634 RVA: 0x000DED05 File Offset: 0x000DCF05
		// (set) Token: 0x0600315B RID: 12635 RVA: 0x000DED0D File Offset: 0x000DCF0D
		[SRCategory("PropertyCategoryAsynchronous")]
		[SRDescription("BackgroundWorker_WorkerSupportsCancellation")]
		[DefaultValue(false)]
		[__DynamicallyInvokable]
		public bool WorkerSupportsCancellation
		{
			[__DynamicallyInvokable]
			get
			{
				return this.canCancelWorker;
			}
			[__DynamicallyInvokable]
			set
			{
				this.canCancelWorker = value;
			}
		}

		// Token: 0x0600315C RID: 12636 RVA: 0x000DED18 File Offset: 0x000DCF18
		private void WorkerThreadStart(object argument)
		{
			object result = null;
			Exception error = null;
			bool cancelled = false;
			try
			{
				DoWorkEventArgs doWorkEventArgs = new DoWorkEventArgs(argument);
				this.OnDoWork(doWorkEventArgs);
				if (doWorkEventArgs.Cancel)
				{
					cancelled = true;
				}
				else
				{
					result = doWorkEventArgs.Result;
				}
			}
			catch (Exception ex)
			{
				error = ex;
			}
			RunWorkerCompletedEventArgs arg = new RunWorkerCompletedEventArgs(result, error, cancelled);
			this.asyncOperation.PostOperationCompleted(this.operationCompleted, arg);
		}

		// Token: 0x040028F8 RID: 10488
		private static readonly object doWorkKey = new object();

		// Token: 0x040028F9 RID: 10489
		private static readonly object runWorkerCompletedKey = new object();

		// Token: 0x040028FA RID: 10490
		private static readonly object progressChangedKey = new object();

		// Token: 0x040028FB RID: 10491
		private bool canCancelWorker;

		// Token: 0x040028FC RID: 10492
		private bool workerReportsProgress;

		// Token: 0x040028FD RID: 10493
		private bool cancellationPending;

		// Token: 0x040028FE RID: 10494
		private bool isRunning;

		// Token: 0x040028FF RID: 10495
		private AsyncOperation asyncOperation;

		// Token: 0x04002900 RID: 10496
		private readonly BackgroundWorker.WorkerThreadStartDelegate threadStart;

		// Token: 0x04002901 RID: 10497
		private readonly SendOrPostCallback operationCompleted;

		// Token: 0x04002902 RID: 10498
		private readonly SendOrPostCallback progressReporter;

		// Token: 0x0200088C RID: 2188
		// (Invoke) Token: 0x06004560 RID: 17760
		private delegate void WorkerThreadStartDelegate(object argument);
	}
}
