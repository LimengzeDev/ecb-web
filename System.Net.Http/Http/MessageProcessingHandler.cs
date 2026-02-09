using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x02000047 RID: 71
	public abstract class MessageProcessingHandler : DelegatingHandler
	{
		// Token: 0x060003F2 RID: 1010 RVA: 0x0000FA0A File Offset: 0x0000DC0A
		protected MessageProcessingHandler()
		{
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0000FA12 File Offset: 0x0000DC12
		protected MessageProcessingHandler(HttpMessageHandler innerHandler) : base(innerHandler)
		{
		}

		// Token: 0x060003F4 RID: 1012
		protected abstract HttpRequestMessage ProcessRequest(HttpRequestMessage request, CancellationToken cancellationToken);

		// Token: 0x060003F5 RID: 1013
		protected abstract HttpResponseMessage ProcessResponse(HttpResponseMessage response, CancellationToken cancellationToken);

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000FAF0 File Offset: 0x0000DCF0
		protected internal sealed override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request", SR.net_http_handler_norequest);
			}
			TaskCompletionSource<HttpResponseMessage> tcs = new TaskCompletionSource<HttpResponseMessage>();
			try
			{
				HttpRequestMessage request2 = this.ProcessRequest(request, cancellationToken);
				Task<HttpResponseMessage> task2 = base.SendAsync(request2, cancellationToken);
				task2.ContinueWithStandard(delegate(Task<HttpResponseMessage> task)
				{
					if (task.IsFaulted)
					{
						tcs.TrySetException(task.Exception.GetBaseException());
						return;
					}
					if (task.IsCanceled)
					{
						tcs.TrySetCanceled();
						return;
					}
					if (task.Result == null)
					{
						tcs.TrySetException(new InvalidOperationException(SR.net_http_handler_noresponse));
						return;
					}
					try
					{
						HttpResponseMessage result = this.ProcessResponse(task.Result, cancellationToken);
						tcs.TrySetResult(result);
					}
					catch (OperationCanceledException e2)
					{
						MessageProcessingHandler.HandleCanceledOperations(cancellationToken, tcs, e2);
					}
					catch (Exception exception2)
					{
						tcs.TrySetException(exception2);
					}
				});
			}
			catch (OperationCanceledException e)
			{
				MessageProcessingHandler.HandleCanceledOperations(cancellationToken, tcs, e);
			}
			catch (Exception exception)
			{
				tcs.TrySetException(exception);
			}
			return tcs.Task;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000FBC4 File Offset: 0x0000DDC4
		private static void HandleCanceledOperations(CancellationToken cancellationToken, TaskCompletionSource<HttpResponseMessage> tcs, OperationCanceledException e)
		{
			if (cancellationToken.IsCancellationRequested && e.CancellationToken == cancellationToken)
			{
				tcs.TrySetCanceled();
				return;
			}
			tcs.TrySetException(e);
		}
	}
}
