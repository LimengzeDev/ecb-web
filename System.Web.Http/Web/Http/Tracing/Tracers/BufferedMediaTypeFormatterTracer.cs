using System;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Web.Http.Properties;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000DA RID: 218
	internal class BufferedMediaTypeFormatterTracer : BufferedMediaTypeFormatter, IFormatterTracer
	{
		// Token: 0x0600057A RID: 1402 RVA: 0x000137F5 File Offset: 0x000119F5
		public BufferedMediaTypeFormatterTracer(BufferedMediaTypeFormatter innerFormatter, ITraceWriter traceWriter, HttpRequestMessage request)
		{
			this._innerTracer = new MediaTypeFormatterTracer(innerFormatter, traceWriter, request);
			this._innerTracer.CopyNonOverriableMembersFromInner(this);
			base.BufferSize = innerFormatter.BufferSize;
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x00013823 File Offset: 0x00011A23
		HttpRequestMessage IFormatterTracer.Request
		{
			get
			{
				return this._innerTracer.Request;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x00013830 File Offset: 0x00011A30
		public MediaTypeFormatter InnerFormatter
		{
			get
			{
				return this._innerTracer.InnerFormatter;
			}
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0001383D File Offset: 0x00011A3D
		public override bool CanReadType(Type type)
		{
			return this._innerTracer.CanReadType(type);
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0001384B File Offset: 0x00011A4B
		public override bool CanWriteType(Type type)
		{
			return this._innerTracer.CanWriteType(type);
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00013859 File Offset: 0x00011A59
		public override MediaTypeFormatter GetPerRequestFormatterInstance(Type type, HttpRequestMessage request, MediaTypeHeaderValue mediaType)
		{
			return this._innerTracer.GetPerRequestFormatterInstance(type, request, mediaType);
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00013869 File Offset: 0x00011A69
		public override void SetDefaultContentHeaders(Type type, HttpContentHeaders headers, MediaTypeHeaderValue mediaType)
		{
			this._innerTracer.SetDefaultContentHeaders(type, headers, mediaType);
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00013938 File Offset: 0x00011B38
		public override object ReadFromStream(Type type, Stream stream, HttpContent content, IFormatterLogger formatterLogger)
		{
			BufferedMediaTypeFormatter innerFormatter = this.InnerFormatter as BufferedMediaTypeFormatter;
			HttpContentHeaders httpContentHeaders = (content == null) ? null : content.Headers;
			MediaTypeHeaderValue contentType = (httpContentHeaders == null) ? null : httpContentHeaders.ContentType;
			object value = null;
			Action<TraceRecord> beginTrace = delegate(TraceRecord tr)
			{
				tr.Message = Error.Format(SRResources.TraceReadFromStreamMessage, new object[]
				{
					type.Name,
					(contentType == null) ? SRResources.TraceNoneObjectMessage : contentType.ToString()
				});
			};
			Action execute = delegate()
			{
				value = innerFormatter.ReadFromStream(type, stream, content, formatterLogger);
			};
			Action<TraceRecord> endTrace = delegate(TraceRecord tr)
			{
				tr.Message = Error.Format(SRResources.TraceReadFromStreamValueMessage, new object[]
				{
					FormattingUtilities.ValueToString(value, CultureInfo.CurrentCulture)
				});
			};
			Action<TraceRecord> errorTrace = null;
			this._innerTracer.TraceWriter.TraceBeginEnd(this._innerTracer.Request, TraceCategories.FormattingCategory, TraceLevel.Info, this._innerTracer.InnerFormatter.GetType().Name, "ReadFromStream", beginTrace, execute, endTrace, errorTrace);
			return value;
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00013AAC File Offset: 0x00011CAC
		public override void WriteToStream(Type type, object value, Stream stream, HttpContent content)
		{
			BufferedMediaTypeFormatter innerFormatter = this.InnerFormatter as BufferedMediaTypeFormatter;
			HttpContentHeaders httpContentHeaders = (content == null) ? null : content.Headers;
			MediaTypeHeaderValue contentType = (httpContentHeaders == null) ? null : httpContentHeaders.ContentType;
			Action<TraceRecord> beginTrace = delegate(TraceRecord tr)
			{
				tr.Message = Error.Format(SRResources.TraceWriteToStreamMessage, new object[]
				{
					FormattingUtilities.ValueToString(value, CultureInfo.CurrentCulture),
					type.Name,
					(contentType == null) ? SRResources.TraceNoneObjectMessage : contentType.ToString()
				});
			};
			Action execute = delegate()
			{
				innerFormatter.WriteToStream(type, value, stream, content);
			};
			Action<TraceRecord> endTrace = null;
			Action<TraceRecord> errorTrace = null;
			this._innerTracer.TraceWriter.TraceBeginEnd(this._innerTracer.Request, TraceCategories.FormattingCategory, TraceLevel.Info, this._innerTracer.InnerFormatter.GetType().Name, "WriteToStream", beginTrace, execute, endTrace, errorTrace);
		}

		// Token: 0x040001A8 RID: 424
		private const string OnReadFromStreamMethodName = "ReadFromStream";

		// Token: 0x040001A9 RID: 425
		private const string OnWriteToStreamMethodName = "WriteToStream";

		// Token: 0x040001AA RID: 426
		private MediaTypeFormatterTracer _innerTracer;
	}
}
