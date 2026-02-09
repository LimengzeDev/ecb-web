using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.UI
{
	// Token: 0x02000238 RID: 568
	internal sealed class PageAsyncTaskApm : IPageAsyncTask
	{
		// Token: 0x06001ABA RID: 6842 RVA: 0x00053D31 File Offset: 0x00051F31
		public PageAsyncTaskApm(BeginEventHandler beginHandler, EndEventHandler endHandler, object state)
		{
			this._beginHandler = beginHandler;
			this._endHandler = endHandler;
			this._state = state;
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x00053D50 File Offset: 0x00051F50
		public async Task ExecuteAsync(object sender, EventArgs e, CancellationToken cancellationToken)
		{
			TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
			IAsyncResult asyncResult = this._beginHandler(sender, e, delegate(IAsyncResult _)
			{
				taskCompletionSource.SetResult(null);
			}, this._state);
			await taskCompletionSource.Task;
			this._endHandler(asyncResult);
		}

		// Token: 0x04001851 RID: 6225
		private readonly BeginEventHandler _beginHandler;

		// Token: 0x04001852 RID: 6226
		private readonly EndEventHandler _endHandler;

		// Token: 0x04001853 RID: 6227
		private readonly object _state;
	}
}
