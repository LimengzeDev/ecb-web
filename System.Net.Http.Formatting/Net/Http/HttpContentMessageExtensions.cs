using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http.Formatting.Parsers;
using System.Net.Http.Headers;
using System.Net.Http.Properties;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace System.Net.Http
{
	// Token: 0x0200004B RID: 75
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpContentMessageExtensions
	{
		// Token: 0x06000262 RID: 610 RVA: 0x0000A538 File Offset: 0x00008738
		public static bool IsHttpRequestMessageContent(this HttpContent content)
		{
			if (content == null)
			{
				throw Error.ArgumentNull("content");
			}
			bool result;
			try
			{
				result = HttpMessageContent.ValidateHttpMessageContent(content, true, false);
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000A574 File Offset: 0x00008774
		public static bool IsHttpResponseMessageContent(this HttpContent content)
		{
			if (content == null)
			{
				throw Error.ArgumentNull("content");
			}
			bool result;
			try
			{
				result = HttpMessageContent.ValidateHttpMessageContent(content, false, false);
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000A5B0 File Offset: 0x000087B0
		public static Task<HttpRequestMessage> ReadAsHttpRequestMessageAsync(this HttpContent content)
		{
			return content.ReadAsHttpRequestMessageAsync(Uri.UriSchemeHttp, 32768);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000A5C2 File Offset: 0x000087C2
		public static Task<HttpRequestMessage> ReadAsHttpRequestMessageAsync(this HttpContent content, string uriScheme)
		{
			return content.ReadAsHttpRequestMessageAsync(uriScheme, 32768);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000A5D0 File Offset: 0x000087D0
		public static Task<HttpRequestMessage> ReadAsHttpRequestMessageAsync(this HttpContent content, string uriScheme, int bufferSize)
		{
			return content.ReadAsHttpRequestMessageAsync(uriScheme, bufferSize, 16384);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000A6AC File Offset: 0x000088AC
		public static Task<HttpRequestMessage> ReadAsHttpRequestMessageAsync(this HttpContent content, string uriScheme, int bufferSize, int maxHeaderSize)
		{
			if (content == null)
			{
				throw Error.ArgumentNull("content");
			}
			if (uriScheme == null)
			{
				throw Error.ArgumentNull("uriScheme");
			}
			if (!Uri.CheckSchemeName(uriScheme))
			{
				throw Error.Argument("uriScheme", Resources.HttpMessageParserInvalidUriScheme, new object[]
				{
					uriScheme,
					typeof(Uri).Name
				});
			}
			if (bufferSize < 256)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("bufferSize", bufferSize, 256);
			}
			if (maxHeaderSize < 2)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("maxHeaderSize", maxHeaderSize, 2);
			}
			HttpMessageContent.ValidateHttpMessageContent(content, true, true);
			return content.ReadAsStreamAsync().Then(delegate(Stream stream)
			{
				HttpUnsortedRequest httpRequest = new HttpUnsortedRequest();
				HttpRequestHeaderParser httpRequestHeaderParser = new HttpRequestHeaderParser(httpRequest, 2048, maxHeaderSize);
				byte[] array = new byte[bufferSize];
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					try
					{
						num = stream.Read(array, 0, array.Length);
					}
					catch (Exception innerException)
					{
						throw new IOException(Resources.HttpMessageErrorReading, innerException);
					}
					ParserState parserState;
					try
					{
						parserState = httpRequestHeaderParser.ParseBuffer(array, num, ref num2);
					}
					catch (Exception)
					{
						parserState = ParserState.Invalid;
					}
					if (parserState == ParserState.Done)
					{
						break;
					}
					if (parserState != ParserState.NeedMoreData)
					{
						goto Block_4;
					}
				}
				return HttpContentMessageExtensions.CreateHttpRequestMessage(uriScheme, httpRequest, stream, num - num2);
				Block_4:
				throw Error.InvalidOperation(Resources.HttpMessageParserError, new object[]
				{
					num2,
					array
				});
			}, default(CancellationToken), false);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000A7B1 File Offset: 0x000089B1
		public static Task<HttpResponseMessage> ReadAsHttpResponseMessageAsync(this HttpContent content)
		{
			return content.ReadAsHttpResponseMessageAsync(32768);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000A7BE File Offset: 0x000089BE
		public static Task<HttpResponseMessage> ReadAsHttpResponseMessageAsync(this HttpContent content, int bufferSize)
		{
			return content.ReadAsHttpResponseMessageAsync(bufferSize, 16384);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000A890 File Offset: 0x00008A90
		public static Task<HttpResponseMessage> ReadAsHttpResponseMessageAsync(this HttpContent content, int bufferSize, int maxHeaderSize)
		{
			if (content == null)
			{
				throw Error.ArgumentNull("content");
			}
			if (bufferSize < 256)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("bufferSize", bufferSize, 256);
			}
			if (maxHeaderSize < 2)
			{
				throw Error.ArgumentMustBeGreaterThanOrEqualTo("maxHeaderSize", maxHeaderSize, 2);
			}
			HttpMessageContent.ValidateHttpMessageContent(content, false, true);
			return content.ReadAsStreamAsync().Then(delegate(Stream stream)
			{
				HttpUnsortedResponse httpResponse = new HttpUnsortedResponse();
				HttpResponseHeaderParser httpResponseHeaderParser = new HttpResponseHeaderParser(httpResponse, 2048, maxHeaderSize);
				byte[] array = new byte[bufferSize];
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					try
					{
						num = stream.Read(array, 0, array.Length);
					}
					catch (Exception innerException)
					{
						throw new IOException(Resources.HttpMessageErrorReading, innerException);
					}
					ParserState parserState;
					try
					{
						parserState = httpResponseHeaderParser.ParseBuffer(array, num, ref num2);
					}
					catch (Exception)
					{
						parserState = ParserState.Invalid;
					}
					if (parserState == ParserState.Done)
					{
						break;
					}
					if (parserState != ParserState.NeedMoreData)
					{
						goto Block_4;
					}
				}
				return HttpContentMessageExtensions.CreateHttpResponseMessage(httpResponse, stream, num - num2);
				Block_4:
				throw Error.InvalidOperation(Resources.HttpMessageParserError, new object[]
				{
					num2,
					array
				});
			}, default(CancellationToken), false);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000A93C File Offset: 0x00008B3C
		private static Uri CreateRequestUri(string uriScheme, HttpUnsortedRequest httpRequest)
		{
			IEnumerable<string> source;
			if (!httpRequest.HttpHeaders.TryGetValues("Host", out source))
			{
				throw Error.InvalidOperation(Resources.HttpMessageParserInvalidHostCount, new object[]
				{
					"Host",
					0
				});
			}
			int num = source.Count<string>();
			if (num != 1)
			{
				throw Error.InvalidOperation(Resources.HttpMessageParserInvalidHostCount, new object[]
				{
					"Host",
					num
				});
			}
			string uriString = string.Format(CultureInfo.InvariantCulture, "{0}://{1}{2}", new object[]
			{
				uriScheme,
				source.ElementAt(0),
				httpRequest.RequestUri
			});
			return new Uri(uriString);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000A9F0 File Offset: 0x00008BF0
		private static HttpContent CreateHeaderFields(HttpHeaders source, HttpHeaders destination, Stream contentStream, int rewind)
		{
			HttpContentHeaders httpContentHeaders = null;
			HttpContent httpContent = null;
			foreach (KeyValuePair<string, IEnumerable<string>> keyValuePair in source)
			{
				if (!destination.TryAddWithoutValidation(keyValuePair.Key, keyValuePair.Value))
				{
					if (httpContentHeaders == null)
					{
						httpContentHeaders = FormattingUtilities.CreateEmptyContentHeaders();
					}
					httpContentHeaders.TryAddWithoutValidation(keyValuePair.Key, keyValuePair.Value);
				}
			}
			if (httpContentHeaders != null)
			{
				if (!contentStream.CanSeek)
				{
					throw Error.InvalidOperation(Resources.HttpMessageContentStreamMustBeSeekable, new object[]
					{
						"ContentReadStream",
						FormattingUtilities.HttpResponseMessageType.Name
					});
				}
				contentStream.Seek((long)(-(long)rewind), SeekOrigin.Current);
				httpContent = new StreamContent(contentStream);
				httpContentHeaders.CopyTo(httpContent.Headers);
			}
			return httpContent;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000AAC0 File Offset: 0x00008CC0
		private static HttpRequestMessage CreateHttpRequestMessage(string uriScheme, HttpUnsortedRequest httpRequest, Stream contentStream, int rewind)
		{
			HttpRequestMessage httpRequestMessage = new HttpRequestMessage();
			httpRequestMessage.Method = httpRequest.Method;
			httpRequestMessage.RequestUri = HttpContentMessageExtensions.CreateRequestUri(uriScheme, httpRequest);
			httpRequestMessage.Version = httpRequest.Version;
			httpRequestMessage.Content = HttpContentMessageExtensions.CreateHeaderFields(httpRequest.HttpHeaders, httpRequestMessage.Headers, contentStream, rewind);
			return httpRequestMessage;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000AB14 File Offset: 0x00008D14
		private static HttpResponseMessage CreateHttpResponseMessage(HttpUnsortedResponse httpResponse, Stream contentStream, int rewind)
		{
			HttpResponseMessage httpResponseMessage = new HttpResponseMessage();
			httpResponseMessage.Version = httpResponse.Version;
			httpResponseMessage.StatusCode = httpResponse.StatusCode;
			httpResponseMessage.ReasonPhrase = httpResponse.ReasonPhrase;
			httpResponseMessage.Content = HttpContentMessageExtensions.CreateHeaderFields(httpResponse.HttpHeaders, httpResponseMessage.Headers, contentStream, rewind);
			return httpResponseMessage;
		}

		// Token: 0x040000C4 RID: 196
		private const int MinBufferSize = 256;

		// Token: 0x040000C5 RID: 197
		private const int DefaultBufferSize = 32768;
	}
}
