using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.WebSockets
{
	// Token: 0x02000238 RID: 568
	internal class WebSocketHttpListenerDuplexStream : Stream, WebSocketBase.IWebSocketStream
	{
		// Token: 0x06001552 RID: 5458 RVA: 0x0006F063 File Offset: 0x0006D263
		public WebSocketHttpListenerDuplexStream(HttpRequestStream inputStream, HttpResponseStream outputStream, HttpListenerContext context)
		{
			this.m_InputStream = inputStream;
			this.m_OutputStream = outputStream;
			this.m_Context = context;
			if (WebSocketBase.LoggingEnabled)
			{
				Logging.Associate(Logging.WebSockets, inputStream, this);
				Logging.Associate(Logging.WebSockets, outputStream, this);
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06001553 RID: 5459 RVA: 0x0006F09F File Offset: 0x0006D29F
		public override bool CanRead
		{
			get
			{
				return this.m_InputStream.CanRead;
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06001554 RID: 5460 RVA: 0x0006F0AC File Offset: 0x0006D2AC
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06001555 RID: 5461 RVA: 0x0006F0AF File Offset: 0x0006D2AF
		public override bool CanTimeout
		{
			get
			{
				return this.m_InputStream.CanTimeout && this.m_OutputStream.CanTimeout;
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001556 RID: 5462 RVA: 0x0006F0CB File Offset: 0x0006D2CB
		public override bool CanWrite
		{
			get
			{
				return this.m_OutputStream.CanWrite;
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001557 RID: 5463 RVA: 0x0006F0D8 File Offset: 0x0006D2D8
		public override long Length
		{
			get
			{
				throw new NotSupportedException(SR.GetString("net_noseek"));
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001558 RID: 5464 RVA: 0x0006F0E9 File Offset: 0x0006D2E9
		// (set) Token: 0x06001559 RID: 5465 RVA: 0x0006F0FA File Offset: 0x0006D2FA
		public override long Position
		{
			get
			{
				throw new NotSupportedException(SR.GetString("net_noseek"));
			}
			set
			{
				throw new NotSupportedException(SR.GetString("net_noseek"));
			}
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x0006F10B File Offset: 0x0006D30B
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this.m_InputStream.Read(buffer, offset, count);
		}

		// Token: 0x0600155B RID: 5467 RVA: 0x0006F11B File Offset: 0x0006D31B
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			WebSocketHelpers.ValidateBuffer(buffer, offset, count);
			return this.ReadAsyncCore(buffer, offset, count, cancellationToken);
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x0006F130 File Offset: 0x0006D330
		private async Task<int> ReadAsyncCore(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			if (WebSocketBase.LoggingEnabled)
			{
				Logging.Enter(Logging.WebSockets, this, "ReadAsyncCore", WebSocketHelpers.GetTraceMsgForParameters(offset, count, cancellationToken));
			}
			CancellationTokenRegistration cancellationTokenRegistration = default(CancellationTokenRegistration);
			int bytesRead = 0;
			try
			{
				if (cancellationToken.CanBeCanceled)
				{
					cancellationTokenRegistration = cancellationToken.Register(WebSocketHttpListenerDuplexStream.s_OnCancel, this, false);
				}
				if (!this.m_InOpaqueMode)
				{
					int num = await this.m_InputStream.ReadAsync(buffer, offset, count, cancellationToken).SuppressContextFlow<int>();
					bytesRead = num;
				}
				else
				{
					this.m_ReadTaskCompletionSource = new TaskCompletionSource<int>();
					this.m_ReadEventArgs.SetBuffer(buffer, offset, count);
					if (!this.ReadAsyncFast(this.m_ReadEventArgs))
					{
						if (this.m_ReadEventArgs.Exception != null)
						{
							throw this.m_ReadEventArgs.Exception;
						}
						bytesRead = this.m_ReadEventArgs.BytesTransferred;
					}
					else
					{
						bytesRead = await this.m_ReadTaskCompletionSource.Task.SuppressContextFlow<int>();
					}
				}
			}
			catch (Exception arg)
			{
				if (WebSocketHttpListenerDuplexStream.s_CanHandleException(arg))
				{
					cancellationToken.ThrowIfCancellationRequested();
				}
				throw;
			}
			finally
			{
				cancellationTokenRegistration.Dispose();
				if (WebSocketBase.LoggingEnabled)
				{
					Logging.Exit(Logging.WebSockets, this, "ReadAsyncCore", bytesRead);
				}
			}
			return bytesRead;
		}

		// Token: 0x0600155D RID: 5469 RVA: 0x0006F198 File Offset: 0x0006D398
		private unsafe bool ReadAsyncFast(WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs eventArgs)
		{
			if (WebSocketBase.LoggingEnabled)
			{
				Logging.Enter(Logging.WebSockets, this, "ReadAsyncFast", string.Empty);
			}
			eventArgs.StartOperationCommon(this);
			eventArgs.StartOperationReceive();
			bool flag = false;
			try
			{
				if (eventArgs.Count == 0 || this.m_InputStream.Closed)
				{
					eventArgs.FinishOperationSuccess(0, true);
					return false;
				}
				uint num = 0U;
				int num2 = eventArgs.Offset;
				int num3 = eventArgs.Count;
				if (this.m_InputStream.BufferedDataChunksAvailable)
				{
					num = this.m_InputStream.GetChunks(eventArgs.Buffer, eventArgs.Offset, eventArgs.Count);
					if (this.m_InputStream.BufferedDataChunksAvailable && (ulong)num == (ulong)((long)eventArgs.Count))
					{
						eventArgs.FinishOperationSuccess(eventArgs.Count, true);
						return false;
					}
				}
				if (num != 0U)
				{
					num2 += (int)num;
					num3 -= (int)num;
					if (num3 > 131072)
					{
						num3 = 131072;
					}
					eventArgs.SetBuffer(eventArgs.Buffer, num2, num3);
				}
				else if (num3 > 131072)
				{
					num3 = 131072;
					eventArgs.SetBuffer(eventArgs.Buffer, num2, num3);
				}
				this.m_InputStream.InternalHttpContext.EnsureBoundHandle();
				uint flags = 0U;
				uint bytesTransferred = 0U;
				uint num4 = UnsafeNclNativeMethods.HttpApi.HttpReceiveRequestEntityBody2(this.m_InputStream.InternalHttpContext.RequestQueueHandle, this.m_InputStream.InternalHttpContext.RequestId, flags, (void*)this.m_WebSocket.InternalBuffer.ToIntPtr(eventArgs.Offset), (uint)eventArgs.Count, out bytesTransferred, eventArgs.NativeOverlapped);
				if (num4 != 0U && num4 != 997U && num4 != 38U)
				{
					throw new HttpListenerException((int)num4);
				}
				if (num4 == 0U && HttpListener.SkipIOCPCallbackOnSuccess)
				{
					eventArgs.FinishOperationSuccess((int)bytesTransferred, true);
					flag = false;
				}
				else if (num4 == 38U)
				{
					eventArgs.FinishOperationSuccess(0, true);
					flag = false;
				}
				else
				{
					flag = true;
				}
			}
			catch (Exception exception)
			{
				this.m_ReadEventArgs.FinishOperationFailure(exception, true);
				this.m_OutputStream.SetClosedFlag();
				this.m_OutputStream.InternalHttpContext.Abort();
				throw;
			}
			finally
			{
				if (WebSocketBase.LoggingEnabled)
				{
					Logging.Exit(Logging.WebSockets, this, "ReadAsyncFast", flag);
				}
			}
			return flag;
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x0006F3DC File Offset: 0x0006D5DC
		public override int ReadByte()
		{
			return this.m_InputStream.ReadByte();
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x0600155F RID: 5471 RVA: 0x0006F3E9 File Offset: 0x0006D5E9
		public bool SupportsMultipleWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x0006F3EC File Offset: 0x0006D5EC
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.m_InputStream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x0006F400 File Offset: 0x0006D600
		public override int EndRead(IAsyncResult asyncResult)
		{
			return this.m_InputStream.EndRead(asyncResult);
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x0006F410 File Offset: 0x0006D610
		public Task MultipleWriteAsync(IList<ArraySegment<byte>> sendBuffers, CancellationToken cancellationToken)
		{
			if (sendBuffers.Count == 1)
			{
				ArraySegment<byte> arraySegment = sendBuffers[0];
				return this.WriteAsync(arraySegment.Array, arraySegment.Offset, arraySegment.Count, cancellationToken);
			}
			return this.MultipleWriteAsyncCore(sendBuffers, cancellationToken);
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x0006F454 File Offset: 0x0006D654
		private async Task MultipleWriteAsyncCore(IList<ArraySegment<byte>> sendBuffers, CancellationToken cancellationToken)
		{
			if (WebSocketBase.LoggingEnabled)
			{
				Logging.Enter(Logging.WebSockets, this, "MultipleWriteAsyncCore", string.Empty);
			}
			CancellationTokenRegistration cancellationTokenRegistration = default(CancellationTokenRegistration);
			try
			{
				if (cancellationToken.CanBeCanceled)
				{
					cancellationTokenRegistration = cancellationToken.Register(WebSocketHttpListenerDuplexStream.s_OnCancel, this, false);
				}
				this.m_WriteTaskCompletionSource = new TaskCompletionSource<object>();
				this.m_WriteEventArgs.SetBuffer(null, 0, 0);
				this.m_WriteEventArgs.BufferList = sendBuffers;
				if (this.WriteAsyncFast(this.m_WriteEventArgs))
				{
					await this.m_WriteTaskCompletionSource.Task.SuppressContextFlow<object>();
				}
			}
			catch (Exception arg)
			{
				if (WebSocketHttpListenerDuplexStream.s_CanHandleException(arg))
				{
					cancellationToken.ThrowIfCancellationRequested();
				}
				throw;
			}
			finally
			{
				cancellationTokenRegistration.Dispose();
				if (WebSocketBase.LoggingEnabled)
				{
					Logging.Exit(Logging.WebSockets, this, "MultipleWriteAsyncCore", string.Empty);
				}
			}
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x0006F4A9 File Offset: 0x0006D6A9
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.m_OutputStream.Write(buffer, offset, count);
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x0006F4B9 File Offset: 0x0006D6B9
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			WebSocketHelpers.ValidateBuffer(buffer, offset, count);
			return this.WriteAsyncCore(buffer, offset, count, cancellationToken);
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x0006F4D0 File Offset: 0x0006D6D0
		private async Task WriteAsyncCore(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			if (WebSocketBase.LoggingEnabled)
			{
				Logging.Enter(Logging.WebSockets, this, "WriteAsyncCore", WebSocketHelpers.GetTraceMsgForParameters(offset, count, cancellationToken));
			}
			CancellationTokenRegistration cancellationTokenRegistration = default(CancellationTokenRegistration);
			try
			{
				if (cancellationToken.CanBeCanceled)
				{
					cancellationTokenRegistration = cancellationToken.Register(WebSocketHttpListenerDuplexStream.s_OnCancel, this, false);
				}
				if (!this.m_InOpaqueMode)
				{
					await this.m_OutputStream.WriteAsync(buffer, offset, count, cancellationToken).SuppressContextFlow();
				}
				else
				{
					this.m_WriteTaskCompletionSource = new TaskCompletionSource<object>();
					this.m_WriteEventArgs.BufferList = null;
					this.m_WriteEventArgs.SetBuffer(buffer, offset, count);
					if (this.WriteAsyncFast(this.m_WriteEventArgs))
					{
						await this.m_WriteTaskCompletionSource.Task.SuppressContextFlow<object>();
					}
				}
			}
			catch (Exception arg)
			{
				if (WebSocketHttpListenerDuplexStream.s_CanHandleException(arg))
				{
					cancellationToken.ThrowIfCancellationRequested();
				}
				throw;
			}
			finally
			{
				cancellationTokenRegistration.Dispose();
				if (WebSocketBase.LoggingEnabled)
				{
					Logging.Exit(Logging.WebSockets, this, "WriteAsyncCore", string.Empty);
				}
			}
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x0006F538 File Offset: 0x0006D738
		private bool WriteAsyncFast(WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs eventArgs)
		{
			if (WebSocketBase.LoggingEnabled)
			{
				Logging.Enter(Logging.WebSockets, this, "WriteAsyncFast", string.Empty);
			}
			UnsafeNclNativeMethods.HttpApi.HTTP_FLAGS http_FLAGS = UnsafeNclNativeMethods.HttpApi.HTTP_FLAGS.NONE;
			eventArgs.StartOperationCommon(this);
			eventArgs.StartOperationSend();
			bool flag = false;
			try
			{
				if (this.m_OutputStream.Closed || (eventArgs.Buffer != null && eventArgs.Count == 0))
				{
					eventArgs.FinishOperationSuccess(eventArgs.Count, true);
					return false;
				}
				if (eventArgs.ShouldCloseOutput)
				{
					http_FLAGS |= UnsafeNclNativeMethods.HttpApi.HTTP_FLAGS.HTTP_RECEIVE_REQUEST_FLAG_COPY_BODY;
				}
				else
				{
					http_FLAGS |= UnsafeNclNativeMethods.HttpApi.HTTP_FLAGS.HTTP_SEND_RESPONSE_FLAG_MORE_DATA;
					http_FLAGS |= UnsafeNclNativeMethods.HttpApi.HTTP_FLAGS.HTTP_SEND_RESPONSE_FLAG_BUFFER_DATA;
				}
				this.m_OutputStream.InternalHttpContext.EnsureBoundHandle();
				uint bytesTransferred;
				uint num = UnsafeNclNativeMethods.HttpApi.HttpSendResponseEntityBody2(this.m_OutputStream.InternalHttpContext.RequestQueueHandle, this.m_OutputStream.InternalHttpContext.RequestId, (uint)http_FLAGS, eventArgs.EntityChunkCount, eventArgs.EntityChunks, out bytesTransferred, SafeLocalFree.Zero, 0U, eventArgs.NativeOverlapped, IntPtr.Zero);
				if (num != 0U && num != 997U)
				{
					throw new HttpListenerException((int)num);
				}
				if (num == 0U && HttpListener.SkipIOCPCallbackOnSuccess)
				{
					eventArgs.FinishOperationSuccess((int)bytesTransferred, true);
					flag = false;
				}
				else
				{
					flag = true;
				}
			}
			catch (Exception exception)
			{
				this.m_WriteEventArgs.FinishOperationFailure(exception, true);
				this.m_OutputStream.SetClosedFlag();
				this.m_OutputStream.InternalHttpContext.Abort();
				throw;
			}
			finally
			{
				if (WebSocketBase.LoggingEnabled)
				{
					Logging.Exit(Logging.WebSockets, this, "WriteAsyncFast", flag);
				}
			}
			return flag;
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x0006F6A8 File Offset: 0x0006D8A8
		public override void WriteByte(byte value)
		{
			this.m_OutputStream.WriteByte(value);
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x0006F6B6 File Offset: 0x0006D8B6
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.m_OutputStream.BeginWrite(buffer, offset, count, callback, state);
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x0006F6CA File Offset: 0x0006D8CA
		public override void EndWrite(IAsyncResult asyncResult)
		{
			this.m_OutputStream.EndWrite(asyncResult);
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x0006F6D8 File Offset: 0x0006D8D8
		public override void Flush()
		{
			this.m_OutputStream.Flush();
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x0006F6E5 File Offset: 0x0006D8E5
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return this.m_OutputStream.FlushAsync(cancellationToken);
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x0006F6F3 File Offset: 0x0006D8F3
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x0006F704 File Offset: 0x0006D904
		public override void SetLength(long value)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x0006F718 File Offset: 0x0006D918
		public async Task CloseNetworkConnectionAsync(CancellationToken cancellationToken)
		{
			await Task.Yield();
			if (WebSocketBase.LoggingEnabled)
			{
				Logging.Enter(Logging.WebSockets, this, "CloseNetworkConnectionAsync", string.Empty);
			}
			CancellationTokenRegistration cancellationTokenRegistration = default(CancellationTokenRegistration);
			try
			{
				if (cancellationToken.CanBeCanceled)
				{
					cancellationTokenRegistration = cancellationToken.Register(WebSocketHttpListenerDuplexStream.s_OnCancel, this, false);
				}
				this.m_WriteTaskCompletionSource = new TaskCompletionSource<object>();
				this.m_WriteEventArgs.SetShouldCloseOutput();
				if (this.WriteAsyncFast(this.m_WriteEventArgs))
				{
					await this.m_WriteTaskCompletionSource.Task.SuppressContextFlow<object>();
				}
			}
			catch (Exception arg)
			{
				if (!WebSocketHttpListenerDuplexStream.s_CanHandleException(arg))
				{
					throw;
				}
				cancellationToken.ThrowIfCancellationRequested();
			}
			finally
			{
				cancellationTokenRegistration.Dispose();
				if (WebSocketBase.LoggingEnabled)
				{
					Logging.Exit(Logging.WebSockets, this, "CloseNetworkConnectionAsync", string.Empty);
				}
			}
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x0006F768 File Offset: 0x0006D968
		protected override void Dispose(bool disposing)
		{
			if (disposing && Interlocked.Exchange(ref this.m_CleanedUp, 1) == 0)
			{
				if (this.m_ReadTaskCompletionSource != null)
				{
					this.m_ReadTaskCompletionSource.TrySetCanceled();
				}
				if (this.m_WriteTaskCompletionSource != null)
				{
					this.m_WriteTaskCompletionSource.TrySetCanceled();
				}
				if (this.m_ReadEventArgs != null)
				{
					this.m_ReadEventArgs.Dispose();
				}
				if (this.m_WriteEventArgs != null)
				{
					this.m_WriteEventArgs.Dispose();
				}
				try
				{
					this.m_InputStream.Close();
				}
				finally
				{
					this.m_OutputStream.Close();
				}
			}
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x0006F800 File Offset: 0x0006DA00
		public void Abort()
		{
			WebSocketHttpListenerDuplexStream.OnCancel(this);
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x0006F808 File Offset: 0x0006DA08
		private static bool CanHandleException(Exception error)
		{
			return error is HttpListenerException || error is ObjectDisposedException || error is IOException;
		}

		// Token: 0x06001573 RID: 5491 RVA: 0x0006F828 File Offset: 0x0006DA28
		private static void OnCancel(object state)
		{
			WebSocketHttpListenerDuplexStream webSocketHttpListenerDuplexStream = state as WebSocketHttpListenerDuplexStream;
			if (WebSocketBase.LoggingEnabled)
			{
				Logging.Enter(Logging.WebSockets, state, "OnCancel", string.Empty);
			}
			try
			{
				webSocketHttpListenerDuplexStream.m_OutputStream.SetClosedFlag();
				webSocketHttpListenerDuplexStream.m_Context.Abort();
			}
			catch
			{
			}
			TaskCompletionSource<int> readTaskCompletionSource = webSocketHttpListenerDuplexStream.m_ReadTaskCompletionSource;
			if (readTaskCompletionSource != null)
			{
				readTaskCompletionSource.TrySetCanceled();
			}
			TaskCompletionSource<object> writeTaskCompletionSource = webSocketHttpListenerDuplexStream.m_WriteTaskCompletionSource;
			if (writeTaskCompletionSource != null)
			{
				writeTaskCompletionSource.TrySetCanceled();
			}
			if (WebSocketBase.LoggingEnabled)
			{
				Logging.Exit(Logging.WebSockets, state, "OnCancel", string.Empty);
			}
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x0006F8C4 File Offset: 0x0006DAC4
		public void SwitchToOpaqueMode(WebSocketBase webSocket)
		{
			if (this.m_InOpaqueMode)
			{
				throw new InvalidOperationException();
			}
			this.m_WebSocket = webSocket;
			this.m_InOpaqueMode = true;
			this.m_ReadEventArgs = new WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs(webSocket, this);
			this.m_ReadEventArgs.Completed += WebSocketHttpListenerDuplexStream.s_OnReadCompleted;
			this.m_WriteEventArgs = new WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs(webSocket, this);
			this.m_WriteEventArgs.Completed += WebSocketHttpListenerDuplexStream.s_OnWriteCompleted;
			if (WebSocketBase.LoggingEnabled)
			{
				Logging.Associate(Logging.WebSockets, this, webSocket);
			}
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x0006F93C File Offset: 0x0006DB3C
		private static void OnWriteCompleted(object sender, WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs eventArgs)
		{
			WebSocketHttpListenerDuplexStream currentStream = eventArgs.CurrentStream;
			if (WebSocketBase.LoggingEnabled)
			{
				Logging.Enter(Logging.WebSockets, currentStream, "OnWriteCompleted", string.Empty);
			}
			if (eventArgs.Exception != null)
			{
				currentStream.m_WriteTaskCompletionSource.TrySetException(eventArgs.Exception);
			}
			else
			{
				currentStream.m_WriteTaskCompletionSource.TrySetResult(null);
			}
			if (WebSocketBase.LoggingEnabled)
			{
				Logging.Exit(Logging.WebSockets, currentStream, "OnWriteCompleted", string.Empty);
			}
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x0006F9B4 File Offset: 0x0006DBB4
		private static void OnReadCompleted(object sender, WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs eventArgs)
		{
			WebSocketHttpListenerDuplexStream currentStream = eventArgs.CurrentStream;
			if (WebSocketBase.LoggingEnabled)
			{
				Logging.Enter(Logging.WebSockets, currentStream, "OnReadCompleted", string.Empty);
			}
			if (eventArgs.Exception != null)
			{
				currentStream.m_ReadTaskCompletionSource.TrySetException(eventArgs.Exception);
			}
			else
			{
				currentStream.m_ReadTaskCompletionSource.TrySetResult(eventArgs.BytesTransferred);
			}
			if (WebSocketBase.LoggingEnabled)
			{
				Logging.Exit(Logging.WebSockets, currentStream, "OnReadCompleted", string.Empty);
			}
		}

		// Token: 0x0400169D RID: 5789
		private static readonly EventHandler<WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs> s_OnReadCompleted = new EventHandler<WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs>(WebSocketHttpListenerDuplexStream.OnReadCompleted);

		// Token: 0x0400169E RID: 5790
		private static readonly EventHandler<WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs> s_OnWriteCompleted = new EventHandler<WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs>(WebSocketHttpListenerDuplexStream.OnWriteCompleted);

		// Token: 0x0400169F RID: 5791
		private static readonly Func<Exception, bool> s_CanHandleException = new Func<Exception, bool>(WebSocketHttpListenerDuplexStream.CanHandleException);

		// Token: 0x040016A0 RID: 5792
		private static readonly Action<object> s_OnCancel = new Action<object>(WebSocketHttpListenerDuplexStream.OnCancel);

		// Token: 0x040016A1 RID: 5793
		private readonly HttpRequestStream m_InputStream;

		// Token: 0x040016A2 RID: 5794
		private readonly HttpResponseStream m_OutputStream;

		// Token: 0x040016A3 RID: 5795
		private HttpListenerContext m_Context;

		// Token: 0x040016A4 RID: 5796
		private bool m_InOpaqueMode;

		// Token: 0x040016A5 RID: 5797
		private WebSocketBase m_WebSocket;

		// Token: 0x040016A6 RID: 5798
		private WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs m_WriteEventArgs;

		// Token: 0x040016A7 RID: 5799
		private WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs m_ReadEventArgs;

		// Token: 0x040016A8 RID: 5800
		private TaskCompletionSource<object> m_WriteTaskCompletionSource;

		// Token: 0x040016A9 RID: 5801
		private TaskCompletionSource<int> m_ReadTaskCompletionSource;

		// Token: 0x040016AA RID: 5802
		private int m_CleanedUp;

		// Token: 0x02000780 RID: 1920
		internal class HttpListenerAsyncEventArgs : EventArgs, IDisposable
		{
			// Token: 0x14000072 RID: 114
			// (add) Token: 0x0600428A RID: 17034 RVA: 0x00115FB8 File Offset: 0x001141B8
			// (remove) Token: 0x0600428B RID: 17035 RVA: 0x00115FF0 File Offset: 0x001141F0
			private event EventHandler<WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs> m_Completed;

			// Token: 0x0600428C RID: 17036 RVA: 0x00116025 File Offset: 0x00114225
			public HttpListenerAsyncEventArgs(WebSocketBase webSocket, WebSocketHttpListenerDuplexStream stream)
			{
				this.m_WebSocket = webSocket;
				this.m_CurrentStream = stream;
				this.m_AllocateOverlappedOnDemand = LocalAppContextSwitches.AllocateOverlappedOnDemand;
				if (!this.m_AllocateOverlappedOnDemand)
				{
					this.InitializeOverlapped();
				}
			}

			// Token: 0x17000F2A RID: 3882
			// (get) Token: 0x0600428D RID: 17037 RVA: 0x00116054 File Offset: 0x00114254
			public int BytesTransferred
			{
				get
				{
					return this.m_BytesTransferred;
				}
			}

			// Token: 0x17000F2B RID: 3883
			// (get) Token: 0x0600428E RID: 17038 RVA: 0x0011605C File Offset: 0x0011425C
			public byte[] Buffer
			{
				get
				{
					return this.m_Buffer;
				}
			}

			// Token: 0x17000F2C RID: 3884
			// (get) Token: 0x0600428F RID: 17039 RVA: 0x00116064 File Offset: 0x00114264
			// (set) Token: 0x06004290 RID: 17040 RVA: 0x0011606C File Offset: 0x0011426C
			public IList<ArraySegment<byte>> BufferList
			{
				get
				{
					return this.m_BufferList;
				}
				set
				{
					this.m_BufferList = value;
				}
			}

			// Token: 0x17000F2D RID: 3885
			// (get) Token: 0x06004291 RID: 17041 RVA: 0x00116075 File Offset: 0x00114275
			public bool ShouldCloseOutput
			{
				get
				{
					return this.m_ShouldCloseOutput;
				}
			}

			// Token: 0x17000F2E RID: 3886
			// (get) Token: 0x06004292 RID: 17042 RVA: 0x0011607D File Offset: 0x0011427D
			public int Offset
			{
				get
				{
					return this.m_Offset;
				}
			}

			// Token: 0x17000F2F RID: 3887
			// (get) Token: 0x06004293 RID: 17043 RVA: 0x00116085 File Offset: 0x00114285
			public int Count
			{
				get
				{
					return this.m_Count;
				}
			}

			// Token: 0x17000F30 RID: 3888
			// (get) Token: 0x06004294 RID: 17044 RVA: 0x0011608D File Offset: 0x0011428D
			public Exception Exception
			{
				get
				{
					return this.m_Exception;
				}
			}

			// Token: 0x17000F31 RID: 3889
			// (get) Token: 0x06004295 RID: 17045 RVA: 0x00116095 File Offset: 0x00114295
			public ushort EntityChunkCount
			{
				get
				{
					if (this.m_DataChunks == null)
					{
						return 0;
					}
					return this.m_DataChunkCount;
				}
			}

			// Token: 0x17000F32 RID: 3890
			// (get) Token: 0x06004296 RID: 17046 RVA: 0x001160A7 File Offset: 0x001142A7
			public SafeNativeOverlapped NativeOverlapped
			{
				get
				{
					return this.m_PtrNativeOverlapped;
				}
			}

			// Token: 0x17000F33 RID: 3891
			// (get) Token: 0x06004297 RID: 17047 RVA: 0x001160AF File Offset: 0x001142AF
			public IntPtr EntityChunks
			{
				get
				{
					if (this.m_DataChunks == null)
					{
						return IntPtr.Zero;
					}
					return Marshal.UnsafeAddrOfPinnedArrayElement(this.m_DataChunks, 0);
				}
			}

			// Token: 0x17000F34 RID: 3892
			// (get) Token: 0x06004298 RID: 17048 RVA: 0x001160CB File Offset: 0x001142CB
			public WebSocketHttpListenerDuplexStream CurrentStream
			{
				get
				{
					return this.m_CurrentStream;
				}
			}

			// Token: 0x14000073 RID: 115
			// (add) Token: 0x06004299 RID: 17049 RVA: 0x001160D3 File Offset: 0x001142D3
			// (remove) Token: 0x0600429A RID: 17050 RVA: 0x001160DC File Offset: 0x001142DC
			public event EventHandler<WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs> Completed
			{
				add
				{
					this.m_Completed += value;
				}
				remove
				{
					this.m_Completed -= value;
				}
			}

			// Token: 0x0600429B RID: 17051 RVA: 0x001160E8 File Offset: 0x001142E8
			protected virtual void OnCompleted(WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs e)
			{
				EventHandler<WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs> completed = this.m_Completed;
				if (completed != null)
				{
					completed(e.m_CurrentStream, e);
				}
			}

			// Token: 0x0600429C RID: 17052 RVA: 0x0011610C File Offset: 0x0011430C
			public void SetShouldCloseOutput()
			{
				this.m_BufferList = null;
				this.m_Buffer = null;
				this.m_ShouldCloseOutput = true;
			}

			// Token: 0x0600429D RID: 17053 RVA: 0x00116123 File Offset: 0x00114323
			public void Dispose()
			{
				this.m_DisposeCalled = true;
				if (Interlocked.CompareExchange(ref this.m_Operating, 2, 0) != 0)
				{
					return;
				}
				if (!this.m_AllocateOverlappedOnDemand)
				{
					this.FreeOverlapped(false);
				}
				GC.SuppressFinalize(this);
			}

			// Token: 0x0600429E RID: 17054 RVA: 0x00116154 File Offset: 0x00114354
			~HttpListenerAsyncEventArgs()
			{
				if (!this.m_AllocateOverlappedOnDemand)
				{
					this.FreeOverlapped(true);
				}
			}

			// Token: 0x0600429F RID: 17055 RVA: 0x0011618C File Offset: 0x0011438C
			private void InitializeOverlapped()
			{
				this.m_Overlapped = new Overlapped();
				this.m_PtrNativeOverlapped = new SafeNativeOverlapped(this.m_Overlapped.UnsafePack(new IOCompletionCallback(this.CompletionPortCallback), null));
			}

			// Token: 0x060042A0 RID: 17056 RVA: 0x001161BC File Offset: 0x001143BC
			private void FreeOverlapped(bool checkForShutdown)
			{
				if (!checkForShutdown || !NclUtilities.HasShutdownStarted)
				{
					if (this.m_PtrNativeOverlapped != null && !this.m_PtrNativeOverlapped.IsInvalid)
					{
						this.m_PtrNativeOverlapped.Dispose();
					}
					if (this.m_DataChunksGCHandle.IsAllocated)
					{
						this.m_DataChunksGCHandle.Free();
						if (this.m_AllocateOverlappedOnDemand)
						{
							this.m_DataChunks = null;
						}
					}
				}
			}

			// Token: 0x060042A1 RID: 17057 RVA: 0x0011621C File Offset: 0x0011441C
			internal void StartOperationCommon(WebSocketHttpListenerDuplexStream currentStream)
			{
				if (Interlocked.CompareExchange(ref this.m_Operating, 1, 0) == 0)
				{
					if (this.m_AllocateOverlappedOnDemand)
					{
						this.InitializeOverlapped();
					}
					else
					{
						this.NativeOverlapped.ReinitializeNativeOverlapped();
					}
					this.m_Exception = null;
					this.m_BytesTransferred = 0;
					return;
				}
				if (this.m_DisposeCalled)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
				throw new InvalidOperationException();
			}

			// Token: 0x060042A2 RID: 17058 RVA: 0x00116280 File Offset: 0x00114480
			internal void StartOperationReceive()
			{
				this.m_CompletedOperation = WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs.HttpListenerAsyncOperation.Receive;
			}

			// Token: 0x060042A3 RID: 17059 RVA: 0x00116289 File Offset: 0x00114489
			internal void StartOperationSend()
			{
				this.UpdateDataChunk();
				this.m_CompletedOperation = WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs.HttpListenerAsyncOperation.Send;
			}

			// Token: 0x060042A4 RID: 17060 RVA: 0x00116298 File Offset: 0x00114498
			public void SetBuffer(byte[] buffer, int offset, int count)
			{
				this.m_Buffer = buffer;
				this.m_Offset = offset;
				this.m_Count = count;
			}

			// Token: 0x060042A5 RID: 17061 RVA: 0x001162B0 File Offset: 0x001144B0
			private void UpdateDataChunk()
			{
				if (this.m_DataChunks == null)
				{
					this.m_DataChunks = new UnsafeNclNativeMethods.HttpApi.HTTP_DATA_CHUNK[2];
					this.m_DataChunksGCHandle = GCHandle.Alloc(this.m_DataChunks, GCHandleType.Pinned);
					this.m_DataChunks[0] = default(UnsafeNclNativeMethods.HttpApi.HTTP_DATA_CHUNK);
					this.m_DataChunks[0].DataChunkType = UnsafeNclNativeMethods.HttpApi.HTTP_DATA_CHUNK_TYPE.HttpDataChunkFromMemory;
					this.m_DataChunks[1] = default(UnsafeNclNativeMethods.HttpApi.HTTP_DATA_CHUNK);
					this.m_DataChunks[1].DataChunkType = UnsafeNclNativeMethods.HttpApi.HTTP_DATA_CHUNK_TYPE.HttpDataChunkFromMemory;
				}
				if (this.m_Buffer != null)
				{
					this.UpdateDataChunk(0, this.m_Buffer, this.m_Offset, this.m_Count);
					this.UpdateDataChunk(1, null, 0, 0);
					this.m_DataChunkCount = 1;
					return;
				}
				if (this.m_BufferList != null)
				{
					this.UpdateDataChunk(0, this.m_BufferList[0].Array, this.m_BufferList[0].Offset, this.m_BufferList[0].Count);
					this.UpdateDataChunk(1, this.m_BufferList[1].Array, this.m_BufferList[1].Offset, this.m_BufferList[1].Count);
					this.m_DataChunkCount = 2;
					return;
				}
				this.m_DataChunks = null;
			}

			// Token: 0x060042A6 RID: 17062 RVA: 0x00116400 File Offset: 0x00114600
			private unsafe void UpdateDataChunk(int index, byte[] buffer, int offset, int count)
			{
				if (buffer == null)
				{
					this.m_DataChunks[index].pBuffer = null;
					this.m_DataChunks[index].BufferLength = 0U;
					return;
				}
				if (this.m_WebSocket.InternalBuffer.IsInternalBuffer(buffer, offset, count))
				{
					this.m_DataChunks[index].pBuffer = (byte*)((void*)this.m_WebSocket.InternalBuffer.ToIntPtr(offset));
				}
				else
				{
					this.m_DataChunks[index].pBuffer = (byte*)((void*)this.m_WebSocket.InternalBuffer.ConvertPinnedSendPayloadToNative(buffer, offset, count));
				}
				this.m_DataChunks[index].BufferLength = (uint)count;
			}

			// Token: 0x060042A7 RID: 17063 RVA: 0x001164B2 File Offset: 0x001146B2
			internal void Complete()
			{
				if (this.m_AllocateOverlappedOnDemand)
				{
					this.FreeOverlapped(false);
					Interlocked.Exchange(ref this.m_Operating, 0);
				}
				else
				{
					this.m_Operating = 0;
				}
				if (this.m_DisposeCalled)
				{
					this.Dispose();
				}
			}

			// Token: 0x060042A8 RID: 17064 RVA: 0x001164E7 File Offset: 0x001146E7
			private void SetResults(Exception exception, int bytesTransferred)
			{
				this.m_Exception = exception;
				this.m_BytesTransferred = bytesTransferred;
			}

			// Token: 0x060042A9 RID: 17065 RVA: 0x001164F8 File Offset: 0x001146F8
			internal void FinishOperationFailure(Exception exception, bool syncCompletion)
			{
				this.SetResults(exception, 0);
				if (WebSocketBase.LoggingEnabled)
				{
					Logging.PrintError(Logging.WebSockets, this.m_CurrentStream, (this.m_CompletedOperation == WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs.HttpListenerAsyncOperation.Receive) ? "ReadAsyncFast" : "WriteAsyncFast", exception.ToString());
				}
				this.Complete();
				this.OnCompleted(this);
			}

			// Token: 0x060042AA RID: 17066 RVA: 0x0011654C File Offset: 0x0011474C
			internal void FinishOperationSuccess(int bytesTransferred, bool syncCompletion)
			{
				this.SetResults(null, bytesTransferred);
				if (WebSocketBase.LoggingEnabled)
				{
					if (this.m_Buffer != null)
					{
						Logging.Dump(Logging.WebSockets, this.m_CurrentStream, (this.m_CompletedOperation == WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs.HttpListenerAsyncOperation.Receive) ? "ReadAsyncFast" : "WriteAsyncFast", this.m_Buffer, this.m_Offset, bytesTransferred);
					}
					else
					{
						if (this.m_BufferList != null)
						{
							using (IEnumerator<ArraySegment<byte>> enumerator = this.BufferList.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									ArraySegment<byte> arraySegment = enumerator.Current;
									Logging.Dump(Logging.WebSockets, this, "WriteAsyncFast", arraySegment.Array, arraySegment.Offset, arraySegment.Count);
								}
								goto IL_EA;
							}
						}
						Logging.PrintLine(Logging.WebSockets, TraceEventType.Verbose, 0, string.Format(CultureInfo.InvariantCulture, "Output channel closed for {0}#{1}", new object[]
						{
							this.m_CurrentStream.GetType().Name,
							ValidationHelper.HashString(this.m_CurrentStream)
						}));
					}
				}
				IL_EA:
				if (this.m_ShouldCloseOutput)
				{
					this.m_CurrentStream.m_OutputStream.SetClosedFlag();
				}
				this.Complete();
				this.OnCompleted(this);
			}

			// Token: 0x060042AB RID: 17067 RVA: 0x00116678 File Offset: 0x00114878
			private unsafe void CompletionPortCallback(uint errorCode, uint numBytes, NativeOverlapped* nativeOverlapped)
			{
				if (errorCode == 0U || errorCode == 38U)
				{
					this.FinishOperationSuccess((int)numBytes, false);
					return;
				}
				this.FinishOperationFailure(new HttpListenerException((int)errorCode), false);
			}

			// Token: 0x040032F1 RID: 13041
			private const int Free = 0;

			// Token: 0x040032F2 RID: 13042
			private const int InProgress = 1;

			// Token: 0x040032F3 RID: 13043
			private const int Disposed = 2;

			// Token: 0x040032F4 RID: 13044
			private int m_Operating;

			// Token: 0x040032F5 RID: 13045
			private bool m_DisposeCalled;

			// Token: 0x040032F6 RID: 13046
			private SafeNativeOverlapped m_PtrNativeOverlapped;

			// Token: 0x040032F7 RID: 13047
			private Overlapped m_Overlapped;

			// Token: 0x040032F9 RID: 13049
			private byte[] m_Buffer;

			// Token: 0x040032FA RID: 13050
			private IList<ArraySegment<byte>> m_BufferList;

			// Token: 0x040032FB RID: 13051
			private int m_Count;

			// Token: 0x040032FC RID: 13052
			private int m_Offset;

			// Token: 0x040032FD RID: 13053
			private int m_BytesTransferred;

			// Token: 0x040032FE RID: 13054
			private WebSocketHttpListenerDuplexStream.HttpListenerAsyncEventArgs.HttpListenerAsyncOperation m_CompletedOperation;

			// Token: 0x040032FF RID: 13055
			private UnsafeNclNativeMethods.HttpApi.HTTP_DATA_CHUNK[] m_DataChunks;

			// Token: 0x04003300 RID: 13056
			private GCHandle m_DataChunksGCHandle;

			// Token: 0x04003301 RID: 13057
			private ushort m_DataChunkCount;

			// Token: 0x04003302 RID: 13058
			private Exception m_Exception;

			// Token: 0x04003303 RID: 13059
			private bool m_ShouldCloseOutput;

			// Token: 0x04003304 RID: 13060
			private readonly WebSocketBase m_WebSocket;

			// Token: 0x04003305 RID: 13061
			private readonly WebSocketHttpListenerDuplexStream m_CurrentStream;

			// Token: 0x04003306 RID: 13062
			private readonly bool m_AllocateOverlappedOnDemand;

			// Token: 0x0200091C RID: 2332
			public enum HttpListenerAsyncOperation
			{
				// Token: 0x04003D87 RID: 15751
				None,
				// Token: 0x04003D88 RID: 15752
				Receive,
				// Token: 0x04003D89 RID: 15753
				Send
			}
		}

		// Token: 0x02000781 RID: 1921
		private static class Methods
		{
			// Token: 0x04003307 RID: 13063
			public const string CloseNetworkConnectionAsync = "CloseNetworkConnectionAsync";

			// Token: 0x04003308 RID: 13064
			public const string OnCancel = "OnCancel";

			// Token: 0x04003309 RID: 13065
			public const string OnReadCompleted = "OnReadCompleted";

			// Token: 0x0400330A RID: 13066
			public const string OnWriteCompleted = "OnWriteCompleted";

			// Token: 0x0400330B RID: 13067
			public const string ReadAsyncFast = "ReadAsyncFast";

			// Token: 0x0400330C RID: 13068
			public const string ReadAsyncCore = "ReadAsyncCore";

			// Token: 0x0400330D RID: 13069
			public const string WriteAsyncFast = "WriteAsyncFast";

			// Token: 0x0400330E RID: 13070
			public const string WriteAsyncCore = "WriteAsyncCore";

			// Token: 0x0400330F RID: 13071
			public const string MultipleWriteAsyncCore = "MultipleWriteAsyncCore";
		}
	}
}
