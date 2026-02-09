using System;
using System.Collections;
using System.IO;
using NPOI.POIFS.FileSystem;
using NPOI.POIFS.Properties;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000320 RID: 800
	public class SmallBlockTableWriter : BlockWritable, BATManaged
	{
		// Token: 0x06001D89 RID: 7561 RVA: 0x00054740 File Offset: 0x00052940
		public SmallBlockTableWriter(IList documents, RootProperty root)
		{
			this._sbat = new BlockAllocationTableWriter();
			this._small_blocks = new ArrayList();
			this._root = root;
			foreach (object obj in documents)
			{
				POIFSDocument poifsdocument = (POIFSDocument)obj;
				BlockWritable[] smallBlocks = poifsdocument.SmallBlocks;
				if (smallBlocks.Length != 0)
				{
					poifsdocument.StartBlock = this._sbat.AllocateSpace(smallBlocks.Length);
					for (int i = 0; i < smallBlocks.Length; i++)
					{
						this._small_blocks.Add(smallBlocks[i]);
					}
				}
				else
				{
					poifsdocument.StartBlock = -2;
				}
			}
			this._sbat.SimpleCreateBlocks();
			this._root.Size = this._small_blocks.Count;
			this._big_block_count = SmallDocumentBlock.Fill(this._small_blocks);
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06001D8A RID: 7562 RVA: 0x00054806 File Offset: 0x00052A06
		public int SBATBlockCount
		{
			get
			{
				return (this._big_block_count + 15) / 16;
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06001D8B RID: 7563 RVA: 0x00054814 File Offset: 0x00052A14
		public BlockAllocationTableWriter SBAT
		{
			get
			{
				return this._sbat;
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06001D8C RID: 7564 RVA: 0x0005481C File Offset: 0x00052A1C
		public int CountBlocks
		{
			get
			{
				return this._big_block_count;
			}
		}

		// Token: 0x17000877 RID: 2167
		// (set) Token: 0x06001D8D RID: 7565 RVA: 0x00054824 File Offset: 0x00052A24
		public int StartBlock
		{
			set
			{
				this._root.StartBlock = value;
			}
		}

		// Token: 0x06001D8E RID: 7566 RVA: 0x00054834 File Offset: 0x00052A34
		public void WriteBlocks(Stream stream)
		{
			foreach (object obj in this._small_blocks)
			{
				((BlockWritable)obj).WriteBlocks(stream);
			}
		}

		// Token: 0x04000E02 RID: 3586
		private BlockAllocationTableWriter _sbat;

		// Token: 0x04000E03 RID: 3587
		private IList _small_blocks;

		// Token: 0x04000E04 RID: 3588
		private int _big_block_count;

		// Token: 0x04000E05 RID: 3589
		private RootProperty _root;
	}
}
