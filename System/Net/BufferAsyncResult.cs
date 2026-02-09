using System;

namespace System.Net
{
	// Token: 0x02000220 RID: 544
	internal class BufferAsyncResult : LazyAsyncResult
	{
		// Token: 0x060013FF RID: 5119 RVA: 0x0006A42B File Offset: 0x0006862B
		public BufferAsyncResult(object asyncObject, BufferOffsetSize[] buffers, object asyncState, AsyncCallback asyncCallback) : base(asyncObject, asyncState, asyncCallback)
		{
			this.Buffers = buffers;
			this.IsWrite = true;
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x0006A445 File Offset: 0x00068645
		public BufferAsyncResult(object asyncObject, byte[] buffer, int offset, int count, object asyncState, AsyncCallback asyncCallback) : this(asyncObject, buffer, offset, count, false, asyncState, asyncCallback)
		{
		}

		// Token: 0x06001401 RID: 5121 RVA: 0x0006A457 File Offset: 0x00068657
		public BufferAsyncResult(object asyncObject, byte[] buffer, int offset, int count, bool isWrite, object asyncState, AsyncCallback asyncCallback) : base(asyncObject, asyncState, asyncCallback)
		{
			this.Buffer = buffer;
			this.Offset = offset;
			this.Count = count;
			this.IsWrite = isWrite;
		}

		// Token: 0x040015F0 RID: 5616
		public byte[] Buffer;

		// Token: 0x040015F1 RID: 5617
		public BufferOffsetSize[] Buffers;

		// Token: 0x040015F2 RID: 5618
		public int Offset;

		// Token: 0x040015F3 RID: 5619
		public int Count;

		// Token: 0x040015F4 RID: 5620
		public bool IsWrite;
	}
}
