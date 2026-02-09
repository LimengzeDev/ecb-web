using System;
using System.Collections.Generic;

namespace System.Net.Http.Headers
{
	// Token: 0x02000020 RID: 32
	public sealed class HttpRequestHeaders : HttpHeaders
	{
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001CD RID: 461 RVA: 0x00008A8E File Offset: 0x00006C8E
		public HttpHeaderValueCollection<MediaTypeWithQualityHeaderValue> Accept
		{
			get
			{
				if (this.accept == null)
				{
					this.accept = new HttpHeaderValueCollection<MediaTypeWithQualityHeaderValue>("Accept", this);
				}
				return this.accept;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00008AAF File Offset: 0x00006CAF
		public HttpHeaderValueCollection<StringWithQualityHeaderValue> AcceptCharset
		{
			get
			{
				if (this.acceptCharset == null)
				{
					this.acceptCharset = new HttpHeaderValueCollection<StringWithQualityHeaderValue>("Accept-Charset", this);
				}
				return this.acceptCharset;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00008AD0 File Offset: 0x00006CD0
		public HttpHeaderValueCollection<StringWithQualityHeaderValue> AcceptEncoding
		{
			get
			{
				if (this.acceptEncoding == null)
				{
					this.acceptEncoding = new HttpHeaderValueCollection<StringWithQualityHeaderValue>("Accept-Encoding", this);
				}
				return this.acceptEncoding;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00008AF1 File Offset: 0x00006CF1
		public HttpHeaderValueCollection<StringWithQualityHeaderValue> AcceptLanguage
		{
			get
			{
				if (this.acceptLanguage == null)
				{
					this.acceptLanguage = new HttpHeaderValueCollection<StringWithQualityHeaderValue>("Accept-Language", this);
				}
				return this.acceptLanguage;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x00008B12 File Offset: 0x00006D12
		// (set) Token: 0x060001D2 RID: 466 RVA: 0x00008B24 File Offset: 0x00006D24
		public AuthenticationHeaderValue Authorization
		{
			get
			{
				return (AuthenticationHeaderValue)base.GetParsedValues("Authorization");
			}
			set
			{
				base.SetOrRemoveParsedValue("Authorization", value);
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x00008B32 File Offset: 0x00006D32
		public HttpHeaderValueCollection<NameValueWithParametersHeaderValue> Expect
		{
			get
			{
				return this.ExpectCore;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x00008B3C File Offset: 0x00006D3C
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x00008B78 File Offset: 0x00006D78
		public bool? ExpectContinue
		{
			get
			{
				if (this.ExpectCore.IsSpecialValueSet)
				{
					return new bool?(true);
				}
				if (this.expectContinueSet)
				{
					return new bool?(false);
				}
				return null;
			}
			set
			{
				if (value == true)
				{
					this.expectContinueSet = true;
					this.ExpectCore.SetSpecialValue();
					return;
				}
				this.expectContinueSet = (value != null);
				this.ExpectCore.RemoveSpecialValue();
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x00008BC7 File Offset: 0x00006DC7
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x00008BD9 File Offset: 0x00006DD9
		public string From
		{
			get
			{
				return (string)base.GetParsedValues("From");
			}
			set
			{
				if (value == string.Empty)
				{
					value = null;
				}
				if (value != null && !HeaderUtilities.IsValidEmailAddress(value))
				{
					throw new FormatException(SR.net_http_headers_invalid_from_header);
				}
				base.SetOrRemoveParsedValue("From", value);
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00008C0D File Offset: 0x00006E0D
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x00008C20 File Offset: 0x00006E20
		public string Host
		{
			get
			{
				return (string)base.GetParsedValues("Host");
			}
			set
			{
				if (value == string.Empty)
				{
					value = null;
				}
				string text = null;
				if (value != null && HttpRuleParser.GetHostLength(value, 0, false, out text) != value.Length)
				{
					throw new FormatException(SR.net_http_headers_invalid_host_header);
				}
				base.SetOrRemoveParsedValue("Host", value);
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00008C6B File Offset: 0x00006E6B
		public HttpHeaderValueCollection<EntityTagHeaderValue> IfMatch
		{
			get
			{
				if (this.ifMatch == null)
				{
					this.ifMatch = new HttpHeaderValueCollection<EntityTagHeaderValue>("If-Match", this);
				}
				return this.ifMatch;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060001DB RID: 475 RVA: 0x00008C8C File Offset: 0x00006E8C
		// (set) Token: 0x060001DC RID: 476 RVA: 0x00008C99 File Offset: 0x00006E99
		public DateTimeOffset? IfModifiedSince
		{
			get
			{
				return HeaderUtilities.GetDateTimeOffsetValue("If-Modified-Since", this);
			}
			set
			{
				base.SetOrRemoveParsedValue("If-Modified-Since", value);
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060001DD RID: 477 RVA: 0x00008CAC File Offset: 0x00006EAC
		public HttpHeaderValueCollection<EntityTagHeaderValue> IfNoneMatch
		{
			get
			{
				if (this.ifNoneMatch == null)
				{
					this.ifNoneMatch = new HttpHeaderValueCollection<EntityTagHeaderValue>("If-None-Match", this);
				}
				return this.ifNoneMatch;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060001DE RID: 478 RVA: 0x00008CCD File Offset: 0x00006ECD
		// (set) Token: 0x060001DF RID: 479 RVA: 0x00008CDF File Offset: 0x00006EDF
		public RangeConditionHeaderValue IfRange
		{
			get
			{
				return (RangeConditionHeaderValue)base.GetParsedValues("If-Range");
			}
			set
			{
				base.SetOrRemoveParsedValue("If-Range", value);
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x00008CED File Offset: 0x00006EED
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x00008CFA File Offset: 0x00006EFA
		public DateTimeOffset? IfUnmodifiedSince
		{
			get
			{
				return HeaderUtilities.GetDateTimeOffsetValue("If-Unmodified-Since", this);
			}
			set
			{
				base.SetOrRemoveParsedValue("If-Unmodified-Since", value);
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x00008D10 File Offset: 0x00006F10
		// (set) Token: 0x060001E3 RID: 483 RVA: 0x00008D41 File Offset: 0x00006F41
		public int? MaxForwards
		{
			get
			{
				object parsedValues = base.GetParsedValues("Max-Forwards");
				if (parsedValues != null)
				{
					return new int?((int)parsedValues);
				}
				return null;
			}
			set
			{
				base.SetOrRemoveParsedValue("Max-Forwards", value);
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x00008D54 File Offset: 0x00006F54
		// (set) Token: 0x060001E5 RID: 485 RVA: 0x00008D66 File Offset: 0x00006F66
		public AuthenticationHeaderValue ProxyAuthorization
		{
			get
			{
				return (AuthenticationHeaderValue)base.GetParsedValues("Proxy-Authorization");
			}
			set
			{
				base.SetOrRemoveParsedValue("Proxy-Authorization", value);
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x00008D74 File Offset: 0x00006F74
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x00008D86 File Offset: 0x00006F86
		public RangeHeaderValue Range
		{
			get
			{
				return (RangeHeaderValue)base.GetParsedValues("Range");
			}
			set
			{
				base.SetOrRemoveParsedValue("Range", value);
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x00008D94 File Offset: 0x00006F94
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x00008DA6 File Offset: 0x00006FA6
		public Uri Referrer
		{
			get
			{
				return (Uri)base.GetParsedValues("Referer");
			}
			set
			{
				base.SetOrRemoveParsedValue("Referer", value);
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060001EA RID: 490 RVA: 0x00008DB4 File Offset: 0x00006FB4
		public HttpHeaderValueCollection<TransferCodingWithQualityHeaderValue> TE
		{
			get
			{
				if (this.te == null)
				{
					this.te = new HttpHeaderValueCollection<TransferCodingWithQualityHeaderValue>("TE", this);
				}
				return this.te;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00008DD5 File Offset: 0x00006FD5
		public HttpHeaderValueCollection<ProductInfoHeaderValue> UserAgent
		{
			get
			{
				if (this.userAgent == null)
				{
					this.userAgent = new HttpHeaderValueCollection<ProductInfoHeaderValue>("User-Agent", this);
				}
				return this.userAgent;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060001EC RID: 492 RVA: 0x00008DF6 File Offset: 0x00006FF6
		private HttpHeaderValueCollection<NameValueWithParametersHeaderValue> ExpectCore
		{
			get
			{
				if (this.expect == null)
				{
					this.expect = new HttpHeaderValueCollection<NameValueWithParametersHeaderValue>("Expect", this, HeaderUtilities.ExpectContinue);
				}
				return this.expect;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00008E1C File Offset: 0x0000701C
		// (set) Token: 0x060001EE RID: 494 RVA: 0x00008E29 File Offset: 0x00007029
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

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060001EF RID: 495 RVA: 0x00008E37 File Offset: 0x00007037
		public HttpHeaderValueCollection<string> Connection
		{
			get
			{
				return this.generalHeaders.Connection;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x00008E44 File Offset: 0x00007044
		// (set) Token: 0x060001F1 RID: 497 RVA: 0x00008E51 File Offset: 0x00007051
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

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x00008E5F File Offset: 0x0000705F
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x00008E6C File Offset: 0x0000706C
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

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x00008E7A File Offset: 0x0000707A
		public HttpHeaderValueCollection<NameValueHeaderValue> Pragma
		{
			get
			{
				return this.generalHeaders.Pragma;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x00008E87 File Offset: 0x00007087
		public HttpHeaderValueCollection<string> Trailer
		{
			get
			{
				return this.generalHeaders.Trailer;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x00008E94 File Offset: 0x00007094
		public HttpHeaderValueCollection<TransferCodingHeaderValue> TransferEncoding
		{
			get
			{
				return this.generalHeaders.TransferEncoding;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x00008EA1 File Offset: 0x000070A1
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x00008EAE File Offset: 0x000070AE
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

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x00008EBC File Offset: 0x000070BC
		public HttpHeaderValueCollection<ProductHeaderValue> Upgrade
		{
			get
			{
				return this.generalHeaders.Upgrade;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00008EC9 File Offset: 0x000070C9
		public HttpHeaderValueCollection<ViaHeaderValue> Via
		{
			get
			{
				return this.generalHeaders.Via;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060001FB RID: 507 RVA: 0x00008ED6 File Offset: 0x000070D6
		public HttpHeaderValueCollection<WarningHeaderValue> Warning
		{
			get
			{
				return this.generalHeaders.Warning;
			}
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00008EE3 File Offset: 0x000070E3
		internal HttpRequestHeaders()
		{
			this.generalHeaders = new HttpGeneralHeaders(this);
			base.SetConfiguration(HttpRequestHeaders.parserStore, HttpRequestHeaders.invalidHeaders);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00008F08 File Offset: 0x00007108
		static HttpRequestHeaders()
		{
			HttpRequestHeaders.parserStore.Add("Accept", MediaTypeHeaderParser.MultipleValuesParser);
			HttpRequestHeaders.parserStore.Add("Accept-Charset", GenericHeaderParser.MultipleValueStringWithQualityParser);
			HttpRequestHeaders.parserStore.Add("Accept-Encoding", GenericHeaderParser.MultipleValueStringWithQualityParser);
			HttpRequestHeaders.parserStore.Add("Accept-Language", GenericHeaderParser.MultipleValueStringWithQualityParser);
			HttpRequestHeaders.parserStore.Add("Authorization", GenericHeaderParser.SingleValueAuthenticationParser);
			HttpRequestHeaders.parserStore.Add("Expect", GenericHeaderParser.MultipleValueNameValueWithParametersParser);
			HttpRequestHeaders.parserStore.Add("From", GenericHeaderParser.MailAddressParser);
			HttpRequestHeaders.parserStore.Add("Host", GenericHeaderParser.HostParser);
			HttpRequestHeaders.parserStore.Add("If-Match", GenericHeaderParser.MultipleValueEntityTagParser);
			HttpRequestHeaders.parserStore.Add("If-Modified-Since", DateHeaderParser.Parser);
			HttpRequestHeaders.parserStore.Add("If-None-Match", GenericHeaderParser.MultipleValueEntityTagParser);
			HttpRequestHeaders.parserStore.Add("If-Range", GenericHeaderParser.RangeConditionParser);
			HttpRequestHeaders.parserStore.Add("If-Unmodified-Since", DateHeaderParser.Parser);
			HttpRequestHeaders.parserStore.Add("Max-Forwards", Int32NumberHeaderParser.Parser);
			HttpRequestHeaders.parserStore.Add("Proxy-Authorization", GenericHeaderParser.SingleValueAuthenticationParser);
			HttpRequestHeaders.parserStore.Add("Range", GenericHeaderParser.RangeParser);
			HttpRequestHeaders.parserStore.Add("Referer", UriHeaderParser.RelativeOrAbsoluteUriParser);
			HttpRequestHeaders.parserStore.Add("TE", TransferCodingHeaderParser.MultipleValueWithQualityParser);
			HttpRequestHeaders.parserStore.Add("User-Agent", ProductInfoHeaderParser.MultipleValueParser);
			HttpGeneralHeaders.AddParsers(HttpRequestHeaders.parserStore);
			HttpRequestHeaders.invalidHeaders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			HttpContentHeaders.AddKnownHeaders(HttpRequestHeaders.invalidHeaders);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x000090C4 File Offset: 0x000072C4
		internal static void AddKnownHeaders(HashSet<string> headerSet)
		{
			headerSet.Add("Accept");
			headerSet.Add("Accept-Charset");
			headerSet.Add("Accept-Encoding");
			headerSet.Add("Accept-Language");
			headerSet.Add("Authorization");
			headerSet.Add("Expect");
			headerSet.Add("From");
			headerSet.Add("Host");
			headerSet.Add("If-Match");
			headerSet.Add("If-Modified-Since");
			headerSet.Add("If-None-Match");
			headerSet.Add("If-Range");
			headerSet.Add("If-Unmodified-Since");
			headerSet.Add("Max-Forwards");
			headerSet.Add("Proxy-Authorization");
			headerSet.Add("Range");
			headerSet.Add("Referer");
			headerSet.Add("TE");
			headerSet.Add("User-Agent");
		}

		// Token: 0x060001FF RID: 511 RVA: 0x000091B8 File Offset: 0x000073B8
		internal override void AddHeaders(HttpHeaders sourceHeaders)
		{
			base.AddHeaders(sourceHeaders);
			HttpRequestHeaders httpRequestHeaders = sourceHeaders as HttpRequestHeaders;
			this.generalHeaders.AddSpecialsFrom(httpRequestHeaders.generalHeaders);
			if (this.ExpectContinue == null)
			{
				this.ExpectContinue = httpRequestHeaders.ExpectContinue;
			}
		}

		// Token: 0x0400008F RID: 143
		private static readonly Dictionary<string, HttpHeaderParser> parserStore = new Dictionary<string, HttpHeaderParser>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000090 RID: 144
		private static readonly HashSet<string> invalidHeaders;

		// Token: 0x04000091 RID: 145
		private HttpGeneralHeaders generalHeaders;

		// Token: 0x04000092 RID: 146
		private HttpHeaderValueCollection<MediaTypeWithQualityHeaderValue> accept;

		// Token: 0x04000093 RID: 147
		private HttpHeaderValueCollection<NameValueWithParametersHeaderValue> expect;

		// Token: 0x04000094 RID: 148
		private bool expectContinueSet;

		// Token: 0x04000095 RID: 149
		private HttpHeaderValueCollection<EntityTagHeaderValue> ifMatch;

		// Token: 0x04000096 RID: 150
		private HttpHeaderValueCollection<EntityTagHeaderValue> ifNoneMatch;

		// Token: 0x04000097 RID: 151
		private HttpHeaderValueCollection<TransferCodingWithQualityHeaderValue> te;

		// Token: 0x04000098 RID: 152
		private HttpHeaderValueCollection<ProductInfoHeaderValue> userAgent;

		// Token: 0x04000099 RID: 153
		private HttpHeaderValueCollection<StringWithQualityHeaderValue> acceptCharset;

		// Token: 0x0400009A RID: 154
		private HttpHeaderValueCollection<StringWithQualityHeaderValue> acceptEncoding;

		// Token: 0x0400009B RID: 155
		private HttpHeaderValueCollection<StringWithQualityHeaderValue> acceptLanguage;
	}
}
