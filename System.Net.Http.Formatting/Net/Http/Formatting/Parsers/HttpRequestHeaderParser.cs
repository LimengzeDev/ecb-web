using System;
using System.Web.Http;

namespace System.Net.Http.Formatting.Parsers
{
	// Token: 0x02000050 RID: 80
	internal class HttpRequestHeaderParser
	{
		// Token: 0x060002A7 RID: 679 RVA: 0x0000BBD8 File Offset: 0x00009DD8
		public HttpRequestHeaderParser(HttpUnsortedRequest httpRequest) : this(httpRequest, 2048, 16384)
		{
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000BBEC File Offset: 0x00009DEC
		public HttpRequestHeaderParser(HttpUnsortedRequest httpRequest, int maxRequestLineSize, int maxHeaderSize)
		{
			if (httpRequest == null)
			{
				throw Error.ArgumentNull("httpRequest");
			}
			this._httpRequest = httpRequest;
			this._requestLineParser = new HttpRequestLineParser(this._httpRequest, maxRequestLineSize);
			this._headerParser = new InternetMessageFormatHeaderParser(this._httpRequest.HttpHeaders, maxHeaderSize);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000BC40 File Offset: 0x00009E40
		public ParserState ParseBuffer(byte[] buffer, int bytesReady, ref int bytesConsumed)
		{
			if (buffer == null)
			{
				throw Error.ArgumentNull("buffer");
			}
			ParserState result = ParserState.NeedMoreData;
			ParserState parserState = ParserState.NeedMoreData;
			switch (this._requestStatus)
			{
			case HttpRequestHeaderParser.HttpRequestState.RequestLine:
				try
				{
					parserState = this._requestLineParser.ParseBuffer(buffer, bytesReady, ref bytesConsumed);
				}
				catch (Exception)
				{
					parserState = ParserState.Invalid;
				}
				if (parserState == ParserState.Done)
				{
					this._requestStatus = HttpRequestHeaderParser.HttpRequestState.RequestHeaders;
					parserState = ParserState.NeedMoreData;
				}
				else
				{
					if (parserState != ParserState.NeedMoreData)
					{
						return parserState;
					}
					return result;
				}
				break;
			case HttpRequestHeaderParser.HttpRequestState.RequestHeaders:
				break;
			default:
				return result;
			}
			if (bytesConsumed < bytesReady)
			{
				try
				{
					parserState = this._headerParser.ParseBuffer(buffer, bytesReady, ref bytesConsumed);
				}
				catch (Exception)
				{
					parserState = ParserState.Invalid;
				}
				if (parserState == ParserState.Done)
				{
					result = parserState;
				}
				else if (parserState != ParserState.NeedMoreData)
				{
					result = parserState;
				}
			}
			return result;
		}

		// Token: 0x040000E5 RID: 229
		internal const int DefaultMaxRequestLineSize = 2048;

		// Token: 0x040000E6 RID: 230
		internal const int DefaultMaxHeaderSize = 16384;

		// Token: 0x040000E7 RID: 231
		private HttpUnsortedRequest _httpRequest;

		// Token: 0x040000E8 RID: 232
		private HttpRequestHeaderParser.HttpRequestState _requestStatus;

		// Token: 0x040000E9 RID: 233
		private HttpRequestLineParser _requestLineParser;

		// Token: 0x040000EA RID: 234
		private InternetMessageFormatHeaderParser _headerParser;

		// Token: 0x02000051 RID: 81
		private enum HttpRequestState
		{
			// Token: 0x040000EC RID: 236
			RequestLine,
			// Token: 0x040000ED RID: 237
			RequestHeaders
		}
	}
}
