using System;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Properties;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000E6 RID: 230
	internal class RequestMessageHandlerTracer : DelegatingHandler
	{
		// Token: 0x060005D0 RID: 1488 RVA: 0x00015097 File Offset: 0x00013297
		public RequestMessageHandlerTracer(ITraceWriter traceWriter)
		{
			this._traceWriter = traceWriter;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x000151C4 File Offset: 0x000133C4
		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			Action<TraceRecord> beginTrace = delegate(TraceRecord tr)
			{
				tr.Message = ((request.RequestUri == null) ? SRResources.TraceNoneObjectMessage : request.RequestUri.ToString());
			};
			Func<Task<HttpResponseMessage>> execute = () => this.<>n__FabricatedMethod6(request, cancellationToken);
			Action<TraceRecord, HttpResponseMessage> endTrace = delegate(TraceRecord tr, HttpResponseMessage response)
			{
				MediaTypeHeaderValue mediaTypeHeaderValue = (response == null) ? null : ((response.Content == null) ? null : response.Content.Headers.ContentType);
				long? num = (response == null) ? null : ((response.Content == null) ? null : response.Content.Headers.ContentLength);
				if (response != null)
				{
					tr.Status = response.StatusCode;
				}
				tr.Message = Error.Format(SRResources.TraceRequestCompleteMessage, new object[]
				{
					(mediaTypeHeaderValue == null) ? SRResources.TraceNoneObjectMessage : mediaTypeHeaderValue.ToString(),
					(num != null) ? num.Value.ToString(CultureInfo.CurrentCulture) : SRResources.TraceUnknownMessage
				});
			};
			Action<TraceRecord> errorTrace = null;
			return this._traceWriter.TraceBeginEndAsync(request, TraceCategories.RequestCategory, TraceLevel.Info, string.Empty, string.Empty, beginTrace, execute, endTrace, errorTrace);
		}

		// Token: 0x040001CB RID: 459
		private readonly ITraceWriter _traceWriter;
	}
}
