using System;

namespace System.Net
{
	// Token: 0x02000208 RID: 520
	internal class ScatterGatherBuffers
	{
		// Token: 0x06001364 RID: 4964 RVA: 0x00065F23 File Offset: 0x00064123
		internal ScatterGatherBuffers()
		{
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x00065F36 File Offset: 0x00064136
		internal ScatterGatherBuffers(long totalSize)
		{
			if (totalSize > 0L)
			{
				this.currentChunk = this.AllocateMemoryChunk((totalSize > 2147483647L) ? int.MaxValue : ((int)totalSize));
			}
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x00065F6C File Offset: 0x0006416C
		internal BufferOffsetSize[] GetBuffers()
		{
			if (this.Empty)
			{
				return null;
			}
			BufferOffsetSize[] array = new BufferOffsetSize[this.chunkCount];
			int num = 0;
			for (ScatterGatherBuffers.MemoryChunk next = this.headChunk; next != null; next = next.Next)
			{
				array[num] = new BufferOffsetSize(next.Buffer, 0, next.FreeOffset, false);
				num++;
			}
			return array;
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06001367 RID: 4967 RVA: 0x00065FBF File Offset: 0x000641BF
		private bool Empty
		{
			get
			{
				return this.headChunk == null || this.chunkCount == 0;
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06001368 RID: 4968 RVA: 0x00065FD4 File Offset: 0x000641D4
		internal int Length
		{
			get
			{
				return this.totalLength;
			}
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x00065FDC File Offset: 0x000641DC
		internal void Write(byte[] buffer, int offset, int count)
		{
			while (count > 0)
			{
				int num = this.Empty ? 0 : (this.currentChunk.Buffer.Length - this.currentChunk.FreeOffset);
				if (num == 0)
				{
					ScatterGatherBuffers.MemoryChunk next = this.AllocateMemoryChunk(count);
					if (this.currentChunk != null)
					{
						this.currentChunk.Next = next;
					}
					this.currentChunk = next;
				}
				int num2 = (count < num) ? count : num;
				Buffer.BlockCopy(buffer, offset, this.currentChunk.Buffer, this.currentChunk.FreeOffset, num2);
				offset += num2;
				count -= num2;
				this.totalLength += num2;
				this.currentChunk.FreeOffset += num2;
			}
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x00066094 File Offset: 0x00064294
		private ScatterGatherBuffers.MemoryChunk AllocateMemoryChunk(int newSize)
		{
			if (newSize > this.nextChunkLength)
			{
				this.nextChunkLength = newSize;
			}
			ScatterGatherBuffers.MemoryChunk result = new ScatterGatherBuffers.MemoryChunk(this.nextChunkLength);
			if (this.Empty)
			{
				this.headChunk = result;
			}
			this.nextChunkLength *= 2;
			this.chunkCount++;
			return result;
		}

		// Token: 0x04001545 RID: 5445
		private ScatterGatherBuffers.MemoryChunk headChunk;

		// Token: 0x04001546 RID: 5446
		private ScatterGatherBuffers.MemoryChunk currentChunk;

		// Token: 0x04001547 RID: 5447
		private int nextChunkLength = 1024;

		// Token: 0x04001548 RID: 5448
		private int totalLength;

		// Token: 0x04001549 RID: 5449
		private int chunkCount;

		// Token: 0x02000756 RID: 1878
		private class MemoryChunk
		{
			// Token: 0x060041ED RID: 16877 RVA: 0x00111793 File Offset: 0x0010F993
			internal MemoryChunk(int bufferSize)
			{
				this.Buffer = new byte[bufferSize];
			}

			// Token: 0x040031F7 RID: 12791
			internal byte[] Buffer;

			// Token: 0x040031F8 RID: 12792
			internal int FreeOffset;

			// Token: 0x040031F9 RID: 12793
			internal ScatterGatherBuffers.MemoryChunk Next;
		}
	}
}
