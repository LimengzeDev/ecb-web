using System;
using System.Collections.Generic;

namespace System.Net.Http.Headers
{
	// Token: 0x0200001E RID: 30
	internal sealed class HttpGeneralHeaders
	{
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x000081D9 File Offset: 0x000063D9
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x000081F0 File Offset: 0x000063F0
		public CacheControlHeaderValue CacheControl
		{
			get
			{
				return (CacheControlHeaderValue)this.parent.GetParsedValues("Cache-Control");
			}
			set
			{
				this.parent.SetOrRemoveParsedValue("Cache-Control", value);
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00008203 File Offset: 0x00006403
		public HttpHeaderValueCollection<string> Connection
		{
			get
			{
				return this.ConnectionCore;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x0000820C File Offset: 0x0000640C
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00008248 File Offset: 0x00006448
		public bool? ConnectionClose
		{
			get
			{
				if (this.ConnectionCore.IsSpecialValueSet)
				{
					return new bool?(true);
				}
				if (this.connectionCloseSet)
				{
					return new bool?(false);
				}
				return null;
			}
			set
			{
				if (value == true)
				{
					this.connectionCloseSet = true;
					this.ConnectionCore.SetSpecialValue();
					return;
				}
				this.connectionCloseSet = (value != null);
				this.ConnectionCore.RemoveSpecialValue();
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00008297 File Offset: 0x00006497
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x000082A9 File Offset: 0x000064A9
		public DateTimeOffset? Date
		{
			get
			{
				return HeaderUtilities.GetDateTimeOffsetValue("Date", this.parent);
			}
			set
			{
				this.parent.SetOrRemoveParsedValue("Date", value);
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x000082C1 File Offset: 0x000064C1
		public HttpHeaderValueCollection<NameValueHeaderValue> Pragma
		{
			get
			{
				if (this.pragma == null)
				{
					this.pragma = new HttpHeaderValueCollection<NameValueHeaderValue>("Pragma", this.parent);
				}
				return this.pragma;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001AA RID: 426 RVA: 0x000082E7 File Offset: 0x000064E7
		public HttpHeaderValueCollection<string> Trailer
		{
			get
			{
				if (this.trailer == null)
				{
					this.trailer = new HttpHeaderValueCollection<string>("Trailer", this.parent, HeaderUtilities.TokenValidator);
				}
				return this.trailer;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00008312 File Offset: 0x00006512
		public HttpHeaderValueCollection<TransferCodingHeaderValue> TransferEncoding
		{
			get
			{
				return this.TransferEncodingCore;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001AC RID: 428 RVA: 0x0000831C File Offset: 0x0000651C
		// (set) Token: 0x060001AD RID: 429 RVA: 0x00008358 File Offset: 0x00006558
		public bool? TransferEncodingChunked
		{
			get
			{
				if (this.TransferEncodingCore.IsSpecialValueSet)
				{
					return new bool?(true);
				}
				if (this.transferEncodingChunkedSet)
				{
					return new bool?(false);
				}
				return null;
			}
			set
			{
				if (value == true)
				{
					this.transferEncodingChunkedSet = true;
					this.TransferEncodingCore.SetSpecialValue();
					return;
				}
				this.transferEncodingChunkedSet = (value != null);
				this.TransferEncodingCore.RemoveSpecialValue();
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001AE RID: 430 RVA: 0x000083A7 File Offset: 0x000065A7
		public HttpHeaderValueCollection<ProductHeaderValue> Upgrade
		{
			get
			{
				if (this.upgrade == null)
				{
					this.upgrade = new HttpHeaderValueCollection<ProductHeaderValue>("Upgrade", this.parent);
				}
				return this.upgrade;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001AF RID: 431 RVA: 0x000083CD File Offset: 0x000065CD
		public HttpHeaderValueCollection<ViaHeaderValue> Via
		{
			get
			{
				if (this.via == null)
				{
					this.via = new HttpHeaderValueCollection<ViaHeaderValue>("Via", this.parent);
				}
				return this.via;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x000083F3 File Offset: 0x000065F3
		public HttpHeaderValueCollection<WarningHeaderValue> Warning
		{
			get
			{
				if (this.warning == null)
				{
					this.warning = new HttpHeaderValueCollection<WarningHeaderValue>("Warning", this.parent);
				}
				return this.warning;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00008419 File Offset: 0x00006619
		private HttpHeaderValueCollection<string> ConnectionCore
		{
			get
			{
				if (this.connection == null)
				{
					this.connection = new HttpHeaderValueCollection<string>("Connection", this.parent, "close", HeaderUtilities.TokenValidator);
				}
				return this.connection;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00008449 File Offset: 0x00006649
		private HttpHeaderValueCollection<TransferCodingHeaderValue> TransferEncodingCore
		{
			get
			{
				if (this.transferEncoding == null)
				{
					this.transferEncoding = new HttpHeaderValueCollection<TransferCodingHeaderValue>("Transfer-Encoding", this.parent, HeaderUtilities.TransferEncodingChunked);
				}
				return this.transferEncoding;
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00008474 File Offset: 0x00006674
		internal HttpGeneralHeaders(HttpHeaders parent)
		{
			this.parent = parent;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00008484 File Offset: 0x00006684
		internal static void AddParsers(Dictionary<string, HttpHeaderParser> parserStore)
		{
			parserStore.Add("Cache-Control", CacheControlHeaderParser.Parser);
			parserStore.Add("Connection", GenericHeaderParser.TokenListParser);
			parserStore.Add("Date", DateHeaderParser.Parser);
			parserStore.Add("Pragma", GenericHeaderParser.MultipleValueNameValueParser);
			parserStore.Add("Trailer", GenericHeaderParser.TokenListParser);
			parserStore.Add("Transfer-Encoding", TransferCodingHeaderParser.MultipleValueParser);
			parserStore.Add("Upgrade", GenericHeaderParser.MultipleValueProductParser);
			parserStore.Add("Via", GenericHeaderParser.MultipleValueViaParser);
			parserStore.Add("Warning", GenericHeaderParser.MultipleValueWarningParser);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00008524 File Offset: 0x00006724
		internal static void AddKnownHeaders(HashSet<string> headerSet)
		{
			headerSet.Add("Cache-Control");
			headerSet.Add("Connection");
			headerSet.Add("Date");
			headerSet.Add("Pragma");
			headerSet.Add("Trailer");
			headerSet.Add("Transfer-Encoding");
			headerSet.Add("Upgrade");
			headerSet.Add("Via");
			headerSet.Add("Warning");
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x000085A0 File Offset: 0x000067A0
		internal void AddSpecialsFrom(HttpGeneralHeaders sourceHeaders)
		{
			if (this.TransferEncodingChunked == null)
			{
				this.TransferEncodingChunked = sourceHeaders.TransferEncodingChunked;
			}
			if (this.ConnectionClose == null)
			{
				this.ConnectionClose = sourceHeaders.ConnectionClose;
			}
		}

		// Token: 0x04000081 RID: 129
		private HttpHeaderValueCollection<string> connection;

		// Token: 0x04000082 RID: 130
		private HttpHeaderValueCollection<string> trailer;

		// Token: 0x04000083 RID: 131
		private HttpHeaderValueCollection<TransferCodingHeaderValue> transferEncoding;

		// Token: 0x04000084 RID: 132
		private HttpHeaderValueCollection<ProductHeaderValue> upgrade;

		// Token: 0x04000085 RID: 133
		private HttpHeaderValueCollection<ViaHeaderValue> via;

		// Token: 0x04000086 RID: 134
		private HttpHeaderValueCollection<WarningHeaderValue> warning;

		// Token: 0x04000087 RID: 135
		private HttpHeaderValueCollection<NameValueHeaderValue> pragma;

		// Token: 0x04000088 RID: 136
		private HttpHeaders parent;

		// Token: 0x04000089 RID: 137
		private bool transferEncodingChunkedSet;

		// Token: 0x0400008A RID: 138
		private bool connectionCloseSet;
	}
}
