using System;
using System.Net.WebSockets;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using System.Web.Hosting;
using System.Web.Management;
using System.Web.Util;
using System.Web.WebSockets;

namespace System.Web
{
	// Token: 0x02000048 RID: 72
	internal sealed class WebSocketPipeline : IDisposable, ISyncContext
	{
		// Token: 0x06000569 RID: 1385 RVA: 0x000073D9 File Offset: 0x000055D9
		public WebSocketPipeline(RootedObjects root, HttpContext httpContext, Func<AspNetWebSocketContext, Task> userFunc, string subProtocol)
		{
			this._root = root;
			this._httpContext = httpContext;
			this._userFunc = userFunc;
			this._subProtocol = subProtocol;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00003A85 File Offset: 0x00001C85
		public void Dispose()
		{
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00007400 File Offset: 0x00005600
		public void ProcessRequest()
		{
			Task<AspNetWebSocket> task3 = this.ProcessRequestImplAsync();
			Task task2 = task3.ContinueWith<Task>(delegate(Task<AspNetWebSocket> task)
			{
				if (task.Result == null)
				{
					return null;
				}
				return task.Result.AbortAsync();
			}, TaskContinuationOptions.ExecuteSynchronously).Unwrap();
			task2.ContinueWith<int>((Task _) => UnsafeIISMethods.MgdPostCompletion(this._root.WorkerRequest.RequestContext, RequestNotificationStatus.Continue), TaskContinuationOptions.ExecuteSynchronously);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0000745C File Offset: 0x0000565C
		private ExceptionDispatchInfo DoFlush()
		{
			ExceptionDispatchInfo result;
			try
			{
				this._root.WorkerRequest.FlushResponse(true);
				this._root.WorkerRequest.ExplicitFlush();
				result = null;
			}
			catch (Exception source)
			{
				result = ExceptionDispatchInfo.Capture(source);
			}
			return result;
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x000074AC File Offset: 0x000056AC
		private async Task<AspNetWebSocket> ProcessRequestImplAsync()
		{
			WebSocketPipeline.<>c__DisplayClass9_1 CS$<>8__locals1 = new WebSocketPipeline.<>c__DisplayClass9_1();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.webSocket = null;
			try
			{
				this._root.WorkerRequest.SuppressSendResponseNotifications();
				ExceptionDispatchInfo flushExceptionDispatchInfo = this.DoFlush();
				UnmanagedWebSocketContext webSocketContext = this._root.WorkerRequest.GetWebSocketContext();
				WebSocketPipe pipe = (webSocketContext != null) ? new WebSocketPipe(webSocketContext, PerfCounters.Instance) : null;
				CS$<>8__locals1.webSocket = new AspNetWebSocket(pipe, this._subProtocol);
				this._httpContext.CompleteTransitionToWebSocket();
				AspNetSynchronizationContext aspNetSynchronizationContext = new AspNetSynchronizationContext(this);
				this._httpContext.SyncContext = aspNetSynchronizationContext;
				bool webSocketRequestSucceeded = false;
				try
				{
					WebSocketPipeline.<>c__DisplayClass9_0 CS$<>8__locals2 = new WebSocketPipeline.<>c__DisplayClass9_0();
					CS$<>8__locals2.CS$<>8__locals1 = CS$<>8__locals1;
					AspNetWebSocketManager.Current.Add(CS$<>8__locals2.CS$<>8__locals1.webSocket);
					PerfCounters.IncrementCounter(AppPerfCounter.REQUESTS_TOTAL_WEBSOCKETS);
					CS$<>8__locals2.task = null;
					aspNetSynchronizationContext.Send(delegate(object _)
					{
						CS$<>8__locals2.task = CS$<>8__locals2.CS$<>8__locals1.<>4__this._userFunc(new AspNetWebSocketContextImpl(new HttpContextWrapper(CS$<>8__locals2.CS$<>8__locals1.<>4__this._httpContext), CS$<>8__locals2.CS$<>8__locals1.<>4__this._root.WorkerRequest, CS$<>8__locals2.CS$<>8__locals1.webSocket));
					}, null);
					ExceptionDispatchInfo exceptionDispatchInfo = aspNetSynchronizationContext.ExceptionDispatchInfo;
					if (exceptionDispatchInfo != null)
					{
						exceptionDispatchInfo.Throw();
					}
					this._userFunc = null;
					await CS$<>8__locals2.task.ConfigureAwait(false);
					if (flushExceptionDispatchInfo != null)
					{
						flushExceptionDispatchInfo.Throw();
					}
					if (CS$<>8__locals2.CS$<>8__locals1.webSocket.State != WebSocketState.Aborted)
					{
						webSocketRequestSucceeded = true;
						PerfCounters.IncrementCounter(AppPerfCounter.REQUESTS_SUCCEEDED_WEBSOCKETS);
					}
					CS$<>8__locals2 = null;
				}
				finally
				{
					this._isProcessingComplete = true;
					CS$<>8__locals1.webSocket.DisposeInternal();
					AspNetWebSocketManager.Current.Remove(CS$<>8__locals1.webSocket);
					if (!webSocketRequestSucceeded)
					{
						PerfCounters.IncrementCounter(AppPerfCounter.REQUESTS_FAILED_WEBSOCKETS);
					}
				}
				flushExceptionDispatchInfo = null;
			}
			catch (Exception e)
			{
				WebBaseEvent.RaiseRuntimeError(e, null);
			}
			return CS$<>8__locals1.webSocket;
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x000074F1 File Offset: 0x000056F1
		HttpContext ISyncContext.HttpContext
		{
			get
			{
				if (!this._isProcessingComplete)
				{
					return this._httpContext;
				}
				return null;
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00007508 File Offset: 0x00005708
		ISyncContextLock ISyncContext.Enter()
		{
			ThreadContext threadContext = new ThreadContext(this._httpContext);
			threadContext.AssociateWithCurrentThread(this._httpContext.UsesImpersonation);
			return threadContext;
		}

		// Token: 0x0400013E RID: 318
		private readonly RootedObjects _root;

		// Token: 0x0400013F RID: 319
		private readonly HttpContext _httpContext;

		// Token: 0x04000140 RID: 320
		private volatile bool _isProcessingComplete;

		// Token: 0x04000141 RID: 321
		private Func<AspNetWebSocketContext, Task> _userFunc;

		// Token: 0x04000142 RID: 322
		private readonly string _subProtocol;
	}
}
