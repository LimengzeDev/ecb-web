using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NPOI.Util;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000203 RID: 515
	public class NPOIFSStream : IEnumerable<ByteBuffer>, IEnumerable
	{
		// Token: 0x06001315 RID: 4885 RVA: 0x00044E40 File Offset: 0x00043040
		public NPOIFSStream(BlockStore blockStore, int startBlock)
		{
			this.blockStore = blockStore;
			this.startBlock = startBlock;
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x00044E56 File Offset: 0x00043056
		public NPOIFSStream(BlockStore blockStore)
		{
			this.blockStore = blockStore;
			this.startBlock = -2;
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x00044E6D File Offset: 0x0004306D
		public int GetStartBlock()
		{
			return this.startBlock;
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x00044E75 File Offset: 0x00043075
		public IEnumerator<ByteBuffer> GetEnumerator()
		{
			return this.GetBlockIterator();
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x00044E7D File Offset: 0x0004307D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetBlockIterator();
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x00044E85 File Offset: 0x00043085
		public IEnumerator<ByteBuffer> GetBlockIterator()
		{
			if (this.startBlock == -2)
			{
				throw new InvalidOperationException("Can't read from a new stream before it has been written to");
			}
			return new NPOIFSStream.StreamBlockByteBufferIterator(this, this.startBlock);
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x00044EA8 File Offset: 0x000430A8
		public void UpdateContents(byte[] contents)
		{
			Stream outputStream = this.GetOutputStream();
			outputStream.Write(contents, 0, contents.Length);
			outputStream.Close();
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x00044ECD File Offset: 0x000430CD
		public Stream GetOutputStream()
		{
			if (this.outStream == null)
			{
				this.outStream = new NPOIFSStream.StreamBlockByteBuffer(this);
			}
			return this.outStream;
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x00044EEC File Offset: 0x000430EC
		public void Free()
		{
			ChainLoopDetector chainLoopDetector = this.blockStore.GetChainLoopDetector();
			this.Free(chainLoopDetector);
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x00044F0C File Offset: 0x0004310C
		internal void Free(ChainLoopDetector loopDetector)
		{
			int nextBlock = this.startBlock;
			while (nextBlock != -2)
			{
				int offset = nextBlock;
				loopDetector.Claim(offset);
				nextBlock = this.blockStore.GetNextBlock(offset);
				this.blockStore.SetNextBlock(offset, -1);
			}
			this.startBlock = -2;
		}

		// Token: 0x04000AC0 RID: 2752
		private BlockStore blockStore;

		// Token: 0x04000AC1 RID: 2753
		private int startBlock;

		// Token: 0x04000AC2 RID: 2754
		private MemoryStream outStream;

		// Token: 0x02000204 RID: 516
		public class StreamBlockByteBuffer : MemoryStream
		{
			// Token: 0x0600131F RID: 4895 RVA: 0x00044F52 File Offset: 0x00043152
			protected internal StreamBlockByteBuffer(NPOIFSStream pStream)
			{
				this.pStream = pStream;
				this.loopDetector = pStream.blockStore.GetChainLoopDetector();
				this.prevBlock = -2;
				this.nextBlock = pStream.startBlock;
			}

			// Token: 0x06001320 RID: 4896 RVA: 0x00044F94 File Offset: 0x00043194
			protected void CreateBlockIfNeeded()
			{
				if (this.buffer != null && this.buffer.HasRemaining())
				{
					return;
				}
				int freeBlock = this.nextBlock;
				if (freeBlock == -2)
				{
					freeBlock = this.pStream.blockStore.GetFreeBlock();
					this.loopDetector.Claim(freeBlock);
					this.nextBlock = -2;
					if (this.prevBlock != -2)
					{
						this.pStream.blockStore.SetNextBlock(this.prevBlock, freeBlock);
					}
					this.pStream.blockStore.SetNextBlock(freeBlock, -2);
					if (this.pStream.startBlock == -2)
					{
						this.pStream.startBlock = freeBlock;
					}
				}
				else
				{
					this.loopDetector.Claim(freeBlock);
					this.nextBlock = this.pStream.blockStore.GetNextBlock(freeBlock);
				}
				this.buffer = this.pStream.blockStore.CreateBlockIfNeeded(freeBlock);
				this.prevBlock = freeBlock;
			}

			// Token: 0x06001321 RID: 4897 RVA: 0x0004507A File Offset: 0x0004327A
			public void Write(int b)
			{
				this.oneByte[0] = (byte)(b & 255);
				base.Write(this.oneByte, 0, this.oneByte.Length);
			}

			// Token: 0x06001322 RID: 4898 RVA: 0x000450A4 File Offset: 0x000432A4
			public override void Write(byte[] b, int off, int len)
			{
				if (off < 0 || off > b.Length || len < 0 || off + len > b.Length || off + len < 0)
				{
					throw new IndexOutOfRangeException();
				}
				if (len == 0)
				{
					return;
				}
				do
				{
					this.CreateBlockIfNeeded();
					int num = Math.Min(this.buffer.Remaining(), len);
					this.buffer.Write(b, off, num);
					off += num;
					len -= num;
				}
				while (len > 0);
			}

			// Token: 0x06001323 RID: 4899 RVA: 0x0004510C File Offset: 0x0004330C
			public override void Close()
			{
				NPOIFSStream npoifsstream = new NPOIFSStream(this.pStream.blockStore, this.nextBlock);
				npoifsstream.Free(this.loopDetector);
				this.pStream.blockStore.SetNextBlock(this.prevBlock, -2);
				base.Close();
			}

			// Token: 0x04000AC3 RID: 2755
			private byte[] oneByte = new byte[1];

			// Token: 0x04000AC4 RID: 2756
			private ByteBuffer buffer;

			// Token: 0x04000AC5 RID: 2757
			private ChainLoopDetector loopDetector;

			// Token: 0x04000AC6 RID: 2758
			private int prevBlock;

			// Token: 0x04000AC7 RID: 2759
			private int nextBlock;

			// Token: 0x04000AC8 RID: 2760
			private NPOIFSStream pStream;
		}

		// Token: 0x02000205 RID: 517
		public class StreamBlockByteBufferIterator : IEnumerator<ByteBuffer>, IDisposable, IEnumerator
		{
			// Token: 0x06001324 RID: 4900 RVA: 0x0004515C File Offset: 0x0004335C
			public StreamBlockByteBufferIterator(NPOIFSStream pStream, int firstBlock)
			{
				this.pStream = pStream;
				this.nextBlock = firstBlock;
				try
				{
					this.loopDetector = pStream.blockStore.GetChainLoopDetector();
				}
				catch (IOException ex)
				{
					throw new Exception(ex.Message);
				}
			}

			// Token: 0x06001325 RID: 4901 RVA: 0x000451B0 File Offset: 0x000433B0
			public bool HasNext()
			{
				return this.nextBlock != -2;
			}

			// Token: 0x06001326 RID: 4902 RVA: 0x000451C0 File Offset: 0x000433C0
			public ByteBuffer Next()
			{
				if (this.nextBlock == -2)
				{
					throw new IndexOutOfRangeException("Can't read past the end of the stream");
				}
				ByteBuffer result;
				try
				{
					this.loopDetector.Claim(this.nextBlock);
					ByteBuffer blockAt = this.pStream.blockStore.GetBlockAt(this.nextBlock);
					this.nextBlock = this.pStream.blockStore.GetNextBlock(this.nextBlock);
					result = blockAt;
				}
				catch (IOException ex)
				{
					throw new RuntimeException(ex.Message);
				}
				return result;
			}

			// Token: 0x06001327 RID: 4903 RVA: 0x00045248 File Offset: 0x00043448
			public void Remove()
			{
				throw new NotImplementedException("Unsupported Operations!");
			}

			// Token: 0x1700056D RID: 1389
			// (get) Token: 0x06001328 RID: 4904 RVA: 0x00045254 File Offset: 0x00043454
			public ByteBuffer Current
			{
				get
				{
					return this.current;
				}
			}

			// Token: 0x1700056E RID: 1390
			// (get) Token: 0x06001329 RID: 4905 RVA: 0x0004525C File Offset: 0x0004345C
			object IEnumerator.Current
			{
				get
				{
					return this.current;
				}
			}

			// Token: 0x0600132A RID: 4906 RVA: 0x00045264 File Offset: 0x00043464
			void IEnumerator.Reset()
			{
				throw new NotImplementedException();
			}

			// Token: 0x0600132B RID: 4907 RVA: 0x0004526C File Offset: 0x0004346C
			bool IEnumerator.MoveNext()
			{
				if (this.nextBlock == -2)
				{
					return false;
				}
				bool result;
				try
				{
					this.loopDetector.Claim(this.nextBlock);
					this.current = this.pStream.blockStore.GetBlockAt(this.nextBlock);
					this.nextBlock = this.pStream.blockStore.GetNextBlock(this.nextBlock);
					result = true;
				}
				catch (IOException)
				{
					result = false;
				}
				return result;
			}

			// Token: 0x0600132C RID: 4908 RVA: 0x000452E8 File Offset: 0x000434E8
			public void Dispose()
			{
			}

			// Token: 0x04000AC9 RID: 2761
			private ChainLoopDetector loopDetector;

			// Token: 0x04000ACA RID: 2762
			private int nextBlock;

			// Token: 0x04000ACB RID: 2763
			private ByteBuffer current;

			// Token: 0x04000ACC RID: 2764
			private NPOIFSStream pStream;
		}
	}
}
