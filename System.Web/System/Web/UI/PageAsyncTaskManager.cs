using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.UI
{
	// Token: 0x0200023A RID: 570
	internal sealed class PageAsyncTaskManager
	{
		// Token: 0x06001ABD RID: 6845 RVA: 0x00053DA5 File Offset: 0x00051FA5
		public void EnqueueTask(IPageAsyncTask task)
		{
			if (this._executeTasksAsyncHasCompleted)
			{
				throw new InvalidOperationException(SR.GetString("PageAsyncManager_CannotEnqueue"));
			}
			this._registeredTasks.Enqueue(task);
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x00053DCC File Offset: 0x00051FCC
		public async Task ExecuteTasksAsync(object sender, EventArgs e, CancellationToken cancellationToken, AspNetSynchronizationContextBase syncContext, IRequestCompletedNotifier requestCompletedNotifier)
		{
			try
			{
				while (this._registeredTasks.Count > 0)
				{
					cancellationToken.ThrowIfCancellationRequested();
					if (requestCompletedNotifier.IsRequestCompleted)
					{
						break;
					}
					IPageAsyncTask pageAsyncTask = this._registeredTasks.Dequeue();
					using (syncContext.AllowVoidAsyncOperationsBlock())
					{
						await pageAsyncTask.ExecuteAsync(sender, e, cancellationToken);
					}
					IDisposable disposable = null;
				}
			}
			finally
			{
				this._executeTasksAsyncHasCompleted = true;
			}
		}

		// Token: 0x04001854 RID: 6228
		private bool _executeTasksAsyncHasCompleted;

		// Token: 0x04001855 RID: 6229
		private readonly Queue<IPageAsyncTask> _registeredTasks = new Queue<IPageAsyncTask>();
	}
}
