using System;
using System.IO;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x0200004A RID: 74
	public class StreamContent : HttpContent
	{
		// Token: 0x06000411 RID: 1041 RVA: 0x0001047D File Offset: 0x0000E67D
		public StreamContent(Stream content) : this(content, 4096)
		{
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0001048C File Offset: 0x0000E68C
		public StreamContent(Stream content, int bufferSize)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			if (bufferSize <= 0)
			{
				throw new ArgumentOutOfRangeException("bufferSize");
			}
			this.content = content;
			this.bufferSize = bufferSize;
			if (content.CanSeek)
			{
				this.start = content.Position;
			}
			if (Logging.On)
			{
				Logging.Associate(Logging.Http, this, content);
			}
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x000104F4 File Offset: 0x0000E6F4
		protected override Task SerializeToStreamAsync(Stream stream, TransportContext context)
		{
			this.PrepareContent();
			StreamToStreamCopy streamToStreamCopy = new StreamToStreamCopy(this.content, stream, this.bufferSize, !this.content.CanSeek);
			return streamToStreamCopy.StartAsync();
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0001052E File Offset: 0x0000E72E
		protected internal override bool TryComputeLength(out long length)
		{
			if (this.content.CanSeek)
			{
				length = this.content.Length - this.start;
				return true;
			}
			length = 0L;
			return false;
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00010558 File Offset: 0x0000E758
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.content.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00010570 File Offset: 0x0000E770
		protected override Task<Stream> CreateContentReadStreamAsync()
		{
			TaskCompletionSource<Stream> taskCompletionSource = new TaskCompletionSource<Stream>();
			taskCompletionSource.TrySetResult(new StreamContent.ReadOnlyStream(this.content));
			return taskCompletionSource.Task;
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0001059B File Offset: 0x0000E79B
		private void PrepareContent()
		{
			if (this.contentConsumed)
			{
				if (!this.content.CanSeek)
				{
					throw new InvalidOperationException(SR.net_http_content_stream_already_read);
				}
				this.content.Position = this.start;
			}
			this.contentConsumed = true;
		}

		// Token: 0x04000139 RID: 313
		private const int defaultBufferSize = 4096;

		// Token: 0x0400013A RID: 314
		private Stream content;

		// Token: 0x0400013B RID: 315
		private int bufferSize;

		// Token: 0x0400013C RID: 316
		private bool contentConsumed;

		// Token: 0x0400013D RID: 317
		private long start;

		// Token: 0x0200004B RID: 75
		private class ReadOnlyStream : DelegatingStream
		{
			// Token: 0x1700010B RID: 267
			// (get) Token: 0x06000418 RID: 1048 RVA: 0x000105D7 File Offset: 0x0000E7D7
			public override bool CanWrite
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700010C RID: 268
			// (get) Token: 0x06000419 RID: 1049 RVA: 0x000105DA File Offset: 0x0000E7DA
			// (set) Token: 0x0600041A RID: 1050 RVA: 0x000105E6 File Offset: 0x0000E7E6
			public override int WriteTimeout
			{
				get
				{
					throw new NotSupportedException(SR.net_http_content_readonly_stream);
				}
				set
				{
					throw new NotSupportedException(SR.net_http_content_readonly_stream);
				}
			}

			// Token: 0x0600041B RID: 1051 RVA: 0x000105F2 File Offset: 0x0000E7F2
			public ReadOnlyStream(Stream innerStream) : base(innerStream)
			{
			}

			// Token: 0x0600041C RID: 1052 RVA: 0x000105FB File Offset: 0x0000E7FB
			public override void Flush()
			{
				throw new NotSupportedException(SR.net_http_content_readonly_stream);
			}

			// Token: 0x0600041D RID: 1053 RVA: 0x00010607 File Offset: 0x0000E807
			public override void SetLength(long value)
			{
				throw new NotSupportedException(SR.net_http_content_readonly_stream);
			}

			// Token: 0x0600041E RID: 1054 RVA: 0x00010613 File Offset: 0x0000E813
			public override void Write(byte[] buffer, int offset, int count)
			{
				throw new NotSupportedException(SR.net_http_content_readonly_stream);
			}

			// Token: 0x0600041F RID: 1055 RVA: 0x0001061F File Offset: 0x0000E81F
			public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			{
				throw new NotSupportedException(SR.net_http_content_readonly_stream);
			}

			// Token: 0x06000420 RID: 1056 RVA: 0x0001062B File Offset: 0x0000E82B
			public override void EndWrite(IAsyncResult asyncResult)
			{
				throw new NotSupportedException(SR.net_http_content_readonly_stream);
			}

			// Token: 0x06000421 RID: 1057 RVA: 0x00010637 File Offset: 0x0000E837
			public override void WriteByte(byte value)
			{
				throw new NotSupportedException(SR.net_http_content_readonly_stream);
			}
		}
	}
}
