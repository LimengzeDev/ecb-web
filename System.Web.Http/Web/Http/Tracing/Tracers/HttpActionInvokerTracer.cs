using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000D3 RID: 211
	internal class HttpActionInvokerTracer : IHttpActionInvoker
	{
		// Token: 0x0600055B RID: 1371 RVA: 0x00012F49 File Offset: 0x00011149
		public HttpActionInvokerTracer(IHttpActionInvoker innerInvoker, ITraceWriter traceWriter)
		{
			this._innerInvoker = innerInvoker;
			this._traceWriter = traceWriter;
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00012FDC File Offset: 0x000111DC
		Task<HttpResponseMessage> IHttpActionInvoker.InvokeActionAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
		{
			if (actionContext == null)
			{
				throw new ArgumentNullException("actionContext");
			}
			Action<TraceRecord> beginTrace = delegate(TraceRecord tr)
			{
				tr.Message = Error.Format(SRResources.TraceActionInvokeMessage, new object[]
				{
					FormattingUtilities.ActionInvokeToString(actionContext)
				});
			};
			Func<Task<HttpResponseMessage>> execute = () => this._innerInvoker.InvokeActionAsync(actionContext, cancellationToken);
			Action<TraceRecord, HttpResponseMessage> endTrace = delegate(TraceRecord tr, HttpResponseMessage result)
			{
				if (result != null)
				{
					tr.Status = result.StatusCode;
				}
			};
			Action<TraceRecord> errorTrace = null;
			return this._traceWriter.TraceBeginEndAsync(actionContext.ControllerContext.Request, TraceCategories.ActionCategory, TraceLevel.Info, this._innerInvoker.GetType().Name, "InvokeActionAsync", beginTrace, execute, endTrace, errorTrace);
		}

		// Token: 0x04000191 RID: 401
		private const string InvokeActionAsyncMethodName = "InvokeActionAsync";

		// Token: 0x04000192 RID: 402
		private readonly IHttpActionInvoker _innerInvoker;

		// Token: 0x04000193 RID: 403
		private readonly ITraceWriter _traceWriter;
	}
}
