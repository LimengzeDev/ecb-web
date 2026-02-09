using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000E3 RID: 227
	internal class JsonMediaTypeFormatterTracer : JsonMediaTypeFormatter, IFormatterTracer
	{
		// Token: 0x060005AF RID: 1455 RVA: 0x000147C0 File Offset: 0x000129C0
		public JsonMediaTypeFormatterTracer(JsonMediaTypeFormatter innerFormatter, ITraceWriter traceWriter, HttpRequestMessage request)
		{
			this._innerTracer = new MediaTypeFormatterTracer(innerFormatter, traceWriter, request);
			this._innerTracer.CopyNonOverriableMembersFromInner(this);
			base.MaxDepth = innerFormatter.MaxDepth;
			base.Indent = innerFormatter.Indent;
			base.UseDataContractJsonSerializer = innerFormatter.UseDataContractJsonSerializer;
			base.SerializerSettings = innerFormatter.SerializerSettings;
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0001481D File Offset: 0x00012A1D
		HttpRequestMessage IFormatterTracer.Request
		{
			get
			{
				return this._innerTracer.Request;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0001482A File Offset: 0x00012A2A
		public MediaTypeFormatter InnerFormatter
		{
			get
			{
				return this._innerTracer.InnerFormatter;
			}
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00014837 File Offset: 0x00012A37
		public override bool CanReadType(Type type)
		{
			return this._innerTracer.CanReadType(type);
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00014845 File Offset: 0x00012A45
		public override bool CanWriteType(Type type)
		{
			return this._innerTracer.CanWriteType(type);
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00014853 File Offset: 0x00012A53
		public override MediaTypeFormatter GetPerRequestFormatterInstance(Type type, HttpRequestMessage request, MediaTypeHeaderValue mediaType)
		{
			return this._innerTracer.GetPerRequestFormatterInstance(type, request, mediaType);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00014863 File Offset: 0x00012A63
		public override Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
		{
			return this._innerTracer.ReadFromStreamAsync(type, readStream, content, formatterLogger);
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00014875 File Offset: 0x00012A75
		public override Task WriteToStreamAsync(Type type, object value, Stream writeStream, HttpContent content, TransportContext transportContext)
		{
			return this._innerTracer.WriteToStreamAsync(type, value, writeStream, content, transportContext);
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00014889 File Offset: 0x00012A89
		public override void SetDefaultContentHeaders(Type type, HttpContentHeaders headers, MediaTypeHeaderValue mediaType)
		{
			this._innerTracer.SetDefaultContentHeaders(type, headers, mediaType);
		}

		// Token: 0x040001BF RID: 447
		private MediaTypeFormatterTracer _innerTracer;
	}
}
