using System;
using System.Collections.Generic;

namespace System.Net.Http.Headers
{
	// Token: 0x0200001D RID: 29
	public sealed class HttpContentHeaders : HttpHeaders
	{
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00007E29 File Offset: 0x00006029
		public ICollection<string> Allow
		{
			get
			{
				if (this.allow == null)
				{
					this.allow = new HttpHeaderValueCollection<string>("Allow", this, HeaderUtilities.TokenValidator);
				}
				return this.allow;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00007E4F File Offset: 0x0000604F
		// (set) Token: 0x0600018E RID: 398 RVA: 0x00007E61 File Offset: 0x00006061
		public ContentDispositionHeaderValue ContentDisposition
		{
			get
			{
				return (ContentDispositionHeaderValue)base.GetParsedValues("Content-Disposition");
			}
			set
			{
				base.SetOrRemoveParsedValue("Content-Disposition", value);
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00007E6F File Offset: 0x0000606F
		public ICollection<string> ContentEncoding
		{
			get
			{
				if (this.contentEncoding == null)
				{
					this.contentEncoding = new HttpHeaderValueCollection<string>("Content-Encoding", this, HeaderUtilities.TokenValidator);
				}
				return this.contentEncoding;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00007E95 File Offset: 0x00006095
		public ICollection<string> ContentLanguage
		{
			get
			{
				if (this.contentLanguage == null)
				{
					this.contentLanguage = new HttpHeaderValueCollection<string>("Content-Language", this, HeaderUtilities.TokenValidator);
				}
				return this.contentLanguage;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00007EBC File Offset: 0x000060BC
		// (set) Token: 0x06000192 RID: 402 RVA: 0x00007F26 File Offset: 0x00006126
		public long? ContentLength
		{
			get
			{
				object parsedValues = base.GetParsedValues("Content-Length");
				if (!this.contentLengthSet && parsedValues == null)
				{
					long? result = this.calculateLengthFunc();
					if (result != null)
					{
						base.SetParsedValue("Content-Length", result.Value);
					}
					return result;
				}
				if (parsedValues == null)
				{
					return null;
				}
				return new long?((long)parsedValues);
			}
			set
			{
				base.SetOrRemoveParsedValue("Content-Length", value);
				this.contentLengthSet = true;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00007F40 File Offset: 0x00006140
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00007F52 File Offset: 0x00006152
		public Uri ContentLocation
		{
			get
			{
				return (Uri)base.GetParsedValues("Content-Location");
			}
			set
			{
				base.SetOrRemoveParsedValue("Content-Location", value);
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00007F60 File Offset: 0x00006160
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00007F72 File Offset: 0x00006172
		public byte[] ContentMD5
		{
			get
			{
				return (byte[])base.GetParsedValues("Content-MD5");
			}
			set
			{
				base.SetOrRemoveParsedValue("Content-MD5", value);
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00007F80 File Offset: 0x00006180
		// (set) Token: 0x06000198 RID: 408 RVA: 0x00007F92 File Offset: 0x00006192
		public ContentRangeHeaderValue ContentRange
		{
			get
			{
				return (ContentRangeHeaderValue)base.GetParsedValues("Content-Range");
			}
			set
			{
				base.SetOrRemoveParsedValue("Content-Range", value);
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00007FA0 File Offset: 0x000061A0
		// (set) Token: 0x0600019A RID: 410 RVA: 0x00007FB2 File Offset: 0x000061B2
		public MediaTypeHeaderValue ContentType
		{
			get
			{
				return (MediaTypeHeaderValue)base.GetParsedValues("Content-Type");
			}
			set
			{
				base.SetOrRemoveParsedValue("Content-Type", value);
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00007FC0 File Offset: 0x000061C0
		// (set) Token: 0x0600019C RID: 412 RVA: 0x00007FCD File Offset: 0x000061CD
		public DateTimeOffset? Expires
		{
			get
			{
				return HeaderUtilities.GetDateTimeOffsetValue("Expires", this);
			}
			set
			{
				base.SetOrRemoveParsedValue("Expires", value);
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00007FE0 File Offset: 0x000061E0
		// (set) Token: 0x0600019E RID: 414 RVA: 0x00007FED File Offset: 0x000061ED
		public DateTimeOffset? LastModified
		{
			get
			{
				return HeaderUtilities.GetDateTimeOffsetValue("Last-Modified", this);
			}
			set
			{
				base.SetOrRemoveParsedValue("Last-Modified", value);
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00008000 File Offset: 0x00006200
		internal HttpContentHeaders(Func<long?> calculateLengthFunc)
		{
			this.calculateLengthFunc = calculateLengthFunc;
			base.SetConfiguration(HttpContentHeaders.parserStore, HttpContentHeaders.invalidHeaders);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00008020 File Offset: 0x00006220
		static HttpContentHeaders()
		{
			HttpContentHeaders.parserStore.Add("Allow", GenericHeaderParser.TokenListParser);
			HttpContentHeaders.parserStore.Add("Content-Disposition", GenericHeaderParser.ContentDispositionParser);
			HttpContentHeaders.parserStore.Add("Content-Encoding", GenericHeaderParser.TokenListParser);
			HttpContentHeaders.parserStore.Add("Content-Language", GenericHeaderParser.TokenListParser);
			HttpContentHeaders.parserStore.Add("Content-Length", Int64NumberHeaderParser.Parser);
			HttpContentHeaders.parserStore.Add("Content-Location", UriHeaderParser.RelativeOrAbsoluteUriParser);
			HttpContentHeaders.parserStore.Add("Content-MD5", ByteArrayHeaderParser.Parser);
			HttpContentHeaders.parserStore.Add("Content-Range", GenericHeaderParser.ContentRangeParser);
			HttpContentHeaders.parserStore.Add("Content-Type", MediaTypeHeaderParser.SingleValueParser);
			HttpContentHeaders.parserStore.Add("Expires", DateHeaderParser.Parser);
			HttpContentHeaders.parserStore.Add("Last-Modified", DateHeaderParser.Parser);
			HttpContentHeaders.invalidHeaders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			HttpRequestHeaders.AddKnownHeaders(HttpContentHeaders.invalidHeaders);
			HttpResponseHeaders.AddKnownHeaders(HttpContentHeaders.invalidHeaders);
			HttpGeneralHeaders.AddKnownHeaders(HttpContentHeaders.invalidHeaders);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00008148 File Offset: 0x00006348
		internal static void AddKnownHeaders(HashSet<string> headerSet)
		{
			headerSet.Add("Allow");
			headerSet.Add("Content-Disposition");
			headerSet.Add("Content-Encoding");
			headerSet.Add("Content-Language");
			headerSet.Add("Content-Length");
			headerSet.Add("Content-Location");
			headerSet.Add("Content-MD5");
			headerSet.Add("Content-Range");
			headerSet.Add("Content-Type");
			headerSet.Add("Expires");
			headerSet.Add("Last-Modified");
		}

		// Token: 0x0400007A RID: 122
		private static readonly Dictionary<string, HttpHeaderParser> parserStore = new Dictionary<string, HttpHeaderParser>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400007B RID: 123
		private static readonly HashSet<string> invalidHeaders;

		// Token: 0x0400007C RID: 124
		private Func<long?> calculateLengthFunc;

		// Token: 0x0400007D RID: 125
		private bool contentLengthSet;

		// Token: 0x0400007E RID: 126
		private HttpHeaderValueCollection<string> allow;

		// Token: 0x0400007F RID: 127
		private HttpHeaderValueCollection<string> contentEncoding;

		// Token: 0x04000080 RID: 128
		private HttpHeaderValueCollection<string> contentLanguage;
	}
}
