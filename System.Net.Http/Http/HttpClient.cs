using System;
using System.Globalization;
using System.IO;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x0200003A RID: 58
	public class HttpClient : HttpMessageInvoker
	{
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000321 RID: 801 RVA: 0x0000C8B3 File Offset: 0x0000AAB3
		private TimerThread.Queue TimerQueue
		{
			get
			{
				if (this.timerQueue == null)
				{
					this.timerQueue = TimerThread.GetOrCreateQueue((int)this.timeout.TotalMilliseconds);
				}
				return this.timerQueue;
			}
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0000C8DC File Offset: 0x0000AADC
		private static void TimeoutCallback(TimerThread.Timer timer, int timeNoticed, object context)
		{
			try
			{
				((CancellationTokenSource)context).Cancel();
			}
			catch (ObjectDisposedException)
			{
			}
			catch (AggregateException e)
			{
				if (Logging.On)
				{
					Logging.Exception(Logging.Http, context, "TimeoutCallback", e);
				}
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000323 RID: 803 RVA: 0x0000C930 File Offset: 0x0000AB30
		public HttpRequestHeaders DefaultRequestHeaders
		{
			get
			{
				if (this.defaultRequestHeaders == null)
				{
					this.defaultRequestHeaders = new HttpRequestHeaders();
				}
				return this.defaultRequestHeaders;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000324 RID: 804 RVA: 0x0000C94B File Offset: 0x0000AB4B
		// (set) Token: 0x06000325 RID: 805 RVA: 0x0000C954 File Offset: 0x0000AB54
		public Uri BaseAddress
		{
			get
			{
				return this.baseAddress;
			}
			set
			{
				HttpClient.CheckBaseAddress(value, "value");
				this.CheckDisposedOrStarted();
				if (Logging.On)
				{
					Logging.PrintInfo(Logging.Http, this, "BaseAddress: '" + this.baseAddress + "'");
				}
				this.baseAddress = value;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000326 RID: 806 RVA: 0x0000C9A0 File Offset: 0x0000ABA0
		// (set) Token: 0x06000327 RID: 807 RVA: 0x0000C9A8 File Offset: 0x0000ABA8
		public TimeSpan Timeout
		{
			get
			{
				return this.timeout;
			}
			set
			{
				if (value != HttpClient.infiniteTimeout && (value <= TimeSpan.Zero || value > HttpClient.maxTimeout))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.CheckDisposedOrStarted();
				this.timeout = value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000328 RID: 808 RVA: 0x0000C9F4 File Offset: 0x0000ABF4
		// (set) Token: 0x06000329 RID: 809 RVA: 0x0000C9FC File Offset: 0x0000ABFC
		public long MaxResponseContentBufferSize
		{
			get
			{
				return this.maxResponseContentBufferSize;
			}
			set
			{
				if (value <= 0L)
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
				this.maxResponseContentBufferSize = value;
			}
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0000CA65 File Offset: 0x0000AC65
		public HttpClient() : this(new HttpClientHandler())
		{
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0000CA72 File Offset: 0x0000AC72
		public HttpClient(HttpMessageHandler handler) : this(handler, true)
		{
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0000CA7C File Offset: 0x0000AC7C
		public HttpClient(HttpMessageHandler handler, bool disposeHandler) : base(handler, disposeHandler)
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Http, this, ".ctor", handler);
			}
			this.timeout = HttpClient.defaultTimeout;
			this.maxResponseContentBufferSize = 2147483647L;
			this.pendingRequestsCts = new CancellationTokenSource();
			if (Logging.On)
			{
				Logging.Exit(Logging.Http, this, ".ctor", null);
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0000CAE3 File Offset: 0x0000ACE3
		public Task<string> GetStringAsync(string requestUri)
		{
			return this.GetStringAsync(this.CreateUri(requestUri));
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0000CAFA File Offset: 0x0000ACFA
		public Task<string> GetStringAsync(Uri requestUri)
		{
			return this.GetContentAsync<string>(requestUri, HttpCompletionOption.ResponseContentRead, string.Empty, (HttpContent content) => content.ReadAsStringAsync());
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0000CB26 File Offset: 0x0000AD26
		public Task<byte[]> GetByteArrayAsync(string requestUri)
		{
			return this.GetByteArrayAsync(this.CreateUri(requestUri));
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0000CB3D File Offset: 0x0000AD3D
		public Task<byte[]> GetByteArrayAsync(Uri requestUri)
		{
			return this.GetContentAsync<byte[]>(requestUri, HttpCompletionOption.ResponseContentRead, HttpUtilities.EmptyByteArray, (HttpContent content) => content.ReadAsByteArrayAsync());
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0000CB69 File Offset: 0x0000AD69
		public Task<Stream> GetStreamAsync(string requestUri)
		{
			return this.GetStreamAsync(this.CreateUri(requestUri));
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0000CB80 File Offset: 0x0000AD80
		public Task<Stream> GetStreamAsync(Uri requestUri)
		{
			return this.GetContentAsync<Stream>(requestUri, HttpCompletionOption.ResponseHeadersRead, Stream.Null, (HttpContent content) => content.ReadAsStreamAsync());
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000CC64 File Offset: 0x0000AE64
		private Task<T> GetContentAsync<T>(Uri requestUri, HttpCompletionOption completionOption, T defaultValue, Func<HttpContent, Task<T>> readAs)
		{
			TaskCompletionSource<T> tcs = new TaskCompletionSource<T>();
			this.GetAsync(requestUri, completionOption).ContinueWithStandard(delegate(Task<HttpResponseMessage> requestTask)
			{
				if (HttpClient.HandleRequestFaultsAndCancelation<T>(requestTask, tcs))
				{
					return;
				}
				HttpResponseMessage result = requestTask.Result;
				if (result.Content == null)
				{
					tcs.TrySetResult(defaultValue);
					return;
				}
				try
				{
					readAs(result.Content).ContinueWithStandard(delegate(Task<T> contentTask)
					{
						if (!HttpUtilities.HandleFaultsAndCancelation<T>(contentTask, tcs))
						{
							tcs.TrySetResult(contentTask.Result);
						}
					});
				}
				catch (Exception exception)
				{
					tcs.TrySetException(exception);
				}
			});
			return tcs.Task;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000CCBD File Offset: 0x0000AEBD
		public Task<HttpResponseMessage> GetAsync(string requestUri)
		{
			return this.GetAsync(this.CreateUri(requestUri));
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000CCCC File Offset: 0x0000AECC
		public Task<HttpResponseMessage> GetAsync(Uri requestUri)
		{
			return this.GetAsync(requestUri, HttpCompletionOption.ResponseContentRead);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000CCD6 File Offset: 0x0000AED6
		public Task<HttpResponseMessage> GetAsync(string requestUri, HttpCompletionOption completionOption)
		{
			return this.GetAsync(this.CreateUri(requestUri), completionOption);
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000CCE6 File Offset: 0x0000AEE6
		public Task<HttpResponseMessage> GetAsync(Uri requestUri, HttpCompletionOption completionOption)
		{
			return this.GetAsync(requestUri, completionOption, CancellationToken.None);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000CCF5 File Offset: 0x0000AEF5
		public Task<HttpResponseMessage> GetAsync(string requestUri, CancellationToken cancellationToken)
		{
			return this.GetAsync(this.CreateUri(requestUri), cancellationToken);
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000CD05 File Offset: 0x0000AF05
		public Task<HttpResponseMessage> GetAsync(Uri requestUri, CancellationToken cancellationToken)
		{
			return this.GetAsync(requestUri, HttpCompletionOption.ResponseContentRead, cancellationToken);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000CD10 File Offset: 0x0000AF10
		public Task<HttpResponseMessage> GetAsync(string requestUri, HttpCompletionOption completionOption, CancellationToken cancellationToken)
		{
			return this.GetAsync(this.CreateUri(requestUri), completionOption, cancellationToken);
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000CD21 File Offset: 0x0000AF21
		public Task<HttpResponseMessage> GetAsync(Uri requestUri, HttpCompletionOption completionOption, CancellationToken cancellationToken)
		{
			return this.SendAsync(new HttpRequestMessage(HttpMethod.Get, requestUri), completionOption, cancellationToken);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000CD36 File Offset: 0x0000AF36
		public Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content)
		{
			return this.PostAsync(this.CreateUri(requestUri), content);
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000CD46 File Offset: 0x0000AF46
		public Task<HttpResponseMessage> PostAsync(Uri requestUri, HttpContent content)
		{
			return this.PostAsync(requestUri, content, CancellationToken.None);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000CD55 File Offset: 0x0000AF55
		public Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content, CancellationToken cancellationToken)
		{
			return this.PostAsync(this.CreateUri(requestUri), content, cancellationToken);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000CD68 File Offset: 0x0000AF68
		public Task<HttpResponseMessage> PostAsync(Uri requestUri, HttpContent content, CancellationToken cancellationToken)
		{
			return this.SendAsync(new HttpRequestMessage(HttpMethod.Post, requestUri)
			{
				Content = content
			}, cancellationToken);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000CD90 File Offset: 0x0000AF90
		public Task<HttpResponseMessage> PutAsync(string requestUri, HttpContent content)
		{
			return this.PutAsync(this.CreateUri(requestUri), content);
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000CDA0 File Offset: 0x0000AFA0
		public Task<HttpResponseMessage> PutAsync(Uri requestUri, HttpContent content)
		{
			return this.PutAsync(requestUri, content, CancellationToken.None);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000CDAF File Offset: 0x0000AFAF
		public Task<HttpResponseMessage> PutAsync(string requestUri, HttpContent content, CancellationToken cancellationToken)
		{
			return this.PutAsync(this.CreateUri(requestUri), content, cancellationToken);
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000CDC0 File Offset: 0x0000AFC0
		public Task<HttpResponseMessage> PutAsync(Uri requestUri, HttpContent content, CancellationToken cancellationToken)
		{
			return this.SendAsync(new HttpRequestMessage(HttpMethod.Put, requestUri)
			{
				Content = content
			}, cancellationToken);
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000CDE8 File Offset: 0x0000AFE8
		public Task<HttpResponseMessage> DeleteAsync(string requestUri)
		{
			return this.DeleteAsync(this.CreateUri(requestUri));
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000CDF7 File Offset: 0x0000AFF7
		public Task<HttpResponseMessage> DeleteAsync(Uri requestUri)
		{
			return this.DeleteAsync(requestUri, CancellationToken.None);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000CE05 File Offset: 0x0000B005
		public Task<HttpResponseMessage> DeleteAsync(string requestUri, CancellationToken cancellationToken)
		{
			return this.DeleteAsync(this.CreateUri(requestUri), cancellationToken);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0000CE15 File Offset: 0x0000B015
		public Task<HttpResponseMessage> DeleteAsync(Uri requestUri, CancellationToken cancellationToken)
		{
			return this.SendAsync(new HttpRequestMessage(HttpMethod.Delete, requestUri), cancellationToken);
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0000CE29 File Offset: 0x0000B029
		public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request)
		{
			return this.SendAsync(request, HttpCompletionOption.ResponseContentRead, CancellationToken.None);
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0000CE38 File Offset: 0x0000B038
		public override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			return this.SendAsync(request, HttpCompletionOption.ResponseContentRead, cancellationToken);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000CE43 File Offset: 0x0000B043
		public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, HttpCompletionOption completionOption)
		{
			return this.SendAsync(request, completionOption, CancellationToken.None);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0000CFC8 File Offset: 0x0000B1C8
		public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationToken cancellationToken)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			this.CheckDisposed();
			HttpClient.CheckRequestMessage(request);
			this.SetOperationStarted();
			this.PrepareRequestMessage(request);
			CancellationTokenSource linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, this.pendingRequestsCts.Token);
			TimerThread.Timer timeoutTimer = this.SetTimeout(linkedCts);
			TaskCompletionSource<HttpResponseMessage> tcs = new TaskCompletionSource<HttpResponseMessage>();
			try
			{
				base.SendAsync(request, linkedCts.Token).ContinueWithStandard(delegate(Task<HttpResponseMessage> task)
				{
					try
					{
						this.DisposeRequestContent(request);
						if (task.IsFaulted)
						{
							this.SetTaskFaulted(request, linkedCts, tcs, task.Exception.GetBaseException(), timeoutTimer);
						}
						else if (task.IsCanceled)
						{
							this.SetTaskCanceled(request, linkedCts, tcs, timeoutTimer);
						}
						else
						{
							HttpResponseMessage result = task.Result;
							if (result == null)
							{
								this.SetTaskFaulted(request, linkedCts, tcs, new InvalidOperationException(SR.net_http_handler_noresponse), timeoutTimer);
							}
							else if (result.Content == null || completionOption == HttpCompletionOption.ResponseHeadersRead)
							{
								this.SetTaskCompleted(request, linkedCts, tcs, result, timeoutTimer);
							}
							else
							{
								this.StartContentBuffering(request, linkedCts, tcs, result, timeoutTimer);
							}
						}
					}
					catch (Exception ex)
					{
						if (Logging.On)
						{
							Logging.Exception(Logging.Http, this, "SendAsync", ex);
						}
						tcs.TrySetException(ex);
					}
				});
			}
			catch
			{
				HttpClient.DisposeTimer(timeoutTimer);
				throw;
			}
			return tcs.Task;
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0000D0B8 File Offset: 0x0000B2B8
		public void CancelPendingRequests()
		{
			this.CheckDisposed();
			if (Logging.On)
			{
				Logging.Enter(Logging.Http, this, "CancelPendingRequests", "");
			}
			CancellationTokenSource cancellationTokenSource = Interlocked.Exchange<CancellationTokenSource>(ref this.pendingRequestsCts, new CancellationTokenSource());
			cancellationTokenSource.Cancel();
			cancellationTokenSource.Dispose();
			if (Logging.On)
			{
				Logging.Exit(Logging.Http, this, "CancelPendingRequests", "");
			}
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0000D120 File Offset: 0x0000B320
		protected override void Dispose(bool disposing)
		{
			if (disposing && !this.disposed)
			{
				this.disposed = true;
				this.pendingRequestsCts.Cancel();
				this.pendingRequestsCts.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000D158 File Offset: 0x0000B358
		private void DisposeRequestContent(HttpRequestMessage request)
		{
			HttpContent content = request.Content;
			if (content != null)
			{
				content.Dispose();
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000D2CC File Offset: 0x0000B4CC
		private void StartContentBuffering(HttpRequestMessage request, CancellationTokenSource cancellationTokenSource, TaskCompletionSource<HttpResponseMessage> tcs, HttpResponseMessage response, TimerThread.Timer timeoutTimer)
		{
			response.Content.LoadIntoBufferAsync(this.maxResponseContentBufferSize).ContinueWithStandard(delegate(Task contentTask)
			{
				try
				{
					bool isCancellationRequested = cancellationTokenSource.Token.IsCancellationRequested;
					if (contentTask.IsFaulted)
					{
						response.Dispose();
						if (isCancellationRequested && contentTask.Exception.GetBaseException() is HttpRequestException)
						{
							this.SetTaskCanceled(request, cancellationTokenSource, tcs, timeoutTimer);
						}
						else
						{
							this.SetTaskFaulted(request, cancellationTokenSource, tcs, contentTask.Exception.GetBaseException(), timeoutTimer);
						}
					}
					else if (contentTask.IsCanceled)
					{
						response.Dispose();
						this.SetTaskCanceled(request, cancellationTokenSource, tcs, timeoutTimer);
					}
					else
					{
						this.SetTaskCompleted(request, cancellationTokenSource, tcs, response, timeoutTimer);
					}
				}
				catch (Exception ex)
				{
					response.Dispose();
					tcs.TrySetException(ex);
					if (Logging.On)
					{
						Logging.Exception(Logging.Http, this, "SendAsync", ex);
					}
				}
			});
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0000D333 File Offset: 0x0000B533
		private void SetOperationStarted()
		{
			if (!this.operationStarted)
			{
				this.operationStarted = true;
			}
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0000D348 File Offset: 0x0000B548
		private void CheckDisposedOrStarted()
		{
			this.CheckDisposed();
			if (this.operationStarted)
			{
				throw new InvalidOperationException(SR.net_http_operation_started);
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0000D365 File Offset: 0x0000B565
		private void CheckDisposed()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000D382 File Offset: 0x0000B582
		private static void CheckRequestMessage(HttpRequestMessage request)
		{
			if (!request.MarkAsSent())
			{
				throw new InvalidOperationException(SR.net_http_client_request_already_sent);
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000D398 File Offset: 0x0000B598
		private void PrepareRequestMessage(HttpRequestMessage request)
		{
			Uri uri = null;
			if (request.RequestUri == null && this.baseAddress == null)
			{
				throw new InvalidOperationException(SR.net_http_client_invalid_requesturi);
			}
			if (request.RequestUri == null)
			{
				uri = this.baseAddress;
			}
			else if (!request.RequestUri.IsAbsoluteUri)
			{
				if (this.baseAddress == null)
				{
					throw new InvalidOperationException(SR.net_http_client_invalid_requesturi);
				}
				uri = new Uri(this.baseAddress, request.RequestUri);
			}
			if (uri != null)
			{
				request.RequestUri = uri;
			}
			if (this.defaultRequestHeaders != null)
			{
				request.Headers.AddHeaders(this.defaultRequestHeaders);
			}
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000D446 File Offset: 0x0000B646
		private static void CheckBaseAddress(Uri baseAddress, string parameterName)
		{
			if (baseAddress == null)
			{
				return;
			}
			if (!baseAddress.IsAbsoluteUri)
			{
				throw new ArgumentException(SR.net_http_client_absolute_baseaddress_required, parameterName);
			}
			if (!HttpUtilities.IsHttpUri(baseAddress))
			{
				throw new ArgumentException(SR.net_http_client_http_baseaddress_required, parameterName);
			}
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000D47A File Offset: 0x0000B67A
		private void SetTaskFaulted(HttpRequestMessage request, CancellationTokenSource cancellationTokenSource, TaskCompletionSource<HttpResponseMessage> tcs, Exception e, TimerThread.Timer timeoutTimer)
		{
			this.LogSendError(request, cancellationTokenSource, "SendAsync", e);
			tcs.TrySetException(e);
			HttpClient.DisposeCancellationTokenAndTimer(cancellationTokenSource, timeoutTimer);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0000D49C File Offset: 0x0000B69C
		private void SetTaskCanceled(HttpRequestMessage request, CancellationTokenSource cancellationTokenSource, TaskCompletionSource<HttpResponseMessage> tcs, TimerThread.Timer timeoutTimer)
		{
			this.LogSendError(request, cancellationTokenSource, "SendAsync", null);
			tcs.TrySetCanceled();
			HttpClient.DisposeCancellationTokenAndTimer(cancellationTokenSource, timeoutTimer);
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0000D4BC File Offset: 0x0000B6BC
		private void SetTaskCompleted(HttpRequestMessage request, CancellationTokenSource cancellationTokenSource, TaskCompletionSource<HttpResponseMessage> tcs, HttpResponseMessage response, TimerThread.Timer timeoutTimer)
		{
			if (Logging.On)
			{
				Logging.PrintInfo(Logging.Http, this, string.Format(CultureInfo.InvariantCulture, SR.net_http_client_send_completed, new object[]
				{
					Logging.GetObjectLogHash(request),
					Logging.GetObjectLogHash(response),
					response
				}));
			}
			tcs.TrySetResult(response);
			HttpClient.DisposeCancellationTokenAndTimer(cancellationTokenSource, timeoutTimer);
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0000D51C File Offset: 0x0000B71C
		private static void DisposeCancellationTokenAndTimer(CancellationTokenSource cancellationTokenSource, TimerThread.Timer timeoutTimer)
		{
			try
			{
				cancellationTokenSource.Dispose();
			}
			catch (ObjectDisposedException)
			{
			}
			finally
			{
				HttpClient.DisposeTimer(timeoutTimer);
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0000D55C File Offset: 0x0000B75C
		private static void DisposeTimer(TimerThread.Timer timeoutTimer)
		{
			if (timeoutTimer != null)
			{
				timeoutTimer.Dispose();
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0000D568 File Offset: 0x0000B768
		private TimerThread.Timer SetTimeout(CancellationTokenSource cancellationTokenSource)
		{
			TimerThread.Timer result = null;
			if (this.timeout != HttpClient.infiniteTimeout)
			{
				result = this.TimerQueue.CreateTimer(HttpClient.timeoutCallback, cancellationTokenSource);
			}
			return result;
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0000D59C File Offset: 0x0000B79C
		private void LogSendError(HttpRequestMessage request, CancellationTokenSource cancellationTokenSource, string method, Exception e)
		{
			if (cancellationTokenSource.IsCancellationRequested)
			{
				if (Logging.On)
				{
					Logging.PrintError(Logging.Http, this, method, string.Format(CultureInfo.InvariantCulture, SR.net_http_client_send_canceled, new object[]
					{
						Logging.GetObjectLogHash(request)
					}));
					return;
				}
			}
			else if (Logging.On)
			{
				Logging.PrintError(Logging.Http, this, method, string.Format(CultureInfo.InvariantCulture, SR.net_http_client_send_error, new object[]
				{
					Logging.GetObjectLogHash(request),
					e
				}));
			}
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0000D61D File Offset: 0x0000B81D
		private Uri CreateUri(string uri)
		{
			if (string.IsNullOrEmpty(uri))
			{
				return null;
			}
			return new Uri(uri, UriKind.RelativeOrAbsolute);
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0000D630 File Offset: 0x0000B830
		private static bool HandleRequestFaultsAndCancelation<T>(Task<HttpResponseMessage> task, TaskCompletionSource<T> tcs)
		{
			if (HttpUtilities.HandleFaultsAndCancelation<T>(task, tcs))
			{
				return true;
			}
			HttpResponseMessage result = task.Result;
			if (!result.IsSuccessStatusCode)
			{
				if (result.Content != null)
				{
					result.Content.Dispose();
				}
				tcs.TrySetException(new HttpRequestException(string.Format(CultureInfo.InvariantCulture, SR.net_http_message_not_success_statuscode, new object[]
				{
					(int)result.StatusCode,
					result.ReasonPhrase
				})));
				return true;
			}
			return false;
		}

		// Token: 0x040000DB RID: 219
		private const HttpCompletionOption defaultCompletionOption = HttpCompletionOption.ResponseContentRead;

		// Token: 0x040000DC RID: 220
		private static readonly TimeSpan defaultTimeout = TimeSpan.FromSeconds(100.0);

		// Token: 0x040000DD RID: 221
		private static readonly TimeSpan maxTimeout = TimeSpan.FromMilliseconds(2147483647.0);

		// Token: 0x040000DE RID: 222
		private static readonly TimeSpan infiniteTimeout = TimeSpan.FromMilliseconds(-1.0);

		// Token: 0x040000DF RID: 223
		private volatile bool operationStarted;

		// Token: 0x040000E0 RID: 224
		private volatile bool disposed;

		// Token: 0x040000E1 RID: 225
		private CancellationTokenSource pendingRequestsCts;

		// Token: 0x040000E2 RID: 226
		private HttpRequestHeaders defaultRequestHeaders;

		// Token: 0x040000E3 RID: 227
		private Uri baseAddress;

		// Token: 0x040000E4 RID: 228
		private TimeSpan timeout;

		// Token: 0x040000E5 RID: 229
		private long maxResponseContentBufferSize;

		// Token: 0x040000E6 RID: 230
		private TimerThread.Queue timerQueue;

		// Token: 0x040000E7 RID: 231
		private static readonly TimerThread.Callback timeoutCallback = new TimerThread.Callback(HttpClient.TimeoutCallback);
	}
}
