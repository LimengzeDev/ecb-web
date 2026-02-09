using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Web.Http.Properties;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000DF RID: 223
	internal class ContentNegotiatorTracer : IContentNegotiator
	{
		// Token: 0x06000593 RID: 1427 RVA: 0x000140B0 File Offset: 0x000122B0
		public ContentNegotiatorTracer(IContentNegotiator innerNegotiator, ITraceWriter traceWriter)
		{
			this._innerNegotiator = innerNegotiator;
			this._traceWriter = traceWriter;
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x000141BC File Offset: 0x000123BC
		public ContentNegotiationResult Negotiate(Type type, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
		{
			ContentNegotiationResult result = null;
			Action<TraceRecord> beginTrace = delegate(TraceRecord tr)
			{
				tr.Message = Error.Format(SRResources.TraceNegotiateFormatter, new object[]
				{
					type.Name,
					FormattingUtilities.FormattersToString(formatters)
				});
			};
			Action execute = delegate()
			{
				result = this._innerNegotiator.Negotiate(type, request, formatters);
			};
			Action<TraceRecord> endTrace = delegate(TraceRecord tr)
			{
				tr.Message = Error.Format(SRResources.TraceSelectedFormatter, new object[]
				{
					(result == null) ? SRResources.TraceNoneObjectMessage : MediaTypeFormatterTracer.ActualMediaTypeFormatter(result.Formatter).GetType().Name,
					(result == null || result.MediaType == null) ? SRResources.TraceNoneObjectMessage : result.MediaType.ToString()
				});
			};
			Action<TraceRecord> errorTrace = null;
			this._traceWriter.TraceBeginEnd(request, TraceCategories.FormattingCategory, TraceLevel.Info, this._innerNegotiator.GetType().Name, "Negotiate", beginTrace, execute, endTrace, errorTrace);
			if (result != null)
			{
				result.Formatter = MediaTypeFormatterTracer.CreateTracer(result.Formatter, this._traceWriter, request);
			}
			return result;
		}

		// Token: 0x040001B5 RID: 437
		private const string NegotiateMethodName = "Negotiate";

		// Token: 0x040001B6 RID: 438
		private readonly IContentNegotiator _innerNegotiator;

		// Token: 0x040001B7 RID: 439
		private readonly ITraceWriter _traceWriter;
	}
}
