using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000E5 RID: 229
	internal class MessageHandlerTracer : DelegatingHandler
	{
		// Token: 0x060005CC RID: 1484 RVA: 0x00014FBC File Offset: 0x000131BC
		public MessageHandlerTracer(DelegatingHandler innerHandler, ITraceWriter traceWriter)
		{
			this._innerHandler = innerHandler;
			this._traceWriter = traceWriter;
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00015004 File Offset: 0x00013204
		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			Action<TraceRecord> beginTrace = null;
			Func<Task<HttpResponseMessage>> execute = () => this.<>n__FabricatedMethod5(request, cancellationToken);
			Action<TraceRecord, HttpResponseMessage> endTrace = delegate(TraceRecord tr, HttpResponseMessage response)
			{
				if (response != null)
				{
					tr.Status = response.StatusCode;
				}
			};
			Action<TraceRecord> errorTrace = null;
			return this._traceWriter.TraceBeginEndAsync(request, TraceCategories.MessageHandlersCategory, TraceLevel.Info, this._innerHandler.GetType().Name, "SendAsync", beginTrace, execute, endTrace, errorTrace);
		}

		// Token: 0x040001C7 RID: 455
		private const string SendAsyncMethodName = "SendAsync";

		// Token: 0x040001C8 RID: 456
		private readonly DelegatingHandler _innerHandler;

		// Token: 0x040001C9 RID: 457
		private readonly ITraceWriter _traceWriter;
	}
}
