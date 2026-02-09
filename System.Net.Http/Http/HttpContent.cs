using System;
using System.Globalization;
using System.IO;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x02000005 RID: 5
	public abstract class HttpContent : IDisposable
	{
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0000283E File Offset: 0x00000A3E
		public HttpContentHeaders Headers
		{
			get
			{
				if (this.headers == null)
				{
					this.headers = new HttpContentHeaders(new Func<long?>(this.GetComputedOrBufferLength));
				}
				return this.headers;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002865 File Offset: 0x00000A65
		private bool IsBuffered
		{
			get
			{
				return this.bufferedContent != null;
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002873 File Offset: 0x00000A73
		protected HttpContent()
		{
			if (Logging.On)
			{
				Logging.Enter(Logging.Http, this, ".ctor", null);
			}
			this.canCalculateLength = true;
			if (Logging.On)
			{
				Logging.Exit(Logging.Http, this, ".ctor", null);
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002A44 File Offset: 0x00000C44
		public Task<string> ReadAsStringAsync()
		{
			this.CheckDisposed();
			TaskCompletionSource<string> tcs = new TaskCompletionSource<string>();
			this.LoadIntoBufferAsync().ContinueWithStandard(delegate(Task task)
			{
				if (HttpUtilities.HandleFaultsAndCancelation<string>(task, tcs))
				{
					return;
				}
				if (this.bufferedContent.Length == 0L)
				{
					tcs.TrySetResult(string.Empty);
					return;
				}
				Encoding encoding = null;
				int num = -1;
				byte[] buffer = this.bufferedContent.GetBuffer();
				int num2 = (int)this.bufferedContent.Length;
				if (this.Headers.ContentType != null && this.Headers.ContentType.CharSet != null)
				{
					try
					{
						encoding = Encoding.GetEncoding(this.Headers.ContentType.CharSet);
					}
					catch (ArgumentException innerException)
					{
						tcs.TrySetException(new InvalidOperationException(SR.net_http_content_invalid_charset, innerException));
						return;
					}
				}
				if (encoding == null)
				{
					foreach (Encoding encoding2 in HttpContent.EncodingsWithBom)
					{
						byte[] preamble = encoding2.GetPreamble();
						if (HttpContent.ByteArrayHasPrefix(buffer, num2, preamble))
						{
							encoding = encoding2;
							num = preamble.Length;
							break;
						}
					}
				}
				encoding = (encoding ?? HttpContent.DefaultStringEncoding);
				if (num == -1)
				{
					byte[] preamble2 = encoding.GetPreamble();
					if (HttpContent.ByteArrayHasPrefix(buffer, num2, preamble2))
					{
						num = preamble2.Length;
					}
					else
					{
						num = 0;
					}
				}
				try
				{
					string @string = encoding.GetString(buffer, num, num2 - num);
					tcs.TrySetResult(@string);
				}
				catch (Exception exception)
				{
					tcs.TrySetException(exception);
				}
			});
			return tcs.Task;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002AC8 File Offset: 0x00000CC8
		public Task<byte[]> ReadAsByteArrayAsync()
		{
			this.CheckDisposed();
			TaskCompletionSource<byte[]> tcs = new TaskCompletionSource<byte[]>();
			this.LoadIntoBufferAsync().ContinueWithStandard(delegate(Task task)
			{
				if (!HttpUtilities.HandleFaultsAndCancelation<byte[]>(task, tcs))
				{
					tcs.TrySetResult(this.bufferedContent.ToArray());
				}
			});
			return tcs.Task;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002B58 File Offset: 0x00000D58
		public Task<Stream> ReadAsStreamAsync()
		{
			this.CheckDisposed();
			TaskCompletionSource<Stream> tcs = new TaskCompletionSource<Stream>();
			if (this.contentReadStream == null && this.IsBuffered)
			{
				this.contentReadStream = new MemoryStream(this.bufferedContent.GetBuffer(), 0, (int)this.bufferedContent.Length, false, false);
			}
			if (this.contentReadStream != null)
			{
				tcs.TrySetResult(this.contentReadStream);
				return tcs.Task;
			}
			this.CreateContentReadStreamAsync().ContinueWithStandard(delegate(Task<Stream> task)
			{
				if (!HttpUtilities.HandleFaultsAndCancelation<Stream>(task, tcs))
				{
					this.contentReadStream = task.Result;
					tcs.TrySetResult(this.contentReadStream);
				}
			});
			return tcs.Task;
		}

		// Token: 0x06000047 RID: 71
		protected abstract Task SerializeToStreamAsync(Stream stream, TransportContext context);

		// Token: 0x06000048 RID: 72 RVA: 0x00002C60 File Offset: 0x00000E60
		public Task CopyToAsync(Stream stream, TransportContext context)
		{
			this.CheckDisposed();
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
			try
			{
				Task task;
				if (this.IsBuffered)
				{
					task = Task.Factory.FromAsync<byte[], int, int>(new Func<byte[], int, int, AsyncCallback, object, IAsyncResult>(stream.BeginWrite), new Action<IAsyncResult>(stream.EndWrite), this.bufferedContent.GetBuffer(), 0, (int)this.bufferedContent.Length, null);
				}
				else
				{
					task = this.SerializeToStreamAsync(stream, context);
					this.CheckTaskNotNull(task);
				}
				task.ContinueWithStandard(delegate(Task copyTask)
				{
					if (copyTask.IsFaulted)
					{
						tcs.TrySetException(HttpContent.GetStreamCopyException(copyTask.Exception.GetBaseException()));
						return;
					}
					if (copyTask.IsCanceled)
					{
						tcs.TrySetCanceled();
						return;
					}
					tcs.TrySetResult(null);
				});
			}
			catch (IOException originalException)
			{
				tcs.TrySetException(HttpContent.GetStreamCopyException(originalException));
			}
			catch (ObjectDisposedException originalException2)
			{
				tcs.TrySetException(HttpContent.GetStreamCopyException(originalException2));
			}
			return tcs.Task;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002D68 File Offset: 0x00000F68
		public Task CopyToAsync(Stream stream)
		{
			return this.CopyToAsync(stream, null);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002D72 File Offset: 0x00000F72
		internal void CopyTo(Stream stream)
		{
			this.CopyToAsync(stream).Wait();
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002D80 File Offset: 0x00000F80
		public Task LoadIntoBufferAsync()
		{
			return this.LoadIntoBufferAsync(2147483647L);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002E64 File Offset: 0x00001064
		public Task LoadIntoBufferAsync(long maxBufferSize)
		{
			this.CheckDisposed();
			if (maxBufferSize > 2147483647L)
			{
				throw new ArgumentOutOfRangeException("maxBufferSize", maxBufferSize, string.Format(CultureInfo.InvariantCulture, SR.net_http_content_buffersize_limit, new object[]
				{
					2147483647L
				}));
			}
			if (this.IsBuffered)
			{
				return HttpContent.CreateCompletedTask();
			}
			TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
			Exception exception = null;
			MemoryStream tempBuffer = this.CreateMemoryStream(maxBufferSize, out exception);
			if (tempBuffer == null)
			{
				tcs.TrySetException(exception);
			}
			else
			{
				try
				{
					Task task = this.SerializeToStreamAsync(tempBuffer, null);
					this.CheckTaskNotNull(task);
					task.ContinueWithStandard(delegate(Task copyTask)
					{
						try
						{
							if (copyTask.IsFaulted)
							{
								tempBuffer.Dispose();
								tcs.TrySetException(HttpContent.GetStreamCopyException(copyTask.Exception.GetBaseException()));
							}
							else if (copyTask.IsCanceled)
							{
								tempBuffer.Dispose();
								tcs.TrySetCanceled();
							}
							else
							{
								tempBuffer.Seek(0L, SeekOrigin.Begin);
								this.bufferedContent = tempBuffer;
								tcs.TrySetResult(null);
							}
						}
						catch (Exception ex)
						{
							tcs.TrySetException(ex);
							if (Logging.On)
							{
								Logging.Exception(Logging.Http, this, "LoadIntoBufferAsync", ex);
							}
						}
					});
				}
				catch (IOException originalException)
				{
					tcs.TrySetException(HttpContent.GetStreamCopyException(originalException));
				}
				catch (ObjectDisposedException originalException2)
				{
					tcs.TrySetException(HttpContent.GetStreamCopyException(originalException2));
				}
			}
			return tcs.Task;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002FC8 File Offset: 0x000011C8
		protected virtual Task<Stream> CreateContentReadStreamAsync()
		{
			TaskCompletionSource<Stream> tcs = new TaskCompletionSource<Stream>();
			this.LoadIntoBufferAsync().ContinueWithStandard(delegate(Task task)
			{
				if (!HttpUtilities.HandleFaultsAndCancelation<Stream>(task, tcs))
				{
					tcs.TrySetResult(this.bufferedContent);
				}
			});
			return tcs.Task;
		}

		// Token: 0x0600004E RID: 78
		protected internal abstract bool TryComputeLength(out long length);

		// Token: 0x0600004F RID: 79 RVA: 0x00003010 File Offset: 0x00001210
		private long? GetComputedOrBufferLength()
		{
			this.CheckDisposed();
			if (this.IsBuffered)
			{
				return new long?(this.bufferedContent.Length);
			}
			if (this.canCalculateLength)
			{
				long value = 0L;
				if (this.TryComputeLength(out value))
				{
					return new long?(value);
				}
				this.canCalculateLength = false;
			}
			return null;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003068 File Offset: 0x00001268
		private MemoryStream CreateMemoryStream(long maxBufferSize, out Exception error)
		{
			error = null;
			long? contentLength = this.Headers.ContentLength;
			if (contentLength == null)
			{
				return new HttpContent.LimitMemoryStream((int)maxBufferSize, 0);
			}
			if (contentLength > maxBufferSize)
			{
				error = new HttpRequestException(string.Format(CultureInfo.InvariantCulture, SR.net_http_content_buffersize_exceeded, new object[]
				{
					maxBufferSize
				}));
				return null;
			}
			return new HttpContent.LimitMemoryStream((int)maxBufferSize, (int)contentLength.Value);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000030E8 File Offset: 0x000012E8
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && !this.disposed)
			{
				this.disposed = true;
				if (this.contentReadStream != null)
				{
					this.contentReadStream.Dispose();
				}
				if (this.IsBuffered)
				{
					this.bufferedContent.Dispose();
				}
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003122 File Offset: 0x00001322
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003131 File Offset: 0x00001331
		private void CheckDisposed()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000314C File Offset: 0x0000134C
		private void CheckTaskNotNull(Task task)
		{
			if (task == null)
			{
				if (Logging.On)
				{
					Logging.PrintError(Logging.Http, string.Format(CultureInfo.InvariantCulture, SR.net_http_log_content_no_task_returned_copytoasync, new object[]
					{
						base.GetType().FullName
					}));
				}
				throw new InvalidOperationException(SR.net_http_content_no_task_returned);
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000031A0 File Offset: 0x000013A0
		private static Task CreateCompletedTask()
		{
			TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
			taskCompletionSource.TrySetResult(null);
			return taskCompletionSource.Task;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000031C4 File Offset: 0x000013C4
		private static Exception GetStreamCopyException(Exception originalException)
		{
			Exception ex = originalException;
			if (ex is IOException || ex is ObjectDisposedException)
			{
				ex = new HttpRequestException(SR.net_http_content_stream_copy_error, ex);
			}
			return ex;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000031F0 File Offset: 0x000013F0
		private static bool ByteArrayHasPrefix(byte[] byteArray, int dataLength, byte[] prefix)
		{
			if (prefix == null || byteArray == null || prefix.Length > dataLength || prefix.Length == 0)
			{
				return false;
			}
			for (int i = 0; i < prefix.Length; i++)
			{
				if (prefix[i] != byteArray[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04000006 RID: 6
		internal const long MaxBufferSize = 2147483647L;

		// Token: 0x04000007 RID: 7
		private HttpContentHeaders headers;

		// Token: 0x04000008 RID: 8
		private MemoryStream bufferedContent;

		// Token: 0x04000009 RID: 9
		private bool disposed;

		// Token: 0x0400000A RID: 10
		private Stream contentReadStream;

		// Token: 0x0400000B RID: 11
		private bool canCalculateLength;

		// Token: 0x0400000C RID: 12
		internal static readonly Encoding DefaultStringEncoding = Encoding.UTF8;

		// Token: 0x0400000D RID: 13
		private static Encoding[] EncodingsWithBom = new Encoding[]
		{
			Encoding.UTF8,
			Encoding.UTF32,
			Encoding.Unicode,
			Encoding.BigEndianUnicode
		};

		// Token: 0x02000006 RID: 6
		private class LimitMemoryStream : MemoryStream
		{
			// Token: 0x06000059 RID: 89 RVA: 0x00003270 File Offset: 0x00001470
			public LimitMemoryStream(int maxSize, int capacity) : base(capacity)
			{
				this.maxSize = maxSize;
			}

			// Token: 0x0600005A RID: 90 RVA: 0x00003280 File Offset: 0x00001480
			public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				this.CheckSize(count);
				return base.BeginWrite(buffer, offset, count, callback, state);
			}

			// Token: 0x0600005B RID: 91 RVA: 0x00003296 File Offset: 0x00001496
			public override void Write(byte[] buffer, int offset, int count)
			{
				this.CheckSize(count);
				base.Write(buffer, offset, count);
			}

			// Token: 0x0600005C RID: 92 RVA: 0x000032A8 File Offset: 0x000014A8
			public override void WriteByte(byte value)
			{
				this.CheckSize(1);
				base.WriteByte(value);
			}

			// Token: 0x0600005D RID: 93 RVA: 0x000032B8 File Offset: 0x000014B8
			private void CheckSize(int countToAdd)
			{
				if ((long)this.maxSize - this.Length < (long)countToAdd)
				{
					throw new HttpRequestException(string.Format(CultureInfo.InvariantCulture, SR.net_http_content_buffersize_exceeded, new object[]
					{
						this.maxSize
					}));
				}
			}

			// Token: 0x0400000E RID: 14
			private int maxSize;
		}
	}
}
