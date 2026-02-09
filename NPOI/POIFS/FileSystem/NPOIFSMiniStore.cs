using System;
using System.Collections.Generic;
using NPOI.POIFS.Properties;
using NPOI.POIFS.Storage;
using NPOI.Util;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000202 RID: 514
	public class NPOIFSMiniStore : BlockStore
	{
		// Token: 0x0600130B RID: 4875 RVA: 0x00044A4E File Offset: 0x00042C4E
		public NPOIFSMiniStore(NPOIFSFileSystem filesystem, RootProperty root, List<BATBlock> sbats, HeaderBlock header)
		{
			this._filesystem = filesystem;
			this._sbat_blocks = sbats;
			this._header = header;
			this._root = root;
			this._mini_stream = new NPOIFSStream(filesystem, root.StartBlock);
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x00044A88 File Offset: 0x00042C88
		public override ByteBuffer GetBlockAt(int offset)
		{
			int num = offset * 64;
			int num2 = num / this._filesystem.GetBigBlockSize();
			int num3 = num % this._filesystem.GetBigBlockSize();
			NPOIFSStream.StreamBlockByteBufferIterator streamBlockByteBufferIterator = this._mini_stream.GetBlockIterator() as NPOIFSStream.StreamBlockByteBufferIterator;
			for (int i = 0; i < num2; i++)
			{
				streamBlockByteBufferIterator.Next();
			}
			ByteBuffer byteBuffer = streamBlockByteBufferIterator.Next();
			if (byteBuffer == null)
			{
				throw new IndexOutOfRangeException("Big block " + num2 + " outside stream");
			}
			byteBuffer.Position += num3;
			ByteBuffer byteBuffer2 = byteBuffer.Slice();
			byteBuffer2.Limit = 64;
			return byteBuffer2;
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x00044B2C File Offset: 0x00042D2C
		public override ByteBuffer CreateBlockIfNeeded(int offset)
		{
			bool flag = false;
			if (this._mini_stream.GetStartBlock() == -2)
			{
				flag = true;
			}
			if (!flag)
			{
				try
				{
					return this.GetBlockAt(offset);
				}
				catch (IndexOutOfRangeException)
				{
				}
			}
			int freeBlock = this._filesystem.GetFreeBlock();
			this._filesystem.CreateBlockIfNeeded(freeBlock);
			if (flag)
			{
				this._filesystem.PropertyTable.Root.StartBlock = freeBlock;
				this._mini_stream = new NPOIFSStream(this._filesystem, freeBlock);
			}
			else
			{
				ChainLoopDetector chainLoopDetector = this._filesystem.GetChainLoopDetector();
				int offset2 = this._mini_stream.GetStartBlock();
				for (;;)
				{
					chainLoopDetector.Claim(offset2);
					int nextBlock = this._filesystem.GetNextBlock(offset2);
					if (nextBlock == -2)
					{
						break;
					}
					offset2 = nextBlock;
				}
				this._filesystem.SetNextBlock(offset2, freeBlock);
			}
			this._filesystem.SetNextBlock(freeBlock, -2);
			return this.CreateBlockIfNeeded(offset);
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x00044C14 File Offset: 0x00042E14
		public override BATBlockAndIndex GetBATBlockAndIndex(int offset)
		{
			return BATBlock.GetSBATBlockAndIndex(offset, this._header, this._sbat_blocks);
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x00044C28 File Offset: 0x00042E28
		public override int GetNextBlock(int offset)
		{
			BATBlockAndIndex batblockAndIndex = this.GetBATBlockAndIndex(offset);
			return batblockAndIndex.Block.GetValueAt(batblockAndIndex.Index);
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x00044C50 File Offset: 0x00042E50
		public override void SetNextBlock(int offset, int nextBlock)
		{
			BATBlockAndIndex batblockAndIndex = this.GetBATBlockAndIndex(offset);
			batblockAndIndex.Block.SetValueAt(batblockAndIndex.Index, nextBlock);
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x00044C78 File Offset: 0x00042E78
		public override int GetFreeBlock()
		{
			int batentriesPerBlock = this._filesystem.GetBigBlockSizeDetails().GetBATEntriesPerBlock();
			int num = 0;
			for (int i = 0; i < this._sbat_blocks.Count; i++)
			{
				BATBlock batblock = this._sbat_blocks[i];
				if (batblock.HasFreeSectors)
				{
					for (int j = 0; j < batentriesPerBlock; j++)
					{
						int valueAt = batblock.GetValueAt(j);
						if (valueAt == -1)
						{
							return num + j;
						}
					}
				}
				num += batentriesPerBlock;
			}
			BATBlock batblock2 = BATBlock.CreateEmptyBATBlock(this._filesystem.GetBigBlockSizeDetails(), false);
			int freeBlock = this._filesystem.GetFreeBlock();
			batblock2.OurBlockIndex = freeBlock;
			if (this._header.SBATCount == 0)
			{
				this._header.SBATStart = freeBlock;
				this._header.SBATBlockCount = 1;
			}
			else
			{
				ChainLoopDetector chainLoopDetector = this._filesystem.GetChainLoopDetector();
				int offset = this._header.SBATStart;
				for (;;)
				{
					chainLoopDetector.Claim(offset);
					int nextBlock = this._filesystem.GetNextBlock(offset);
					if (nextBlock == -2)
					{
						break;
					}
					offset = nextBlock;
				}
				this._filesystem.SetNextBlock(offset, freeBlock);
				this._header.SBATBlockCount = this._header.SBATCount + 1;
			}
			this._filesystem.SetNextBlock(freeBlock, -2);
			this._sbat_blocks.Add(batblock2);
			return num;
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x00044DBE File Offset: 0x00042FBE
		public override ChainLoopDetector GetChainLoopDetector()
		{
			return new ChainLoopDetector((long)this._root.Size, this);
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x00044DD2 File Offset: 0x00042FD2
		public override int GetBlockStoreBlockSize()
		{
			return 64;
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x00044DD8 File Offset: 0x00042FD8
		public void SyncWithDataSource()
		{
			foreach (BATBlock batblock in this._sbat_blocks)
			{
				ByteBuffer blockAt = this._filesystem.GetBlockAt(batblock.OurBlockIndex);
				BlockAllocationTableWriter.WriteBlock(batblock, blockAt);
			}
		}

		// Token: 0x04000ABB RID: 2747
		private NPOIFSFileSystem _filesystem;

		// Token: 0x04000ABC RID: 2748
		private NPOIFSStream _mini_stream;

		// Token: 0x04000ABD RID: 2749
		private List<BATBlock> _sbat_blocks;

		// Token: 0x04000ABE RID: 2750
		private HeaderBlock _header;

		// Token: 0x04000ABF RID: 2751
		private RootProperty _root;
	}
}
