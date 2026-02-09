using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000E1 RID: 225
	internal class FormUrlEncodedMediaTypeFormatterTracer : FormUrlEncodedMediaTypeFormatter, IFormatterTracer
	{
		// Token: 0x0600059C RID: 1436 RVA: 0x000144B8 File Offset: 0x000126B8
		public FormUrlEncodedMediaTypeFormatterTracer(FormUrlEncodedMediaTypeFormatter innerFormatter, ITraceWriter traceWriter, HttpRequestMessage request)
		{
			this._innerTracer = new MediaTypeFormatterTracer(innerFormatter, traceWriter, request);
			this._innerTracer.CopyNonOverriableMembersFromInner(this);
			base.MaxDepth = innerFormatter.MaxDepth;
			base.ReadBufferSize = innerFormatter.ReadBufferSize;
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x000144F2 File Offset: 0x000126F2
		HttpRequestMessage IFormatterTracer.Request
		{
			get
			{
				return this._innerTracer.Request;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x000144FF File Offset: 0x000126FF
		public MediaTypeFormatter InnerFormatter
		{
			get
			{
				return this._innerTracer.InnerFormatter;
			}
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0001450C File Offset: 0x0001270C
		public override bool CanReadType(Type type)
		{
			return this._innerTracer.CanReadType(type);
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0001451A File Offset: 0x0001271A
		public override bool CanWriteType(Type type)
		{
			return this._innerTracer.CanWriteType(type);
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x00014528 File Offset: 0x00012728
		public override MediaTypeFormatter GetPerRequestFormatterInstance(Type type, HttpRequestMessage request, MediaTypeHeaderValue mediaType)
		{
			return this._innerTracer.GetPerRequestFormatterInstance(type, request, mediaType);
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x00014538 File Offset: 0x00012738
		public override Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
		{
			return this._innerTracer.ReadFromStreamAsync(type, readStream, content, formatterLogger);
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0001454A File Offset: 0x0001274A
		public override Task WriteToStreamAsync(Type type, object value, Stream writeStream, HttpContent content, TransportContext transportContext)
		{
			return this._innerTracer.WriteToStreamAsync(type, value, writeStream, content, transportContext);
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0001455E File Offset: 0x0001275E
		public override void SetDefaultContentHeaders(Type type, HttpContentHeaders headers, MediaTypeHeaderValue mediaType)
		{
			this._innerTracer.SetDefaultContentHeaders(type, headers, mediaType);
		}

		// Token: 0x040001BB RID: 443
		private MediaTypeFormatterTracer _innerTracer;
	}
}
