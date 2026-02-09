using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Properties;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000E4 RID: 228
	internal class MediaTypeFormatterTracer : MediaTypeFormatter, IFormatterTracer
	{
		// Token: 0x060005B8 RID: 1464 RVA: 0x00014899 File Offset: 0x00012A99
		public MediaTypeFormatterTracer(MediaTypeFormatter innerFormatter, ITraceWriter traceWriter, HttpRequestMessage request)
		{
			this.InnerFormatter = innerFormatter;
			this.TraceWriter = traceWriter;
			this.Request = request;
			this.CopyNonOverriableMembersFromInner(this);
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x000148BD File Offset: 0x00012ABD
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x000148C5 File Offset: 0x00012AC5
		public MediaTypeFormatter InnerFormatter { get; private set; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x000148CE File Offset: 0x00012ACE
		// (set) Token: 0x060005BC RID: 1468 RVA: 0x000148D6 File Offset: 0x00012AD6
		public ITraceWriter TraceWriter { get; set; }

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x000148DF File Offset: 0x00012ADF
		// (set) Token: 0x060005BE RID: 1470 RVA: 0x000148E7 File Offset: 0x00012AE7
		public HttpRequestMessage Request { get; set; }

		// Token: 0x060005BF RID: 1471 RVA: 0x000148F0 File Offset: 0x00012AF0
		public static MediaTypeFormatter ActualMediaTypeFormatter(MediaTypeFormatter formatter)
		{
			IFormatterTracer formatterTracer = formatter as IFormatterTracer;
			if (formatterTracer != null)
			{
				return formatterTracer.InnerFormatter;
			}
			return formatter;
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00014910 File Offset: 0x00012B10
		public static MediaTypeFormatter CreateTracer(MediaTypeFormatter formatter, ITraceWriter traceWriter, HttpRequestMessage request)
		{
			IFormatterTracer formatterTracer = formatter as IFormatterTracer;
			if (formatterTracer != null)
			{
				if (formatterTracer.Request == request)
				{
					return formatter;
				}
				formatter = formatterTracer.InnerFormatter;
			}
			XmlMediaTypeFormatter xmlMediaTypeFormatter = formatter as XmlMediaTypeFormatter;
			JsonMediaTypeFormatter jsonMediaTypeFormatter = formatter as JsonMediaTypeFormatter;
			FormUrlEncodedMediaTypeFormatter formUrlEncodedMediaTypeFormatter = formatter as FormUrlEncodedMediaTypeFormatter;
			BufferedMediaTypeFormatter bufferedMediaTypeFormatter = formatter as BufferedMediaTypeFormatter;
			MediaTypeFormatter result;
			if (xmlMediaTypeFormatter != null)
			{
				result = new XmlMediaTypeFormatterTracer(xmlMediaTypeFormatter, traceWriter, request);
			}
			else if (jsonMediaTypeFormatter != null)
			{
				result = new JsonMediaTypeFormatterTracer(jsonMediaTypeFormatter, traceWriter, request);
			}
			else if (formUrlEncodedMediaTypeFormatter != null)
			{
				result = new FormUrlEncodedMediaTypeFormatterTracer(formUrlEncodedMediaTypeFormatter, traceWriter, request);
			}
			else if (bufferedMediaTypeFormatter != null)
			{
				result = new BufferedMediaTypeFormatterTracer(bufferedMediaTypeFormatter, traceWriter, request);
			}
			else
			{
				result = new MediaTypeFormatterTracer(formatter, traceWriter, request);
			}
			return result;
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00014A9C File Offset: 0x00012C9C
		public override MediaTypeFormatter GetPerRequestFormatterInstance(Type type, HttpRequestMessage request, MediaTypeHeaderValue mediaType)
		{
			MediaTypeFormatter formatter = null;
			Action<TraceRecord> beginTrace = delegate(TraceRecord tr)
			{
				tr.Message = Error.Format(SRResources.TraceGetPerRequestFormatterMessage, new object[]
				{
					this.InnerFormatter.GetType().Name,
					type.Name,
					mediaType
				});
			};
			Action execute = delegate()
			{
				formatter = this.InnerFormatter.GetPerRequestFormatterInstance(type, request, mediaType);
			};
			Action<TraceRecord> endTrace = delegate(TraceRecord tr)
			{
				if (formatter == null)
				{
					tr.Message = SRResources.TraceGetPerRequestNullFormatterEndMessage;
					return;
				}
				string format = object.ReferenceEquals(MediaTypeFormatterTracer.ActualMediaTypeFormatter(formatter), this.InnerFormatter) ? SRResources.TraceGetPerRequestFormatterEndMessage : SRResources.TraceGetPerRequestFormatterEndMessageNew;
				tr.Message = Error.Format(format, new object[]
				{
					formatter.GetType().Name
				});
			};
			Action<TraceRecord> errorTrace = null;
			this.TraceWriter.TraceBeginEnd(request, TraceCategories.FormattingCategory, TraceLevel.Info, this.InnerFormatter.GetType().Name, "GetPerRequestFormatterInstance", beginTrace, execute, endTrace, errorTrace);
			if (formatter != null && !(formatter is IFormatterTracer))
			{
				formatter = MediaTypeFormatterTracer.CreateTracer(formatter, this.TraceWriter, request);
			}
			return formatter;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00014B65 File Offset: 0x00012D65
		public override bool CanReadType(Type type)
		{
			return this.InnerFormatter.CanReadType(type);
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00014B73 File Offset: 0x00012D73
		public override bool CanWriteType(Type type)
		{
			return this.InnerFormatter.CanWriteType(type);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00014B81 File Offset: 0x00012D81
		public override bool Equals(object obj)
		{
			return this.InnerFormatter.Equals(obj);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00014B8F File Offset: 0x00012D8F
		public override int GetHashCode()
		{
			return this.InnerFormatter.GetHashCode();
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00014B9C File Offset: 0x00012D9C
		public override void SetDefaultContentHeaders(Type type, HttpContentHeaders headers, MediaTypeHeaderValue mediaType)
		{
			this.InnerFormatter.SetDefaultContentHeaders(type, headers, mediaType);
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00014BAC File Offset: 0x00012DAC
		public override string ToString()
		{
			return this.InnerFormatter.ToString();
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00014C74 File Offset: 0x00012E74
		public override Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
		{
			HttpContentHeaders httpContentHeaders = (content == null) ? null : content.Headers;
			MediaTypeHeaderValue contentType = (httpContentHeaders == null) ? null : httpContentHeaders.ContentType;
			Action<TraceRecord> beginTrace = delegate(TraceRecord tr)
			{
				tr.Message = Error.Format(SRResources.TraceReadFromStreamMessage, new object[]
				{
					type.Name,
					(contentType == null) ? SRResources.TraceNoneObjectMessage : contentType.ToString()
				});
			};
			Func<Task<object>> execute = () => this.InnerFormatter.ReadFromStreamAsync(type, readStream, content, formatterLogger);
			Action<TraceRecord, object> endTrace = delegate(TraceRecord tr, object value)
			{
				tr.Message = Error.Format(SRResources.TraceReadFromStreamValueMessage, new object[]
				{
					FormattingUtilities.ValueToString(value, CultureInfo.CurrentCulture)
				});
			};
			Action<TraceRecord> errorTrace = null;
			return this.TraceWriter.TraceBeginEndAsync(this.Request, TraceCategories.FormattingCategory, TraceLevel.Info, this.InnerFormatter.GetType().Name, "ReadFromStreamAsync", beginTrace, execute, endTrace, errorTrace);
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00014DE0 File Offset: 0x00012FE0
		public override Task WriteToStreamAsync(Type type, object value, Stream writeStream, HttpContent content, TransportContext transportContext)
		{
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
			Func<Task> execute = () => this.InnerFormatter.WriteToStreamAsync(type, value, writeStream, content, transportContext);
			Action<TraceRecord> endTrace = null;
			Action<TraceRecord> errorTrace = null;
			return this.TraceWriter.TraceBeginEndAsync(this.Request, TraceCategories.FormattingCategory, TraceLevel.Info, this.InnerFormatter.GetType().Name, "WriteToStreamAsync", beginTrace, execute, endTrace, errorTrace);
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00014E9C File Offset: 0x0001309C
		public void CopyNonOverriableMembersFromInner(MediaTypeFormatter toFormatter)
		{
			toFormatter.SupportedMediaTypes.Clear();
			foreach (MediaTypeHeaderValue item in this.InnerFormatter.SupportedMediaTypes)
			{
				toFormatter.SupportedMediaTypes.Add(item);
			}
			toFormatter.SupportedEncodings.Clear();
			foreach (Encoding item2 in this.InnerFormatter.SupportedEncodings)
			{
				toFormatter.SupportedEncodings.Add(item2);
			}
			toFormatter.MediaTypeMappings.Clear();
			foreach (MediaTypeMapping item3 in this.InnerFormatter.MediaTypeMappings)
			{
				toFormatter.MediaTypeMappings.Add(item3);
			}
			toFormatter.RequiredMemberSelector = this.InnerFormatter.RequiredMemberSelector;
		}

		// Token: 0x040001C0 RID: 448
		private const string ReadFromStreamAsyncMethodName = "ReadFromStreamAsync";

		// Token: 0x040001C1 RID: 449
		private const string WriteToStreamAsyncMethodName = "WriteToStreamAsync";

		// Token: 0x040001C2 RID: 450
		private const string GetPerRequestFormatterInstanceMethodName = "GetPerRequestFormatterInstance";
	}
}
