using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Util;

namespace System.Web.UI
{
	// Token: 0x02000236 RID: 566
	public sealed class PageAsyncTask
	{
		// Token: 0x06001AA5 RID: 6821 RVA: 0x00053BA8 File Offset: 0x00051DA8
		public PageAsyncTask(BeginEventHandler beginHandler, EndEventHandler endHandler, EndEventHandler timeoutHandler, object state) : this(beginHandler, endHandler, timeoutHandler, state, false)
		{
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x00053BB6 File Offset: 0x00051DB6
		public PageAsyncTask(BeginEventHandler beginHandler, EndEventHandler endHandler, EndEventHandler timeoutHandler, object state, bool executeInParallel) : this(beginHandler, endHandler, timeoutHandler, state, executeInParallel, SynchronizationContextUtil.CurrentMode)
		{
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x00053BCC File Offset: 0x00051DCC
		internal PageAsyncTask(BeginEventHandler beginHandler, EndEventHandler endHandler, EndEventHandler timeoutHandler, object state, bool executeInParallel, SynchronizationContextMode currentMode)
		{
			if (beginHandler == null)
			{
				throw new ArgumentNullException("beginHandler");
			}
			if (endHandler == null)
			{
				throw new ArgumentNullException("endHandler");
			}
			if (timeoutHandler != null || executeInParallel)
			{
				SynchronizationContextUtil.ValidateMode(currentMode, SynchronizationContextMode.Legacy, "SynchronizationContextUtil_PageAsyncTaskTimeoutHandlerParallelNotCompatible");
			}
			this.BeginHandler = beginHandler;
			this.EndHandler = endHandler;
			this.TimeoutHandler = timeoutHandler;
			this.State = state;
			this.ExecuteInParallel = executeInParallel;
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x00053C36 File Offset: 0x00051E36
		public PageAsyncTask(Func<Task> handler) : this(PageAsyncTask.WrapParameterlessTaskHandler(handler))
		{
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x00053C44 File Offset: 0x00051E44
		public PageAsyncTask(Func<CancellationToken, Task> handler) : this(handler, SynchronizationContextUtil.CurrentMode)
		{
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x00053C52 File Offset: 0x00051E52
		internal PageAsyncTask(Func<CancellationToken, Task> handler, SynchronizationContextMode currentMode)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			SynchronizationContextUtil.ValidateMode(currentMode, SynchronizationContextMode.Normal, "SynchronizationContextUtil_TaskReturningPageAsyncMethodsNotCompatible");
			this.TaskHandler = handler;
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06001AAB RID: 6827 RVA: 0x00053C7B File Offset: 0x00051E7B
		// (set) Token: 0x06001AAC RID: 6828 RVA: 0x00053C83 File Offset: 0x00051E83
		public BeginEventHandler BeginHandler { get; private set; }

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06001AAD RID: 6829 RVA: 0x00053C8C File Offset: 0x00051E8C
		// (set) Token: 0x06001AAE RID: 6830 RVA: 0x00053C94 File Offset: 0x00051E94
		public EndEventHandler EndHandler { get; private set; }

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06001AAF RID: 6831 RVA: 0x00053C9D File Offset: 0x00051E9D
		// (set) Token: 0x06001AB0 RID: 6832 RVA: 0x00053CA5 File Offset: 0x00051EA5
		public bool ExecuteInParallel { get; private set; }

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06001AB1 RID: 6833 RVA: 0x00053CAE File Offset: 0x00051EAE
		// (set) Token: 0x06001AB2 RID: 6834 RVA: 0x00053CB6 File Offset: 0x00051EB6
		public object State { get; private set; }

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06001AB3 RID: 6835 RVA: 0x00053CBF File Offset: 0x00051EBF
		// (set) Token: 0x06001AB4 RID: 6836 RVA: 0x00053CC7 File Offset: 0x00051EC7
		public EndEventHandler TimeoutHandler { get; private set; }

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06001AB5 RID: 6837 RVA: 0x00053CD0 File Offset: 0x00051ED0
		// (set) Token: 0x06001AB6 RID: 6838 RVA: 0x00053CD8 File Offset: 0x00051ED8
		internal Func<CancellationToken, Task> TaskHandler { get; private set; }

		// Token: 0x06001AB7 RID: 6839 RVA: 0x00053CE4 File Offset: 0x00051EE4
		private static Func<CancellationToken, Task> WrapParameterlessTaskHandler(Func<Task> handler)
		{
			if (handler == null)
			{
				return null;
			}
			return (CancellationToken _) => handler();
		}
	}
}
