using System;
using System.Collections;
using System.IO;
using NPOI.POIFS.Common;
using NPOI.POIFS.FileSystem;
using NPOI.POIFS.Properties;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000332 RID: 818
	public class SmallBlockTableWriter : BlockWritable, BATManaged
	{
		// Token: 0x06001EDA RID: 7898 RVA: 0x0006AFBC File Offset: 0x000691BC
		public SmallBlockTableWriter(POIFSBigBlockSize bigBlockSize, IList documents, RootProperty root)
		{
			this._sbat = new BlockAllocationTableWriter(bigBlockSize);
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
			this._big_block_count = SmallDocumentBlock.Fill(bigBlockSize, this._small_blocks);
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06001EDB RID: 7899 RVA: 0x0006B084 File Offset: 0x00069284
		public int SBATBlockCount
		{
			get
			{
				return (this._big_block_count + 15) / 16;
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06001EDC RID: 7900 RVA: 0x0006B092 File Offset: 0x00069292
		public BlockAllocationTableWriter SBAT
		{
			get
			{
				return this._sbat;
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06001EDD RID: 7901 RVA: 0x0006B09A File Offset: 0x0006929A
		public int CountBlocks
		{
			get
			{
				return this._big_block_count;
			}
		}

		// Token: 0x17000907 RID: 2311
		// (set) Token: 0x06001EDE RID: 7902 RVA: 0x0006B0A2 File Offset: 0x000692A2
		public int StartBlock
		{
			set
			{
				this._root.StartBlock = value;
			}
		}

		// Token: 0x06001EDF RID: 7903 RVA: 0x0006B0B0 File Offset: 0x000692B0
		public void WriteBlocks(Stream stream)
		{
			foreach (object obj in this._small_blocks)
			{
				((BlockWritable)obj).WriteBlocks(stream);
			}
		}

		// Token: 0x04001127 RID: 4391
		private BlockAllocationTableWriter _sbat;

		// Token: 0x04001128 RID: 4392
		private IList _small_blocks;

		// Token: 0x04001129 RID: 4393
		private int _big_block_count;

		// Token: 0x0400112A RID: 4394
		private RootProperty _root;
	}
}
