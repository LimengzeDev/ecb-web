using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http.Headers;
using System.Net.Http.Properties;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace System.Net.Http
{
	// Token: 0x0200004F RID: 79
	public class HttpMessageContent : HttpContent
	{
		// Token: 0x06000290 RID: 656 RVA: 0x0000B260 File Offset: 0x00009460
		public HttpMessageContent(HttpRequestMessage httpRequest)
		{
			if (httpRequest == null)
			{
				throw Error.ArgumentNull("httpRequest");
			}
			this.HttpRequestMessage = httpRequest;
			base.Headers.ContentType = new MediaTypeHeaderValue("application/http");
			base.Headers.ContentType.Parameters.Add(new NameValueHeaderValue("msgtype", "request"));
			this.InitializeStreamTask();
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000B2C8 File Offset: 0x000094C8
		public HttpMessageContent(HttpResponseMessage httpResponse)
		{
			if (httpResponse == null)
			{
				throw Error.ArgumentNull("httpResponse");
			}
			this.HttpResponseMessage = httpResponse;
			base.Headers.ContentType = new MediaTypeHeaderValue("application/http");
			base.Headers.ContentType.Parameters.Add(new NameValueHeaderValue("msgtype", "response"));
			this.InitializeStreamTask();
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000B32F File Offset: 0x0000952F
		private HttpContent Content
		{
			get
			{
				if (this.HttpRequestMessage == null)
				{
					return this.HttpResponseMessage.Content;
				}
				return this.HttpRequestMessage.Content;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000B350 File Offset: 0x00009550
		// (set) Token: 0x06000294 RID: 660 RVA: 0x0000B358 File Offset: 0x00009558
		public HttpRequestMessage HttpRequestMessage { get; private set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000295 RID: 661 RVA: 0x0000B361 File Offset: 0x00009561
		// (set) Token: 0x06000296 RID: 662 RVA: 0x0000B369 File Offset: 0x00009569
		public HttpResponseMessage HttpResponseMessage { get; private set; }

		// Token: 0x06000297 RID: 663 RVA: 0x0000B389 File Offset: 0x00009589
		private void InitializeStreamTask()
		{
			this._streamTask = new Lazy<Task<Stream>>(delegate()
			{
				if (this.Content != null)
				{
					return this.Content.ReadAsStreamAsync();
				}
				return null;
			});
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000B3A4 File Offset: 0x000095A4
		internal static bool ValidateHttpMessageContent(HttpContent content, bool isRequest, bool throwOnError)
		{
			if (content == null)
			{
				throw Error.ArgumentNull("content");
			}
			MediaTypeHeaderValue contentType = content.Headers.ContentType;
			if (contentType != null)
			{
				if (!contentType.MediaType.Equals("application/http", StringComparison.OrdinalIgnoreCase))
				{
					if (throwOnError)
					{
						throw Error.Argument("content", Resources.HttpMessageInvalidMediaType, new object[]
						{
							FormattingUtilities.HttpContentType.Name,
							isRequest ? "application/http; msgtype=request" : "application/http; msgtype=response"
						});
					}
					return false;
				}
				else
				{
					foreach (NameValueHeaderValue nameValueHeaderValue in contentType.Parameters)
					{
						if (nameValueHeaderValue.Name.Equals("msgtype", StringComparison.OrdinalIgnoreCase))
						{
							string text = FormattingUtilities.UnquoteToken(nameValueHeaderValue.Value);
							if (text.Equals(isRequest ? "request" : "response", StringComparison.OrdinalIgnoreCase))
							{
								return true;
							}
							if (throwOnError)
							{
								throw Error.Argument("content", Resources.HttpMessageInvalidMediaType, new object[]
								{
									FormattingUtilities.HttpContentType.Name,
									isRequest ? "application/http; msgtype=request" : "application/http; msgtype=response"
								});
							}
							return false;
						}
					}
				}
			}
			if (throwOnError)
			{
				throw Error.Argument("content", Resources.HttpMessageInvalidMediaType, new object[]
				{
					FormattingUtilities.HttpContentType.Name,
					isRequest ? "application/http; msgtype=request" : "application/http; msgtype=response"
				});
			}
			return false;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000B528 File Offset: 0x00009728
		protected override Task SerializeToStreamAsync(Stream stream, TransportContext context)
		{
			byte[] array = this.SerializeHeader();
			TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
			try
			{
				Tuple<HttpMessageContent, Stream, TaskCompletionSource<object>> state = new Tuple<HttpMessageContent, Stream, TaskCompletionSource<object>>(this, stream, taskCompletionSource);
				IAsyncResult asyncResult = stream.BeginWrite(array, 0, array.Length, HttpMessageContent._onWriteComplete, state);
				if (asyncResult.CompletedSynchronously)
				{
					HttpMessageContent.WriteComplete(asyncResult, this, stream, taskCompletionSource);
				}
			}
			catch (Exception exception)
			{
				taskCompletionSource.TrySetException(exception);
			}
			return taskCompletionSource.Task;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000B594 File Offset: 0x00009794
		protected override bool TryComputeLength(out long length)
		{
			bool flag = this._streamTask.Value != null;
			length = 0L;
			if (flag)
			{
				Stream stream;
				if (!this._streamTask.Value.TryGetResult(out stream) || stream == null || !stream.CanSeek)
				{
					length = -1L;
					return false;
				}
				length = stream.Length;
			}
			byte[] array = this.SerializeHeader();
			length += (long)array.Length;
			return true;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000B600 File Offset: 0x00009800
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this._streamTask != null && this._streamTask.IsValueCreated && this._streamTask.Value != null)
				{
					this._streamTask.Value.Catch((CatchInfo info) => info.Handled(), default(CancellationToken));
					this._streamTask = null;
				}
				if (this.HttpRequestMessage != null)
				{
					this.HttpRequestMessage.Dispose();
					this.HttpRequestMessage = null;
				}
				if (this.HttpResponseMessage != null)
				{
					this.HttpResponseMessage.Dispose();
					this.HttpResponseMessage = null;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000B6B0 File Offset: 0x000098B0
		private static void OnWriteComplete(IAsyncResult result)
		{
			if (result.CompletedSynchronously)
			{
				return;
			}
			Tuple<HttpMessageContent, Stream, TaskCompletionSource<object>> tuple = (Tuple<HttpMessageContent, Stream, TaskCompletionSource<object>>)result.AsyncState;
			try
			{
				HttpMessageContent.WriteComplete(result, tuple.Item1, tuple.Item2, tuple.Item3);
			}
			catch (Exception exception)
			{
				tuple.Item3.TrySetException(exception);
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000B750 File Offset: 0x00009950
		private static void WriteComplete(IAsyncResult result, HttpMessageContent thisPtr, Stream stream, TaskCompletionSource<object> writeTask)
		{
			try
			{
				stream.EndWrite(result);
			}
			catch (Exception exception)
			{
				writeTask.TrySetException(exception);
			}
			thisPtr.PrepareContentAsync().Then(delegate(HttpContent content)
			{
				if (content != null)
				{
					object completionResult = null;
					content.CopyToAsync(stream).CopyResultToCompletionSource(writeTask, completionResult);
					return;
				}
				writeTask.TrySetResult(null);
			}, default(CancellationToken), false);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000B7C4 File Offset: 0x000099C4
		private static void SerializeRequestLine(StringBuilder message, HttpRequestMessage httpRequest)
		{
			message.Append(httpRequest.Method + " ");
			message.Append(httpRequest.RequestUri.PathAndQuery + " ");
			message.Append("HTTP/" + ((httpRequest.Version != null) ? httpRequest.Version.ToString(2) : "1.1") + "\r\n");
			if (httpRequest.Headers.Host == null)
			{
				message.Append("Host: " + httpRequest.RequestUri.Authority + "\r\n");
			}
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000B86C File Offset: 0x00009A6C
		private static void SerializeStatusLine(StringBuilder message, HttpResponseMessage httpResponse)
		{
			message.Append("HTTP/" + ((httpResponse.Version != null) ? httpResponse.Version.ToString(2) : "1.1") + " ");
			message.Append((int)httpResponse.StatusCode + " ");
			message.Append(httpResponse.ReasonPhrase + "\r\n");
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000B8E4 File Offset: 0x00009AE4
		private static void SerializeHeaderFields(StringBuilder message, HttpHeaders headers)
		{
			if (headers != null)
			{
				foreach (KeyValuePair<string, IEnumerable<string>> keyValuePair in headers)
				{
					if (HttpMessageContent._singleValueHeaderFields.Contains(keyValuePair.Key))
					{
						using (IEnumerator<string> enumerator2 = keyValuePair.Value.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								string str = enumerator2.Current;
								message.Append(keyValuePair.Key + ": " + str + "\r\n");
							}
							continue;
						}
					}
					if (HttpMessageContent._spaceSeparatedValueHeaderFields.Contains(keyValuePair.Key))
					{
						message.Append(keyValuePair.Key + ": " + string.Join(" ", keyValuePair.Value) + "\r\n");
					}
					else
					{
						message.Append(keyValuePair.Key + ": " + string.Join(", ", keyValuePair.Value) + "\r\n");
					}
				}
			}
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000BA84 File Offset: 0x00009C84
		private Task<HttpContent> PrepareContentAsync()
		{
			if (this.Content == null)
			{
				return TaskHelpers.FromResult<HttpContent>(null);
			}
			bool runSynchronously = true;
			return this._streamTask.Value.Then(delegate(Stream readStream)
			{
				if (this._contentConsumed)
				{
					if (readStream == null || !readStream.CanRead)
					{
						throw Error.InvalidOperation(Resources.HttpMessageContentAlreadyRead, new object[]
						{
							FormattingUtilities.HttpContentType.Name,
							(this.HttpRequestMessage != null) ? FormattingUtilities.HttpRequestMessageType.Name : FormattingUtilities.HttpResponseMessageType.Name
						});
					}
					readStream.Position = 0L;
					this._contentConsumed = true;
				}
				return this.Content;
			}, default(CancellationToken), runSynchronously);
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000BAC8 File Offset: 0x00009CC8
		private byte[] SerializeHeader()
		{
			StringBuilder stringBuilder = new StringBuilder(2048);
			HttpHeaders headers;
			HttpContent content;
			if (this.HttpRequestMessage != null)
			{
				HttpMessageContent.SerializeRequestLine(stringBuilder, this.HttpRequestMessage);
				headers = this.HttpRequestMessage.Headers;
				content = this.HttpRequestMessage.Content;
			}
			else
			{
				HttpMessageContent.SerializeStatusLine(stringBuilder, this.HttpResponseMessage);
				headers = this.HttpResponseMessage.Headers;
				content = this.HttpResponseMessage.Content;
			}
			HttpMessageContent.SerializeHeaderFields(stringBuilder, headers);
			if (content != null)
			{
				HttpMessageContent.SerializeHeaderFields(stringBuilder, content.Headers);
			}
			stringBuilder.Append("\r\n");
			return Encoding.UTF8.GetBytes(stringBuilder.ToString());
		}

		// Token: 0x040000D2 RID: 210
		private const string SP = " ";

		// Token: 0x040000D3 RID: 211
		private const string ColonSP = ": ";

		// Token: 0x040000D4 RID: 212
		private const string CRLF = "\r\n";

		// Token: 0x040000D5 RID: 213
		private const string CommaSeparator = ", ";

		// Token: 0x040000D6 RID: 214
		private const int DefaultHeaderAllocation = 2048;

		// Token: 0x040000D7 RID: 215
		private const string DefaultMediaType = "application/http";

		// Token: 0x040000D8 RID: 216
		private const string MsgTypeParameter = "msgtype";

		// Token: 0x040000D9 RID: 217
		private const string DefaultRequestMsgType = "request";

		// Token: 0x040000DA RID: 218
		private const string DefaultResponseMsgType = "response";

		// Token: 0x040000DB RID: 219
		private const string DefaultRequestMediaType = "application/http; msgtype=request";

		// Token: 0x040000DC RID: 220
		private const string DefaultResponseMediaType = "application/http; msgtype=response";

		// Token: 0x040000DD RID: 221
		private static readonly AsyncCallback _onWriteComplete = new AsyncCallback(HttpMessageContent.OnWriteComplete);

		// Token: 0x040000DE RID: 222
		private static readonly HashSet<string> _singleValueHeaderFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"Cookie",
			"Set-Cookie",
			"X-Powered-By"
		};

		// Token: 0x040000DF RID: 223
		private static readonly HashSet<string> _spaceSeparatedValueHeaderFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"User-Agent"
		};

		// Token: 0x040000E0 RID: 224
		private bool _contentConsumed;

		// Token: 0x040000E1 RID: 225
		private Lazy<Task<Stream>> _streamTask;
	}
}
