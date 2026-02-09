using System;
using System.Web.Http;

namespace System.Net.Http.Formatting.Parsers
{
	// Token: 0x02000054 RID: 84
	internal class HttpResponseHeaderParser
	{
		// Token: 0x060002AD RID: 685 RVA: 0x0000C16B File Offset: 0x0000A36B
		public HttpResponseHeaderParser(HttpUnsortedResponse httpResponse) : this(httpResponse, 2048, 16384)
		{
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000C180 File Offset: 0x0000A380
		public HttpResponseHeaderParser(HttpUnsortedResponse httpResponse, int maxResponseLineSize, int maxHeaderSize)
		{
			if (httpResponse == null)
			{
				throw Error.ArgumentNull("httpResponse");
			}
			this._httpResponse = httpResponse;
			this._statusLineParser = new HttpStatusLineParser(this._httpResponse, maxResponseLineSize);
			this._headerParser = new InternetMessageFormatHeaderParser(this._httpResponse.HttpHeaders, maxHeaderSize);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000C1D4 File Offset: 0x0000A3D4
		public ParserState ParseBuffer(byte[] buffer, int bytesReady, ref int bytesConsumed)
		{
			if (buffer == null)
			{
				throw Error.ArgumentNull("buffer");
			}
			ParserState result = ParserState.NeedMoreData;
			ParserState parserState = ParserState.NeedMoreData;
			switch (this._responseStatus)
			{
			case HttpResponseHeaderParser.HttpResponseState.StatusLine:
				try
				{
					parserState = this._statusLineParser.ParseBuffer(buffer, bytesReady, ref bytesConsumed);
				}
				catch (Exception)
				{
					parserState = ParserState.Invalid;
				}
				if (parserState == ParserState.Done)
				{
					this._responseStatus = HttpResponseHeaderParser.HttpResponseState.ResponseHeaders;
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
			case HttpResponseHeaderParser.HttpResponseState.ResponseHeaders:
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

		// Token: 0x040000FC RID: 252
		internal const int DefaultMaxStatusLineSize = 2048;

		// Token: 0x040000FD RID: 253
		internal const int DefaultMaxHeaderSize = 16384;

		// Token: 0x040000FE RID: 254
		private HttpUnsortedResponse _httpResponse;

		// Token: 0x040000FF RID: 255
		private HttpResponseHeaderParser.HttpResponseState _responseStatus;

		// Token: 0x04000100 RID: 256
		private HttpStatusLineParser _statusLineParser;

		// Token: 0x04000101 RID: 257
		private InternetMessageFormatHeaderParser _headerParser;

		// Token: 0x02000055 RID: 85
		private enum HttpResponseState
		{
			// Token: 0x04000103 RID: 259
			StatusLine,
			// Token: 0x04000104 RID: 260
			ResponseHeaders
		}
	}
}
