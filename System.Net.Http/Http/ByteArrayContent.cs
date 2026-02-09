using System;
using System.IO;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x02000007 RID: 7
	public class ByteArrayContent : HttpContent
	{
		// Token: 0x0600005E RID: 94 RVA: 0x00003302 File Offset: 0x00001502
		public ByteArrayContent(byte[] content)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			this.content = content;
			this.offset = 0;
			this.count = content.Length;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003330 File Offset: 0x00001530
		public ByteArrayContent(byte[] content, int offset, int count)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			if (offset < 0 || offset > content.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0 || count > content.Length - offset)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this.content = content;
			this.offset = offset;
			this.count = count;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003392 File Offset: 0x00001592
		protected override Task SerializeToStreamAsync(Stream stream, TransportContext context)
		{
			return Task.Factory.FromAsync<byte[], int, int>(new Func<byte[], int, int, AsyncCallback, object, IAsyncResult>(stream.BeginWrite), new Action<IAsyncResult>(stream.EndWrite), this.content, this.offset, this.count, null);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000033CB File Offset: 0x000015CB
		protected internal override bool TryComputeLength(out long length)
		{
			length = (long)this.count;
			return true;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000033D8 File Offset: 0x000015D8
		protected override Task<Stream> CreateContentReadStreamAsync()
		{
			TaskCompletionSource<Stream> taskCompletionSource = new TaskCompletionSource<Stream>();
			taskCompletionSource.TrySetResult(new MemoryStream(this.content, this.offset, this.count, false, false));
			return taskCompletionSource.Task;
		}

		// Token: 0x0400000F RID: 15
		private byte[] content;

		// Token: 0x04000010 RID: 16
		private int offset;

		// Token: 0x04000011 RID: 17
		private int count;
	}
}
