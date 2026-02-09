using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Hosting;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000D7 RID: 215
	internal class HttpControllerTracer : IHttpController, IDisposable
	{
		// Token: 0x06000568 RID: 1384 RVA: 0x00013377 File Offset: 0x00011577
		public HttpControllerTracer(HttpRequestMessage request, IHttpController innerController, ITraceWriter traceWriter)
		{
			this._innerController = innerController;
			this._request = request;
			this._traceWriter = traceWriter;
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00013394 File Offset: 0x00011594
		void IDisposable.Dispose()
		{
			IDisposable disposable = this._innerController as IDisposable;
			if (disposable != null)
			{
				Action<TraceRecord> beginTrace = null;
				Action execute = new Action(disposable.Dispose);
				Action<TraceRecord> endTrace = null;
				Action<TraceRecord> errorTrace = null;
				this._traceWriter.TraceBeginEnd(this._request, TraceCategories.ControllersCategory, TraceLevel.Info, this._innerController.GetType().Name, "Dispose", beginTrace, execute, endTrace, errorTrace);
			}
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x000134BC File Offset: 0x000116BC
		Task<HttpResponseMessage> IHttpController.ExecuteAsync(HttpControllerContext controllerContext, CancellationToken cancellationToken)
		{
			Action<TraceRecord> beginTrace = null;
			Func<Task<HttpResponseMessage>> execute = delegate()
			{
				controllerContext.Controller = HttpControllerTracer.ActualController(controllerContext.Controller);
				return this._innerController.ExecuteAsync(controllerContext, cancellationToken).Finally(delegate()
				{
					IDisposable disposable = this._innerController as IDisposable;
					IList<IDisposable> list;
					if (disposable != null && this._request.Properties.TryGetValue(HttpPropertyKeys.DisposableRequestResourcesKey, out list))
					{
						list.Remove(disposable);
						list.Add(this);
					}
				}, false);
			};
			Action<TraceRecord, HttpResponseMessage> endTrace = delegate(TraceRecord tr, HttpResponseMessage response)
			{
				if (response != null)
				{
					tr.Status = response.StatusCode;
				}
			};
			Action<TraceRecord> errorTrace = null;
			return this._traceWriter.TraceBeginEndAsync(controllerContext.Request, TraceCategories.ControllersCategory, TraceLevel.Info, this._innerController.GetType().Name, "ExecuteAsync", beginTrace, execute, endTrace, errorTrace);
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0001354C File Offset: 0x0001174C
		public static IHttpController ActualController(IHttpController controller)
		{
			HttpControllerTracer httpControllerTracer = controller as HttpControllerTracer;
			if (httpControllerTracer != null)
			{
				return httpControllerTracer._innerController;
			}
			return controller;
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0001356B File Offset: 0x0001176B
		public static Type ActualControllerType(IHttpController controller)
		{
			return HttpControllerTracer.ActualController(controller).GetType();
		}

		// Token: 0x0400019D RID: 413
		private const string DisposeMethodName = "Dispose";

		// Token: 0x0400019E RID: 414
		private const string ExecuteAsyncMethodName = "ExecuteAsync";

		// Token: 0x0400019F RID: 415
		private readonly IHttpController _innerController;

		// Token: 0x040001A0 RID: 416
		private readonly HttpRequestMessage _request;

		// Token: 0x040001A1 RID: 417
		private readonly ITraceWriter _traceWriter;
	}
}
