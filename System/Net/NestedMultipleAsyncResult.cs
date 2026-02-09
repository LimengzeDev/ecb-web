using System;

namespace System.Net
{
	// Token: 0x020001C9 RID: 457
	internal class NestedMultipleAsyncResult : LazyAsyncResult
	{
		// Token: 0x0600121D RID: 4637 RVA: 0x00060ABC File Offset: 0x0005ECBC
		internal NestedMultipleAsyncResult(object asyncObject, object asyncState, AsyncCallback asyncCallback, BufferOffsetSize[] buffers) : base(asyncObject, asyncState, asyncCallback)
		{
			this.Buffers = buffers;
			this.Size = 0;
			for (int i = 0; i < this.Buffers.Length; i++)
			{
				this.Size += this.Buffers[i].Size;
			}
		}

		// Token: 0x0400146B RID: 5227
		internal BufferOffsetSize[] Buffers;

		// Token: 0x0400146C RID: 5228
		internal int Size;
	}
}
