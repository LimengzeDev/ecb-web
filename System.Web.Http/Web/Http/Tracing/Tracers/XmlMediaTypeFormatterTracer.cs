using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000E7 RID: 231
	internal class XmlMediaTypeFormatterTracer : XmlMediaTypeFormatter, IFormatterTracer
	{
		// Token: 0x060005D4 RID: 1492 RVA: 0x00015258 File Offset: 0x00013458
		public XmlMediaTypeFormatterTracer(XmlMediaTypeFormatter innerFormatter, ITraceWriter traceWriter, HttpRequestMessage request)
		{
			this._innerTracer = new MediaTypeFormatterTracer(innerFormatter, traceWriter, request);
			this._innerTracer.CopyNonOverriableMembersFromInner(this);
			base.UseXmlSerializer = innerFormatter.UseXmlSerializer;
			base.Indent = innerFormatter.Indent;
			base.MaxDepth = innerFormatter.MaxDepth;
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x000152A9 File Offset: 0x000134A9
		HttpRequestMessage IFormatterTracer.Request
		{
			get
			{
				return this._innerTracer.Request;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x000152B6 File Offset: 0x000134B6
		public MediaTypeFormatter InnerFormatter
		{
			get
			{
				return this._innerTracer.InnerFormatter;
			}
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x000152C3 File Offset: 0x000134C3
		public override bool CanReadType(Type type)
		{
			return this._innerTracer.CanReadType(type);
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x000152D1 File Offset: 0x000134D1
		public override bool CanWriteType(Type type)
		{
			return this._innerTracer.CanWriteType(type);
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x000152DF File Offset: 0x000134DF
		public override MediaTypeFormatter GetPerRequestFormatterInstance(Type type, HttpRequestMessage request, MediaTypeHeaderValue mediaType)
		{
			return this._innerTracer.GetPerRequestFormatterInstance(type, request, mediaType);
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x000152EF File Offset: 0x000134EF
		public override Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
		{
			return this._innerTracer.ReadFromStreamAsync(type, readStream, content, formatterLogger);
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00015301 File Offset: 0x00013501
		public override Task WriteToStreamAsync(Type type, object value, Stream writeStream, HttpContent content, TransportContext transportContext)
		{
			return this._innerTracer.WriteToStreamAsync(type, value, writeStream, content, transportContext);
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00015315 File Offset: 0x00013515
		public override void SetDefaultContentHeaders(Type type, HttpContentHeaders headers, MediaTypeHeaderValue mediaType)
		{
			this._innerTracer.SetDefaultContentHeaders(type, headers, mediaType);
		}

		// Token: 0x040001CD RID: 461
		private MediaTypeFormatterTracer _innerTracer;
	}
}
