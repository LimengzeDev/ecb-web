using System;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.FileSystem;

namespace NPOI.POIFS.Storage
{
	// Token: 0x0200034B RID: 843
	public class BlockAllocationTableWriter : BlockWritable, BATManaged
	{
		// Token: 0x06001FA6 RID: 8102 RVA: 0x0005BADB File Offset: 0x00059CDB
		public BlockAllocationTableWriter()
		{
			this._start_block = -2;
			this._entries = new List<int>();
			this._blocks = new BATBlock[0];
		}

		// Token: 0x06001FA7 RID: 8103 RVA: 0x0005BB04 File Offset: 0x00059D04
		public int CreateBlocks()
		{
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				int num3 = BATBlock.CalculateStorageRequirements(num2 + num + this._entries.Count);
				int num4 = HeaderBlockWriter.CalculateXBATStorageRequirements(num3);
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

		// Token: 0x06001FA8 RID: 8104 RVA: 0x0005BB58 File Offset: 0x00059D58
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

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x06001FA9 RID: 8105 RVA: 0x0005BBA7 File Offset: 0x00059DA7
		// (set) Token: 0x06001FAA RID: 8106 RVA: 0x0005BBAF File Offset: 0x00059DAF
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

		// Token: 0x06001FAB RID: 8107 RVA: 0x0005BBB8 File Offset: 0x00059DB8
		internal void SimpleCreateBlocks()
		{
			this._blocks = BATBlock.CreateBATBlocks(this._entries.ToArray());
		}

		// Token: 0x06001FAC RID: 8108 RVA: 0x0005BBD0 File Offset: 0x00059DD0
		public void WriteBlocks(Stream stream)
		{
			for (int i = 0; i < this._blocks.Length; i++)
			{
				this._blocks[i].WriteBlocks(stream);
			}
		}

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x06001FAD RID: 8109 RVA: 0x0005BBFE File Offset: 0x00059DFE
		public int CountBlocks
		{
			get
			{
				return this._blocks.Length;
			}
		}

		// Token: 0x04000F58 RID: 3928
		private List<int> _entries;

		// Token: 0x04000F59 RID: 3929
		private BATBlock[] _blocks;

		// Token: 0x04000F5A RID: 3930
		private int _start_block;
	}
}
