using System;
using System.Net.Http.Properties;
using System.Text;
using System.Web.Http;

namespace System.Net.Http.Formatting.Parsers
{
	// Token: 0x02000052 RID: 82
	internal class HttpRequestLineParser
	{
		// Token: 0x060002AA RID: 682 RVA: 0x0000BCE8 File Offset: 0x00009EE8
		public HttpRequestLineParser(HttpUnsortedRequest httpRequest, int maxRequestLineSize)
		{
			if (maxRequestLineSize < 14)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("maxRequestLineSize", maxRequestLineSize, 14);
			}
			if (httpRequest == null)
			{
				throw Error.ArgumentNull("httpRequest");
			}
			this._httpRequest = httpRequest;
			this._maximumHeaderLength = maxRequestLineSize;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000BD44 File Offset: 0x00009F44
		public ParserState ParseBuffer(byte[] buffer, int bytesReady, ref int bytesConsumed)
		{
			if (buffer == null)
			{
				throw Error.ArgumentNull("buffer");
			}
			ParserState result = ParserState.NeedMoreData;
			if (bytesConsumed >= bytesReady)
			{
				return result;
			}
			try
			{
				result = HttpRequestLineParser.ParseRequestLine(buffer, bytesReady, ref bytesConsumed, ref this._requestLineState, this._maximumHeaderLength, ref this._totalBytesConsumed, this._currentToken, this._httpRequest);
			}
			catch (Exception)
			{
				result = ParserState.Invalid;
			}
			return result;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000BDA8 File Offset: 0x00009FA8
		private static ParserState ParseRequestLine(byte[] buffer, int bytesReady, ref int bytesConsumed, ref HttpRequestLineParser.HttpRequestLineState requestLineState, int maximumHeaderLength, ref int totalBytesConsumed, StringBuilder currentToken, HttpUnsortedRequest httpRequest)
		{
			int num = bytesConsumed;
			ParserState result = ParserState.DataTooBig;
			int num2 = (maximumHeaderLength <= 0) ? int.MaxValue : (maximumHeaderLength - totalBytesConsumed + bytesConsumed);
			if (bytesReady < num2)
			{
				result = ParserState.NeedMoreData;
				num2 = bytesReady;
			}
			int num3;
			switch (requestLineState)
			{
			case HttpRequestLineParser.HttpRequestLineState.RequestMethod:
				num3 = bytesConsumed;
				while (buffer[bytesConsumed] != 32)
				{
					if (buffer[bytesConsumed] < 33 || buffer[bytesConsumed] > 122)
					{
						result = ParserState.Invalid;
						goto IL_3AB;
					}
					if (++bytesConsumed == num2)
					{
						string @string = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
						currentToken.Append(@string);
						goto IL_3AB;
					}
				}
				if (bytesConsumed > num3)
				{
					string string2 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
					currentToken.Append(string2);
				}
				httpRequest.Method = new HttpMethod(currentToken.ToString());
				currentToken.Clear();
				requestLineState = HttpRequestLineParser.HttpRequestLineState.RequestUri;
				if (++bytesConsumed == num2)
				{
					goto IL_3AB;
				}
				break;
			case HttpRequestLineParser.HttpRequestLineState.RequestUri:
				break;
			case HttpRequestLineParser.HttpRequestLineState.BeforeVersionNumbers:
				goto IL_198;
			case HttpRequestLineParser.HttpRequestLineState.MajorVersionNumber:
				goto IL_268;
			case HttpRequestLineParser.HttpRequestLineState.MinorVersionNumber:
				goto IL_2FA;
			case HttpRequestLineParser.HttpRequestLineState.AfterCarriageReturn:
				goto IL_397;
			default:
				goto IL_3AB;
			}
			num3 = bytesConsumed;
			while (buffer[bytesConsumed] != 32)
			{
				if (buffer[bytesConsumed] == 13)
				{
					result = ParserState.Invalid;
					goto IL_3AB;
				}
				if (++bytesConsumed == num2)
				{
					string string3 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
					currentToken.Append(string3);
					goto IL_3AB;
				}
			}
			if (bytesConsumed > num3)
			{
				string string4 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
				currentToken.Append(string4);
			}
			if (currentToken.Length == 0)
			{
				throw new FormatException(Resources.HttpMessageParserEmptyUri);
			}
			httpRequest.RequestUri = currentToken.ToString();
			currentToken.Clear();
			requestLineState = HttpRequestLineParser.HttpRequestLineState.BeforeVersionNumbers;
			if (++bytesConsumed == num2)
			{
				goto IL_3AB;
			}
			IL_198:
			num3 = bytesConsumed;
			while (buffer[bytesConsumed] != 47)
			{
				if (buffer[bytesConsumed] < 33 || buffer[bytesConsumed] > 122)
				{
					result = ParserState.Invalid;
					goto IL_3AB;
				}
				if (++bytesConsumed == num2)
				{
					string string5 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
					currentToken.Append(string5);
					goto IL_3AB;
				}
			}
			if (bytesConsumed > num3)
			{
				string string6 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
				currentToken.Append(string6);
			}
			string text = currentToken.ToString();
			if (string.CompareOrdinal("HTTP", text) != 0)
			{
				throw new FormatException(Error.Format(Resources.HttpInvalidVersion, new object[]
				{
					text,
					"HTTP"
				}));
			}
			currentToken.Clear();
			requestLineState = HttpRequestLineParser.HttpRequestLineState.MajorVersionNumber;
			if (++bytesConsumed == num2)
			{
				goto IL_3AB;
			}
			IL_268:
			num3 = bytesConsumed;
			while (buffer[bytesConsumed] != 46)
			{
				if (buffer[bytesConsumed] < 48 || buffer[bytesConsumed] > 57)
				{
					result = ParserState.Invalid;
					goto IL_3AB;
				}
				if (++bytesConsumed == num2)
				{
					string string7 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
					currentToken.Append(string7);
					goto IL_3AB;
				}
			}
			if (bytesConsumed > num3)
			{
				string string8 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
				currentToken.Append(string8);
			}
			currentToken.Append('.');
			requestLineState = HttpRequestLineParser.HttpRequestLineState.MinorVersionNumber;
			if (++bytesConsumed == num2)
			{
				goto IL_3AB;
			}
			IL_2FA:
			num3 = bytesConsumed;
			while (buffer[bytesConsumed] != 13)
			{
				if (buffer[bytesConsumed] < 48 || buffer[bytesConsumed] > 57)
				{
					result = ParserState.Invalid;
					goto IL_3AB;
				}
				if (++bytesConsumed == num2)
				{
					string string9 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
					currentToken.Append(string9);
					goto IL_3AB;
				}
			}
			if (bytesConsumed > num3)
			{
				string string10 = Encoding.UTF8.GetString(buffer, num3, bytesConsumed - num3);
				currentToken.Append(string10);
			}
			httpRequest.Version = Version.Parse(currentToken.ToString());
			currentToken.Clear();
			requestLineState = HttpRequestLineParser.HttpRequestLineState.AfterCarriageReturn;
			if (++bytesConsumed == num2)
			{
				goto IL_3AB;
			}
			IL_397:
			if (buffer[bytesConsumed] != 10)
			{
				result = ParserState.Invalid;
			}
			else
			{
				result = ParserState.Done;
				bytesConsumed++;
			}
			IL_3AB:
			totalBytesConsumed += bytesConsumed - num;
			return result;
		}

		// Token: 0x040000EE RID: 238
		internal const int MinRequestLineSize = 14;

		// Token: 0x040000EF RID: 239
		private const int DefaultTokenAllocation = 2048;

		// Token: 0x040000F0 RID: 240
		private int _totalBytesConsumed;

		// Token: 0x040000F1 RID: 241
		private int _maximumHeaderLength;

		// Token: 0x040000F2 RID: 242
		private HttpRequestLineParser.HttpRequestLineState _requestLineState;

		// Token: 0x040000F3 RID: 243
		private HttpUnsortedRequest _httpRequest;

		// Token: 0x040000F4 RID: 244
		private StringBuilder _currentToken = new StringBuilder(2048);

		// Token: 0x02000053 RID: 83
		private enum HttpRequestLineState
		{
			// Token: 0x040000F6 RID: 246
			RequestMethod,
			// Token: 0x040000F7 RID: 247
			RequestUri,
			// Token: 0x040000F8 RID: 248
			BeforeVersionNumbers,
			// Token: 0x040000F9 RID: 249
			MajorVersionNumber,
			// Token: 0x040000FA RID: 250
			MinorVersionNumber,
			// Token: 0x040000FB RID: 251
			AfterCarriageReturn
		}
	}
}
