using System;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.Common;
using NPOI.POIFS.FileSystem;
using NPOI.Util;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000325 RID: 805
	public class BlockAllocationTableWriter : BlockWritable, BATManaged
	{
		// Token: 0x06001E80 RID: 7808 RVA: 0x00069EA7 File Offset: 0x000680A7
		public BlockAllocationTableWriter(POIFSBigBlockSize bigBlockSize)
		{
			this._start_block = -2;
			this._entries = new List<int>(BlockAllocationTableWriter._default_size);
			this._blocks = new BATBlock[0];
			this._bigBlockSize = bigBlockSize;
		}

		// Token: 0x06001E81 RID: 7809 RVA: 0x00069EDC File Offset: 0x000680DC
		public int CreateBlocks()
		{
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				int num3 = BATBlock.CalculateStorageRequirements(this._bigBlockSize, num2 + num + this._entries.Count);
				int num4 = HeaderBlockWriter.CalculateXBATStorageRequirements(this._bigBlockSize, num3);
				if (num2 == num3 && num == num4)
				{
					break;
				}
				num2 = num3;
				num = num4;
			}
			int result = this.AllocateSpace(num2);
			this.AllocateSpace(num);
			this.SimpleCreateBlocks();
			return result;
		}

		// Token: 0x06001E82 RID: 7810 RVA: 0x00069F3C File Offset: 0x0006813C
		public int AllocateSpace(int blockCount)
		{
			int count = this._entries.Count;
			if (blockCount > 0)
			{
				int num = blockCount - 1;
				int num2 = count + 1;
				for (int i = 0; i < num; i++)
				{
					this._entries.Add(num2++);
				}
				this._entries.Add(-2);
			}
			return count;
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06001E83 RID: 7811 RVA: 0x00069F8B File Offset: 0x0006818B
		// (set) Token: 0x06001E84 RID: 7812 RVA: 0x00069F93 File Offset: 0x00068193
		public int StartBlock
		{
			get
			{
				return this._start_block;
			}
			set
			{
				this._start_block = value;
			}
		}

		// Token: 0x06001E85 RID: 7813 RVA: 0x00069F9C File Offset: 0x0006819C
		internal void SimpleCreateBlocks()
		{
			this._blocks = BATBlock.CreateBATBlocks(this._bigBlockSize, this._entries.ToArray());
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x00069FBC File Offset: 0x000681BC
		public void WriteBlocks(Stream stream)
		{
			for (int i = 0; i < this._blocks.Length; i++)
			{
				this._blocks[i].WriteBlocks(stream);
			}
		}

		// Token: 0x06001E87 RID: 7815 RVA: 0x00069FEA File Offset: 0x000681EA
		public static void WriteBlock(BATBlock bat, ByteBuffer block)
		{
			bat.WriteData(block);
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06001E88 RID: 7816 RVA: 0x00069FF3 File Offset: 0x000681F3
		public int CountBlocks
		{
			get
			{
				return this._blocks.Length;
			}
		}

		// Token: 0x0400110C RID: 4364
		private List<int> _entries;

		// Token: 0x0400110D RID: 4365
		private BATBlock[] _blocks;

		// Token: 0x0400110E RID: 4366
		private int _start_block;

		// Token: 0x0400110F RID: 4367
		private POIFSBigBlockSize _bigBlockSize;

		// Token: 0x04001110 RID: 4368
		private static int _default_size = 128;
	}
}
