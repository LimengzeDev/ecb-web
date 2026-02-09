using System;
using System.Collections.Generic;

namespace System.Net.Http.Headers
{
	// Token: 0x02000021 RID: 33
	public sealed class HttpResponseHeaders : HttpHeaders
	{
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000200 RID: 512 RVA: 0x00009200 File Offset: 0x00007400
		public HttpHeaderValueCollection<string> AcceptRanges
		{
			get
			{
				if (this.acceptRanges == null)
				{
					this.acceptRanges = new HttpHeaderValueCollection<string>("Accept-Ranges", this, HeaderUtilities.TokenValidator);
				}
				return this.acceptRanges;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000201 RID: 513 RVA: 0x00009226 File Offset: 0x00007426
		// (set) Token: 0x06000202 RID: 514 RVA: 0x00009233 File Offset: 0x00007433
		public TimeSpan? Age
		{
			get
			{
				return HeaderUtilities.GetTimeSpanValue("Age", this);
			}
			set
			{
				base.SetOrRemoveParsedValue("Age", value);
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000203 RID: 515 RVA: 0x00009246 File Offset: 0x00007446
		// (set) Token: 0x06000204 RID: 516 RVA: 0x00009258 File Offset: 0x00007458
		public EntityTagHeaderValue ETag
		{
			get
			{
				return (EntityTagHeaderValue)base.GetParsedValues("ETag");
			}
			set
			{
				base.SetOrRemoveParsedValue("ETag", value);
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000205 RID: 517 RVA: 0x00009266 File Offset: 0x00007466
		// (set) Token: 0x06000206 RID: 518 RVA: 0x00009278 File Offset: 0x00007478
		public Uri Location
		{
			get
			{
				return (Uri)base.GetParsedValues("Location");
			}
			set
			{
				base.SetOrRemoveParsedValue("Location", value);
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000207 RID: 519 RVA: 0x00009286 File Offset: 0x00007486
		public HttpHeaderValueCollection<AuthenticationHeaderValue> ProxyAuthenticate
		{
			get
			{
				if (this.proxyAuthenticate == null)
				{
					this.proxyAuthenticate = new HttpHeaderValueCollection<AuthenticationHeaderValue>("Proxy-Authenticate", this);
				}
				return this.proxyAuthenticate;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000208 RID: 520 RVA: 0x000092A7 File Offset: 0x000074A7
		// (set) Token: 0x06000209 RID: 521 RVA: 0x000092B9 File Offset: 0x000074B9
		public RetryConditionHeaderValue RetryAfter
		{
			get
			{
				return (RetryConditionHeaderValue)base.GetParsedValues("Retry-After");
			}
			set
			{
				base.SetOrRemoveParsedValue("Retry-After", value);
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600020A RID: 522 RVA: 0x000092C7 File Offset: 0x000074C7
		public HttpHeaderValueCollection<ProductInfoHeaderValue> Server
		{
			get
			{
				if (this.server == null)
				{
					this.server = new HttpHeaderValueCollection<ProductInfoHeaderValue>("Server", this);
				}
				return this.server;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600020B RID: 523 RVA: 0x000092E8 File Offset: 0x000074E8
		public HttpHeaderValueCollection<string> Vary
		{
			get
			{
				if (this.vary == null)
				{
					this.vary = new HttpHeaderValueCollection<string>("Vary", this, HeaderUtilities.TokenValidator);
				}
				return this.vary;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0000930E File Offset: 0x0000750E
		public HttpHeaderValueCollection<AuthenticationHeaderValue> WwwAuthenticate
		{
			get
			{
				if (this.wwwAuthenticate == null)
				{
					this.wwwAuthenticate = new HttpHeaderValueCollection<AuthenticationHeaderValue>("WWW-Authenticate", this);
				}
				return this.wwwAuthenticate;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000932F File Offset: 0x0000752F
		// (set) Token: 0x0600020E RID: 526 RVA: 0x0000933C File Offset: 0x0000753C
		public CacheControlHeaderValue CacheControl
		{
			get
			{
				return this.generalHeaders.CacheControl;
			}
			set
			{
				this.generalHeaders.CacheControl = value;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600020F RID: 527 RVA: 0x0000934A File Offset: 0x0000754A
		public HttpHeaderValueCollection<string> Connection
		{
			get
			{
				return this.generalHeaders.Connection;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000210 RID: 528 RVA: 0x00009357 File Offset: 0x00007557
		// (set) Token: 0x06000211 RID: 529 RVA: 0x00009364 File Offset: 0x00007564
		public bool? ConnectionClose
		{
			get
			{
				return this.generalHeaders.ConnectionClose;
			}
			set
			{
				this.generalHeaders.ConnectionClose = value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000212 RID: 530 RVA: 0x00009372 File Offset: 0x00007572
		// (set) Token: 0x06000213 RID: 531 RVA: 0x0000937F File Offset: 0x0000757F
		public DateTimeOffset? Date
		{
			get
			{
				return this.generalHeaders.Date;
			}
			set
			{
				this.generalHeaders.Date = value;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000214 RID: 532 RVA: 0x0000938D File Offset: 0x0000758D
		public HttpHeaderValueCollection<NameValueHeaderValue> Pragma
		{
			get
			{
				return this.generalHeaders.Pragma;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000215 RID: 533 RVA: 0x0000939A File Offset: 0x0000759A
		public HttpHeaderValueCollection<string> Trailer
		{
			get
			{
				return this.generalHeaders.Trailer;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000216 RID: 534 RVA: 0x000093A7 File Offset: 0x000075A7
		public HttpHeaderValueCollection<TransferCodingHeaderValue> TransferEncoding
		{
			get
			{
				return this.generalHeaders.TransferEncoding;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000217 RID: 535 RVA: 0x000093B4 File Offset: 0x000075B4
		// (set) Token: 0x06000218 RID: 536 RVA: 0x000093C1 File Offset: 0x000075C1
		public bool? TransferEncodingChunked
		{
			get
			{
				return this.generalHeaders.TransferEncodingChunked;
			}
			set
			{
				this.generalHeaders.TransferEncodingChunked = value;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000219 RID: 537 RVA: 0x000093CF File Offset: 0x000075CF
		public HttpHeaderValueCollection<ProductHeaderValue> Upgrade
		{
			get
			{
				return this.generalHeaders.Upgrade;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600021A RID: 538 RVA: 0x000093DC File Offset: 0x000075DC
		public HttpHeaderValueCollection<ViaHeaderValue> Via
		{
			get
			{
				return this.generalHeaders.Via;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600021B RID: 539 RVA: 0x000093E9 File Offset: 0x000075E9
		public HttpHeaderValueCollection<WarningHeaderValue> Warning
		{
			get
			{
				return this.generalHeaders.Warning;
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x000093F6 File Offset: 0x000075F6
		internal HttpResponseHeaders()
		{
			this.generalHeaders = new HttpGeneralHeaders(this);
			base.SetConfiguration(HttpResponseHeaders.parserStore, HttpResponseHeaders.invalidHeaders);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000941C File Offset: 0x0000761C
		static HttpResponseHeaders()
		{
			HttpResponseHeaders.parserStore.Add("Accept-Ranges", GenericHeaderParser.TokenListParser);
			HttpResponseHeaders.parserStore.Add("Age", TimeSpanHeaderParser.Parser);
			HttpResponseHeaders.parserStore.Add("ETag", GenericHeaderParser.SingleValueEntityTagParser);
			HttpResponseHeaders.parserStore.Add("Location", UriHeaderParser.RelativeOrAbsoluteUriParser);
			HttpResponseHeaders.parserStore.Add("Proxy-Authenticate", GenericHeaderParser.MultipleValueAuthenticationParser);
			HttpResponseHeaders.parserStore.Add("Retry-After", GenericHeaderParser.RetryConditionParser);
			HttpResponseHeaders.parserStore.Add("Server", ProductInfoHeaderParser.MultipleValueParser);
			HttpResponseHeaders.parserStore.Add("Vary", GenericHeaderParser.TokenListParser);
			HttpResponseHeaders.parserStore.Add("WWW-Authenticate", GenericHeaderParser.MultipleValueAuthenticationParser);
			HttpGeneralHeaders.AddParsers(HttpResponseHeaders.parserStore);
			HttpResponseHeaders.invalidHeaders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			HttpContentHeaders.AddKnownHeaders(HttpResponseHeaders.invalidHeaders);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00009510 File Offset: 0x00007710
		internal static void AddKnownHeaders(HashSet<string> headerSet)
		{
			headerSet.Add("Accept-Ranges");
			headerSet.Add("Age");
			headerSet.Add("ETag");
			headerSet.Add("Location");
			headerSet.Add("Proxy-Authenticate");
			headerSet.Add("Retry-After");
			headerSet.Add("Server");
			headerSet.Add("Vary");
			headerSet.Add("WWW-Authenticate");
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000958C File Offset: 0x0000778C
		internal override void AddHeaders(HttpHeaders sourceHeaders)
		{
			base.AddHeaders(sourceHeaders);
			HttpResponseHeaders httpResponseHeaders = sourceHeaders as HttpResponseHeaders;
			this.generalHeaders.AddSpecialsFrom(httpResponseHeaders.generalHeaders);
		}

		// Token: 0x0400009C RID: 156
		private static readonly Dictionary<string, HttpHeaderParser> parserStore = new Dictionary<string, HttpHeaderParser>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400009D RID: 157
		private static readonly HashSet<string> invalidHeaders;

		// Token: 0x0400009E RID: 158
		private HttpGeneralHeaders generalHeaders;

		// Token: 0x0400009F RID: 159
		private HttpHeaderValueCollection<string> acceptRanges;

		// Token: 0x040000A0 RID: 160
		private HttpHeaderValueCollection<AuthenticationHeaderValue> wwwAuthenticate;

		// Token: 0x040000A1 RID: 161
		private HttpHeaderValueCollection<AuthenticationHeaderValue> proxyAuthenticate;

		// Token: 0x040000A2 RID: 162
		private HttpHeaderValueCollection<ProductInfoHeaderValue> server;

		// Token: 0x040000A3 RID: 163
		private HttpHeaderValueCollection<string> vary;
	}
}
