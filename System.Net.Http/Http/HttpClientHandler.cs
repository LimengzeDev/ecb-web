using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x0200003B RID: 59
	public class HttpClientHandler : HttpMessageHandler
	{
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000363 RID: 867 RVA: 0x0000D6FF File Offset: 0x0000B8FF
		public virtual bool SupportsAutomaticDecompression
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000364 RID: 868 RVA: 0x0000D702 File Offset: 0x0000B902
		public virtual bool SupportsProxy
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000365 RID: 869 RVA: 0x0000D705 File Offset: 0x0000B905
		public virtual bool SupportsRedirectConfiguration
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000366 RID: 870 RVA: 0x0000D708 File Offset: 0x0000B908
		// (set) Token: 0x06000367 RID: 871 RVA: 0x0000D710 File Offset: 0x0000B910
		public bool UseCookies
		{
			get
			{
				return this.useCookies;
			}
			set
			{
				this.CheckDisposedOrStarted();
				this.useCookies = value;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0000D71F File Offset: 0x0000B91F
		// (set) Token: 0x06000369 RID: 873 RVA: 0x0000D728 File Offset: 0x0000B928
		public CookieContainer CookieContainer
		{
			get
			{
				return this.cookieContainer;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (!this.UseCookies)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, SR.net_http_invalid_enable_first, new object[]
					{
						"UseCookies",
						"true"
					}));
				}
				this.CheckDisposedOrStarted();
				this.cookieContainer = value;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0000D785 File Offset: 0x0000B985
		// (set) Token: 0x0600036B RID: 875 RVA: 0x0000D78D File Offset: 0x0000B98D
		public ClientCertificateOption ClientCertificateOptions
		{
			get
			{
				return this.clientCertOptions;
			}
			set
			{
				if (value != ClientCertificateOption.Manual && value != ClientCertificateOption.Automatic)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.CheckDisposedOrStarted();
				this.clientCertOptions = value;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0000D7AE File Offset: 0x0000B9AE
		// (set) Token: 0x0600036D RID: 877 RVA: 0x0000D7B6 File Offset: 0x0000B9B6
		public DecompressionMethods AutomaticDecompression
		{
			get
			{
				return this.automaticDecompression;
			}
			set
			{
				this.CheckDisposedOrStarted();
				this.automaticDecompression = value;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600036E RID: 878 RVA: 0x0000D7C5 File Offset: 0x0000B9C5
		// (set) Token: 0x0600036F RID: 879 RVA: 0x0000D7CD File Offset: 0x0000B9CD
		public bool UseProxy
		{
			get
			{
				return this.useProxy;
			}
			set
			{
				this.CheckDisposedOrStarted();
				this.useProxy = value;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000370 RID: 880 RVA: 0x0000D7DC File Offset: 0x0000B9DC
		// (set) Token: 0x06000371 RID: 881 RVA: 0x0000D7E4 File Offset: 0x0000B9E4
		public IWebProxy Proxy
		{
			get
			{
				return this.proxy;
			}
			[SecuritySafeCritical]
			set
			{
				if (!this.UseProxy && value != null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, SR.net_http_invalid_enable_first, new object[]
					{
						"UseProxy",
						"true"
					}));
				}
				this.CheckDisposedOrStarted();
				ExceptionHelper.WebPermissionUnrestricted.Demand();
				this.proxy = value;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0000D840 File Offset: 0x0000BA40
		// (set) Token: 0x06000373 RID: 883 RVA: 0x0000D848 File Offset: 0x0000BA48
		public bool PreAuthenticate
		{
			get
			{
				return this.preAuthenticate;
			}
			set
			{
				this.CheckDisposedOrStarted();
				this.preAuthenticate = value;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0000D857 File Offset: 0x0000BA57
		// (set) Token: 0x06000375 RID: 885 RVA: 0x0000D85F File Offset: 0x0000BA5F
		public bool UseDefaultCredentials
		{
			get
			{
				return this.useDefaultCredentials;
			}
			set
			{
				this.CheckDisposedOrStarted();
				this.useDefaultCredentials = value;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000376 RID: 886 RVA: 0x0000D86E File Offset: 0x0000BA6E
		// (set) Token: 0x06000377 RID: 887 RVA: 0x0000D876 File Offset: 0x0000BA76
		public ICredentials Credentials
		{
			get
			{
				return this.credentials;
			}
			set
			{
				this.CheckDisposedOrStarted();
				this.credentials = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000378 RID: 888 RVA: 0x0000D885 File Offset: 0x0000BA85
		// (set) Token: 0x06000379 RID: 889 RVA: 0x0000D88D File Offset: 0x0000BA8D
		public bool AllowAutoRedirect
		{
			get
			{
				return this.allowAutoRedirect;
			}
			set
			{
				this.CheckDisposedOrStarted();
				this.allowAutoRedirect = value;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600037A RID: 890 RVA: 0x0000D89C File Offset: 0x0000BA9C
		// (set) Token: 0x0600037B RID: 891 RVA: 0x0000D8A4 File Offset: 0x0000BAA4
		public int MaxAutomaticRedirections
		{
			get
			{
				return this.maxAutomaticRedirections;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.CheckDisposedOrStarted();
				this.maxAutomaticRedirections = value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600037C RID: 892 RVA: 0x0000D8C2 File Offset: 0x0000BAC2
		// (set) Token: 0x0600037D RID: 893 RVA: 0x0000D8CC File Offset: 0x0000BACC
		public long MaxRequestContentBufferSize
		{
			get
			{
				return this.maxRequestContentBufferSize;
			}
			set
			{
				if (value < 0L)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (value > 2147483647L)
				{
					throw new ArgumentOutOfRangeException("value", value, string.Format(CultureInfo.InvariantCulture, SR.net_http_content_buffersize_limit, new object[]
					{
						2147483647L
					}));
				}
				this.CheckDisposedOrStarted();
				this.maxRequestContentBufferSize = value;
			}
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0000D938 File Offset: 0x0000BB38
		public HttpClientHandler()
		{
			this.startRequest = new Action<object>(this.StartRequest);
			this.getRequestStreamCallback = new AsyncCallback(this.GetRequestStreamCallback);
			this.getResponseCallback = new AsyncCallback(this.GetResponseCallback);
			this.connectionGroupName = RuntimeHelpers.GetHashCode(this).ToString(NumberFormatInfo.InvariantInfo);
			this.allowAutoRedirect = true;
			this.maxRequestContentBufferSize = 2147483647L;
			this.automaticDecompression = DecompressionMethods.None;
			this.cookieContainer = new CookieContainer();
			this.credentials = null;
			this.maxAutomaticRedirections = 50;
			this.preAuthenticate = false;
			this.proxy = null;
			this.useProxy = true;
			this.useCookies = true;
			this.useDefaultCredentials = false;
			this.clientCertOptions = ClientCertificateOption.Manual;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0000D9F8 File Offset: 0x0000BBF8
		protected override void Dispose(bool disposing)
		{
			if (disposing && !this.disposed)
			{
				this.disposed = true;
				if (this.lastUsedRequestUri != null)
				{
					ServicePoint servicePoint = ServicePointManager.FindServicePoint(this.lastUsedRequestUri);
					if (servicePoint != null)
					{
						servicePoint.CloseConnectionGroup(this.connectionGroupName);
					}
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0000DA4C File Offset: 0x0000BC4C
		private HttpWebRequest CreateAndPrepareWebRequest(HttpRequestMessage request)
		{
			HttpWebRequest httpWebRequest = WebRequest.CreateDefault(request.RequestUri) as HttpWebRequest;
			httpWebRequest.ConnectionGroupName = this.connectionGroupName;
			if (Logging.On)
			{
				Logging.Associate(Logging.Http, request, httpWebRequest);
			}
			httpWebRequest.Method = request.Method.Method;
			httpWebRequest.ProtocolVersion = request.Version;
			this.SetDefaultOptions(httpWebRequest);
			HttpClientHandler.SetConnectionOptions(httpWebRequest, request);
			this.SetServicePointOptions(httpWebRequest, request);
			HttpClientHandler.SetRequestHeaders(httpWebRequest, request);
			HttpClientHandler.SetContentHeaders(httpWebRequest, request);
			this.InitializeWebRequest(request, httpWebRequest);
			return httpWebRequest;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0000DAD3 File Offset: 0x0000BCD3
		internal virtual void InitializeWebRequest(HttpRequestMessage request, HttpWebRequest webRequest)
		{
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0000DAD8 File Offset: 0x0000BCD8
		private void SetDefaultOptions(HttpWebRequest webRequest)
		{
			webRequest.Timeout = -1;
			webRequest.AllowAutoRedirect = this.allowAutoRedirect;
			webRequest.AutomaticDecompression = this.automaticDecompression;
			webRequest.PreAuthenticate = this.preAuthenticate;
			if (this.useDefaultCredentials)
			{
				webRequest.UseDefaultCredentials = true;
			}
			else
			{
				webRequest.Credentials = this.credentials;
			}
			if (this.allowAutoRedirect)
			{
				webRequest.MaximumAutomaticRedirections = this.maxAutomaticRedirections;
			}
			if (this.useProxy)
			{
				if (this.proxy != null)
				{
					webRequest.Proxy = this.proxy;
				}
			}
			else
			{
				webRequest.Proxy = null;
			}
			if (this.useCookies)
			{
				webRequest.CookieContainer = this.cookieContainer;
			}
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0000DB7C File Offset: 0x0000BD7C
		private static void SetConnectionOptions(HttpWebRequest webRequest, HttpRequestMessage request)
		{
			if (request.Version <= HttpVersion.Version10)
			{
				bool keepAlive = false;
				foreach (string strA in request.Headers.Connection)
				{
					if (string.Compare(strA, "Keep-Alive", StringComparison.OrdinalIgnoreCase) == 0)
					{
						keepAlive = true;
						break;
					}
				}
				webRequest.KeepAlive = keepAlive;
				return;
			}
			if (request.Headers.ConnectionClose == true)
			{
				webRequest.KeepAlive = false;
			}
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0000DC20 File Offset: 0x0000BE20
		private void SetServicePointOptions(HttpWebRequest webRequest, HttpRequestMessage request)
		{
			HttpRequestHeaders headers = request.Headers;
			bool? expectContinue = headers.ExpectContinue;
			if (expectContinue != null)
			{
				ServicePoint servicePoint = webRequest.ServicePoint;
				servicePoint.Expect100Continue = expectContinue.Value;
			}
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0000DC80 File Offset: 0x0000BE80
		private static void SetRequestHeaders(HttpWebRequest webRequest, HttpRequestMessage request)
		{
			WebHeaderCollection headers = webRequest.Headers;
			HttpRequestHeaders headers2 = request.Headers;
			bool flag = headers2.Contains("Host");
			bool flag2 = headers2.Contains("Expect");
			bool flag3 = headers2.Contains("Transfer-Encoding");
			bool flag4 = headers2.Contains("Connection");
			bool flag5 = headers2.Contains("Accept");
			bool flag6 = headers2.Contains("Range");
			bool flag7 = headers2.Contains("Referer");
			bool flag8 = headers2.Contains("User-Agent");
			bool flag9 = headers2.Contains("Date");
			bool flag10 = headers2.Contains("If-Modified-Since");
			if (flag9)
			{
				DateTimeOffset? date = headers2.Date;
				if (date != null)
				{
					webRequest.Date = date.Value.UtcDateTime;
				}
			}
			if (flag10)
			{
				DateTimeOffset? ifModifiedSince = headers2.IfModifiedSince;
				if (ifModifiedSince != null)
				{
					webRequest.IfModifiedSince = ifModifiedSince.Value.UtcDateTime;
				}
			}
			if (flag6)
			{
				RangeHeaderValue range = headers2.Range;
				if (range != null)
				{
					foreach (RangeItemHeaderValue rangeItemHeaderValue in range.Ranges)
					{
						webRequest.AddRange(rangeItemHeaderValue.From.Value, rangeItemHeaderValue.To.Value);
					}
				}
			}
			if (flag7)
			{
				Uri referrer = headers2.Referrer;
				if (referrer != null)
				{
					webRequest.Referer = referrer.OriginalString;
				}
			}
			if (flag5 && headers2.Accept.Count > 0)
			{
				webRequest.Accept = headers2.Accept.ToString();
			}
			if (flag8 && headers2.UserAgent.Count > 0)
			{
				webRequest.UserAgent = headers2.UserAgent.ToString();
			}
			if (flag)
			{
				string host = headers2.Host;
				if (host != null)
				{
					webRequest.Host = host;
				}
			}
			if (flag2)
			{
				string headerStringWithoutSpecial = headers2.Expect.GetHeaderStringWithoutSpecial();
				if (!string.IsNullOrEmpty(headerStringWithoutSpecial) || !headers2.Expect.IsSpecialValueSet)
				{
					webRequest.Expect = headerStringWithoutSpecial;
				}
			}
			if (flag3)
			{
				string headerStringWithoutSpecial2 = headers2.TransferEncoding.GetHeaderStringWithoutSpecial();
				if (!string.IsNullOrEmpty(headerStringWithoutSpecial2) || !headers2.TransferEncoding.IsSpecialValueSet)
				{
					webRequest.SendChunked = true;
					webRequest.TransferEncoding = headerStringWithoutSpecial2;
					webRequest.SendChunked = false;
				}
			}
			if (flag4)
			{
				string text = string.Join(", ", from item in headers2.Connection
				where string.Compare(item, "Keep-Alive", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(item, "close", StringComparison.OrdinalIgnoreCase) != 0
				select item);
				if (!string.IsNullOrEmpty(text) || !headers2.Connection.IsSpecialValueSet)
				{
					webRequest.Connection = text;
				}
			}
			foreach (KeyValuePair<string, string> keyValuePair in request.Headers.GetHeaderStrings())
			{
				string key = keyValuePair.Key;
				if ((!flag || !HttpClientHandler.AreEqual("Host", key)) && (!flag2 || !HttpClientHandler.AreEqual("Expect", key)) && (!flag3 || !HttpClientHandler.AreEqual("Transfer-Encoding", key)) && (!flag5 || !HttpClientHandler.AreEqual("Accept", key)) && (!flag6 || !HttpClientHandler.AreEqual("Range", key)) && (!flag7 || !HttpClientHandler.AreEqual("Referer", key)) && (!flag8 || !HttpClientHandler.AreEqual("User-Agent", key)) && (!flag9 || !HttpClientHandler.AreEqual("Date", key)) && (!flag10 || !HttpClientHandler.AreEqual("If-Modified-Since", key)) && (!flag4 || !HttpClientHandler.AreEqual("Connection", key)))
				{
					headers.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0000E04C File Offset: 0x0000C24C
		private static void SetContentHeaders(HttpWebRequest webRequest, HttpRequestMessage request)
		{
			if (request.Content != null)
			{
				HttpContentHeaders headers = request.Content.Headers;
				if (headers.Contains("Content-Length"))
				{
					using (IEnumerator<KeyValuePair<string, IEnumerable<string>>> enumerator = request.Content.Headers.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<string, IEnumerable<string>> header = enumerator.Current;
							if (string.Compare("Content-Length", header.Key, StringComparison.OrdinalIgnoreCase) != 0)
							{
								HttpClientHandler.SetContentHeader(webRequest, header);
							}
						}
						return;
					}
				}
				foreach (KeyValuePair<string, IEnumerable<string>> header2 in request.Content.Headers)
				{
					HttpClientHandler.SetContentHeader(webRequest, header2);
				}
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0000E11C File Offset: 0x0000C31C
		private static void SetContentHeader(HttpWebRequest webRequest, KeyValuePair<string, IEnumerable<string>> header)
		{
			if (string.Compare("Content-Type", header.Key, StringComparison.OrdinalIgnoreCase) == 0)
			{
				webRequest.ContentType = string.Join(", ", header.Value);
				return;
			}
			webRequest.Headers.Add(header.Key, string.Join(", ", header.Value));
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0000E178 File Offset: 0x0000C378
		protected internal override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request", SR.net_http_handler_norequest);
			}
			this.CheckDisposed();
			if (Logging.On)
			{
				Logging.Enter(Logging.Http, this, "SendAsync", request);
			}
			this.SetOperationStarted();
			TaskCompletionSource<HttpResponseMessage> taskCompletionSource = new TaskCompletionSource<HttpResponseMessage>();
			HttpClientHandler.RequestState requestState = new HttpClientHandler.RequestState();
			requestState.tcs = taskCompletionSource;
			requestState.cancellationToken = cancellationToken;
			requestState.requestMessage = request;
			this.lastUsedRequestUri = request.RequestUri;
			try
			{
				HttpWebRequest httpWebRequest = this.CreateAndPrepareWebRequest(request);
				requestState.webRequest = httpWebRequest;
				cancellationToken.Register(HttpClientHandler.onCancel, httpWebRequest);
				if (ExecutionContext.IsFlowSuppressed())
				{
					IWebProxy webProxy = null;
					if (this.useProxy)
					{
						webProxy = (this.proxy ?? WebRequest.DefaultWebProxy);
					}
					if (this.UseDefaultCredentials || this.Credentials != null || (webProxy != null && webProxy.Credentials != null))
					{
						this.SafeCaptureIdenity(requestState);
					}
				}
				Task.Factory.StartNew(this.startRequest, requestState);
			}
			catch (Exception e)
			{
				this.HandleAsyncException(requestState, e);
			}
			if (Logging.On)
			{
				Logging.Exit(Logging.Http, this, "SendAsync", taskCompletionSource.Task);
			}
			return taskCompletionSource.Task;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0000E2A0 File Offset: 0x0000C4A0
		private void StartRequest(object obj)
		{
			HttpClientHandler.RequestState requestState = obj as HttpClientHandler.RequestState;
			try
			{
				if (requestState.requestMessage.Content != null)
				{
					this.PrepareAndStartContentUpload(requestState);
				}
				else
				{
					requestState.webRequest.ContentLength = 0L;
					this.StartGettingResponse(requestState);
				}
			}
			catch (Exception e)
			{
				this.HandleAsyncException(requestState, e);
			}
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0000E3A0 File Offset: 0x0000C5A0
		private void PrepareAndStartContentUpload(HttpClientHandler.RequestState state)
		{
			HttpContent requestContent = state.requestMessage.Content;
			try
			{
				if (state.requestMessage.Headers.TransferEncodingChunked == true)
				{
					state.webRequest.SendChunked = true;
					this.StartGettingRequestStream(state);
				}
				else
				{
					long? contentLength = requestContent.Headers.ContentLength;
					if (contentLength != null)
					{
						state.webRequest.ContentLength = contentLength.Value;
						this.StartGettingRequestStream(state);
					}
					else
					{
						if (this.maxRequestContentBufferSize == 0L)
						{
							throw new HttpRequestException(SR.net_http_handler_nocontentlength);
						}
						requestContent.LoadIntoBufferAsync(this.maxRequestContentBufferSize).ContinueWithStandard(delegate(Task task)
						{
							if (task.IsFaulted)
							{
								this.HandleAsyncException(state, task.Exception.GetBaseException());
								return;
							}
							contentLength = requestContent.Headers.ContentLength;
							state.webRequest.ContentLength = contentLength.Value;
							this.StartGettingRequestStream(state);
						});
					}
				}
			}
			catch (Exception e)
			{
				this.HandleAsyncException(state, e);
			}
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0000E4E0 File Offset: 0x0000C6E0
		private void StartGettingRequestStream(HttpClientHandler.RequestState state)
		{
			if (state.identity != null)
			{
				using (state.identity.Impersonate())
				{
					state.webRequest.BeginGetRequestStream(this.getRequestStreamCallback, state);
					return;
				}
			}
			state.webRequest.BeginGetRequestStream(this.getRequestStreamCallback, state);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0000E5E4 File Offset: 0x0000C7E4
		private void GetRequestStreamCallback(IAsyncResult ar)
		{
			HttpClientHandler.RequestState state = ar.AsyncState as HttpClientHandler.RequestState;
			try
			{
				TransportContext context = null;
				Stream stream = state.webRequest.EndGetRequestStream(ar, out context);
				state.requestStream = stream;
				state.requestMessage.Content.CopyToAsync(stream, context).ContinueWithStandard(delegate(Task task)
				{
					try
					{
						if (task.IsFaulted)
						{
							this.HandleAsyncException(state, task.Exception.GetBaseException());
						}
						else if (task.IsCanceled)
						{
							state.tcs.TrySetCanceled();
						}
						else
						{
							state.requestStream.Close();
							this.StartGettingResponse(state);
						}
					}
					catch (Exception e2)
					{
						this.HandleAsyncException(state, e2);
					}
				});
			}
			catch (Exception e)
			{
				this.HandleAsyncException(state, e);
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000E68C File Offset: 0x0000C88C
		private void StartGettingResponse(HttpClientHandler.RequestState state)
		{
			if (state.identity != null)
			{
				using (state.identity.Impersonate())
				{
					state.webRequest.BeginGetResponse(this.getResponseCallback, state);
					return;
				}
			}
			state.webRequest.BeginGetResponse(this.getResponseCallback, state);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0000E6F0 File Offset: 0x0000C8F0
		private void GetResponseCallback(IAsyncResult ar)
		{
			HttpClientHandler.RequestState requestState = ar.AsyncState as HttpClientHandler.RequestState;
			try
			{
				HttpWebResponse webResponse = requestState.webRequest.EndGetResponse(ar) as HttpWebResponse;
				requestState.tcs.TrySetResult(this.CreateResponseMessage(webResponse, requestState.requestMessage));
			}
			catch (Exception e)
			{
				this.HandleAsyncException(requestState, e);
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000E754 File Offset: 0x0000C954
		private bool TryGetExceptionResponse(WebException webException, HttpRequestMessage requestMessage, out HttpResponseMessage httpResponseMessage)
		{
			if (webException != null && webException.Response != null)
			{
				HttpWebResponse httpWebResponse = webException.Response as HttpWebResponse;
				if (httpWebResponse != null)
				{
					httpResponseMessage = this.CreateResponseMessage(httpWebResponse, requestMessage);
					return true;
				}
			}
			httpResponseMessage = null;
			return false;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000E78C File Offset: 0x0000C98C
		private HttpResponseMessage CreateResponseMessage(HttpWebResponse webResponse, HttpRequestMessage request)
		{
			HttpResponseMessage httpResponseMessage = new HttpResponseMessage(webResponse.StatusCode);
			httpResponseMessage.ReasonPhrase = webResponse.StatusDescription;
			httpResponseMessage.Version = webResponse.ProtocolVersion;
			httpResponseMessage.RequestMessage = request;
			httpResponseMessage.Content = new StreamContent(new HttpClientHandler.WebExceptionWrapperStream(webResponse.GetResponseStream()));
			request.RequestUri = webResponse.ResponseUri;
			WebHeaderCollection headers = webResponse.Headers;
			HttpContentHeaders headers2 = httpResponseMessage.Content.Headers;
			HttpResponseHeaders headers3 = httpResponseMessage.Headers;
			if (webResponse.ContentLength >= 0L)
			{
				headers2.ContentLength = new long?(webResponse.ContentLength);
			}
			for (int i = 0; i < headers.Count; i++)
			{
				string key = headers.GetKey(i);
				if (string.Compare(key, "Content-Length", StringComparison.OrdinalIgnoreCase) != 0)
				{
					string[] values = headers.GetValues(i);
					if (!headers3.TryAddWithoutValidation(key, values))
					{
						headers2.TryAddWithoutValidation(key, values);
					}
				}
			}
			return httpResponseMessage;
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0000E86C File Offset: 0x0000CA6C
		private void HandleAsyncException(HttpClientHandler.RequestState state, Exception e)
		{
			if (Logging.On)
			{
				Logging.Exception(Logging.Http, this, "SendAsync", e);
			}
			HttpResponseMessage result;
			if (this.TryGetExceptionResponse(e as WebException, state.requestMessage, out result))
			{
				state.tcs.TrySetResult(result);
				return;
			}
			if (state.cancellationToken.IsCancellationRequested)
			{
				state.tcs.TrySetCanceled();
				return;
			}
			if (e is WebException || e is IOException)
			{
				state.tcs.TrySetException(new HttpRequestException(SR.net_http_client_execution_error, e));
				return;
			}
			state.tcs.TrySetException(e);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0000E904 File Offset: 0x0000CB04
		private static void OnCancel(object state)
		{
			HttpWebRequest httpWebRequest = state as HttpWebRequest;
			httpWebRequest.Abort();
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0000E91E File Offset: 0x0000CB1E
		private void SetOperationStarted()
		{
			if (!this.operationStarted)
			{
				this.operationStarted = true;
			}
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0000E933 File Offset: 0x0000CB33
		private void CheckDisposed()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0000E950 File Offset: 0x0000CB50
		internal void CheckDisposedOrStarted()
		{
			this.CheckDisposed();
			if (this.operationStarted)
			{
				throw new InvalidOperationException(SR.net_http_operation_started);
			}
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0000E96D File Offset: 0x0000CB6D
		private static bool AreEqual(string x, string y)
		{
			return string.Compare(x, y, StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0000E97A File Offset: 0x0000CB7A
		[SecuritySafeCritical]
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPrincipal)]
		private void SafeCaptureIdenity(HttpClientHandler.RequestState state)
		{
			state.identity = WindowsIdentity.GetCurrent();
		}

		// Token: 0x040000EB RID: 235
		private static readonly Action<object> onCancel = new Action<object>(HttpClientHandler.OnCancel);

		// Token: 0x040000EC RID: 236
		private readonly Action<object> startRequest;

		// Token: 0x040000ED RID: 237
		private readonly AsyncCallback getRequestStreamCallback;

		// Token: 0x040000EE RID: 238
		private readonly AsyncCallback getResponseCallback;

		// Token: 0x040000EF RID: 239
		private volatile bool operationStarted;

		// Token: 0x040000F0 RID: 240
		private volatile bool disposed;

		// Token: 0x040000F1 RID: 241
		private long maxRequestContentBufferSize;

		// Token: 0x040000F2 RID: 242
		private CookieContainer cookieContainer;

		// Token: 0x040000F3 RID: 243
		private bool useCookies;

		// Token: 0x040000F4 RID: 244
		private DecompressionMethods automaticDecompression;

		// Token: 0x040000F5 RID: 245
		private IWebProxy proxy;

		// Token: 0x040000F6 RID: 246
		private bool useProxy;

		// Token: 0x040000F7 RID: 247
		private bool preAuthenticate;

		// Token: 0x040000F8 RID: 248
		private bool useDefaultCredentials;

		// Token: 0x040000F9 RID: 249
		private ICredentials credentials;

		// Token: 0x040000FA RID: 250
		private bool allowAutoRedirect;

		// Token: 0x040000FB RID: 251
		private int maxAutomaticRedirections;

		// Token: 0x040000FC RID: 252
		private string connectionGroupName;

		// Token: 0x040000FD RID: 253
		private ClientCertificateOption clientCertOptions;

		// Token: 0x040000FE RID: 254
		private Uri lastUsedRequestUri;

		// Token: 0x0200003C RID: 60
		private class RequestState
		{
			// Token: 0x04000100 RID: 256
			internal HttpWebRequest webRequest;

			// Token: 0x04000101 RID: 257
			internal TaskCompletionSource<HttpResponseMessage> tcs;

			// Token: 0x04000102 RID: 258
			internal CancellationToken cancellationToken;

			// Token: 0x04000103 RID: 259
			internal HttpRequestMessage requestMessage;

			// Token: 0x04000104 RID: 260
			internal Stream requestStream;

			// Token: 0x04000105 RID: 261
			internal WindowsIdentity identity;
		}

		// Token: 0x0200003D RID: 61
		private class WebExceptionWrapperStream : DelegatingStream
		{
			// Token: 0x0600039B RID: 923 RVA: 0x0000E9A2 File Offset: 0x0000CBA2
			internal WebExceptionWrapperStream(Stream innerStream) : base(innerStream)
			{
			}

			// Token: 0x0600039C RID: 924 RVA: 0x0000E9AC File Offset: 0x0000CBAC
			public override int Read(byte[] buffer, int offset, int count)
			{
				int result;
				try
				{
					result = base.Read(buffer, offset, count);
				}
				catch (WebException innerException)
				{
					throw new IOException(SR.net_http_read_error, innerException);
				}
				return result;
			}

			// Token: 0x0600039D RID: 925 RVA: 0x0000E9E4 File Offset: 0x0000CBE4
			public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				IAsyncResult result;
				try
				{
					result = base.BeginRead(buffer, offset, count, callback, state);
				}
				catch (WebException innerException)
				{
					throw new IOException(SR.net_http_read_error, innerException);
				}
				return result;
			}

			// Token: 0x0600039E RID: 926 RVA: 0x0000EA20 File Offset: 0x0000CC20
			public override int EndRead(IAsyncResult asyncResult)
			{
				int result;
				try
				{
					result = base.EndRead(asyncResult);
				}
				catch (WebException innerException)
				{
					throw new IOException(SR.net_http_read_error, innerException);
				}
				return result;
			}

			// Token: 0x0600039F RID: 927 RVA: 0x0000EA58 File Offset: 0x0000CC58
			public override int ReadByte()
			{
				int result;
				try
				{
					result = base.ReadByte();
				}
				catch (WebException innerException)
				{
					throw new IOException(SR.net_http_read_error, innerException);
				}
				return result;
			}
		}
	}
}
