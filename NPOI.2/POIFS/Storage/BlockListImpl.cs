using System;
using System.IO;

namespace NPOI.POIFS.Storage
{
	// Token: 0x0200028F RID: 655
	public class BlockListImpl : BlockList
	{
		// Token: 0x060017BD RID: 6077 RVA: 0x00042B12 File Offset: 0x00040D12
		public BlockListImpl()
		{
			this._blocks = new ListManagedBlock[0];
			this._bat = null;
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x00042B2D File Offset: 0x00040D2D
		public virtual void SetBlocks(ref ListManagedBlock[] blocks)
		{
			this._blocks = blocks;
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x00042B37 File Offset: 0x00040D37
		public virtual void Zap(int index)
		{
			if (index >= 0 && index < this._blocks.Length)
			{
				this._blocks[index] = null;
			}
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x00042B54 File Offset: 0x00040D54
		public virtual ListManagedBlock Remove(int index)
		{
			ListManagedBlock listManagedBlock = null;
			try
			{
				listManagedBlock = this._blocks[index];
				if (listManagedBlock == null)
				{
					throw new IOException("block[ " + index + " ] already removed");
				}
				this._blocks[index] = null;
			}
			catch (IndexOutOfRangeException)
			{
				throw new IOException(string.Concat(new object[]
				{
					"Cannot remove block[ ",
					index,
					" ]; out of range[ 0 - ",
					this._blocks.Length - 1,
					" ]"
				}));
			}
			return listManagedBlock;
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x00042BF0 File Offset: 0x00040DF0
		public virtual ListManagedBlock[] FetchBlocks(int startBlock, int headerPropertiesStartBlock)
		{
			if (this._bat == null)
			{
				throw new IOException("Improperly initialized list: no block allocation table provided");
			}
			return this._bat.FetchBlocks(startBlock, headerPropertiesStartBlock, this);
		}

		// Token: 0x170006B1 RID: 1713
		// (set) Token: 0x060017C2 RID: 6082 RVA: 0x00042C13 File Offset: 0x00040E13
		public BlockAllocationTableReader BAT
		{
			set
			{
				if (this._bat != null)
				{
					throw new IOException("Attempt to replace existing BlockAllocationTable");
				}
				this._bat = value;
			}
		}

		// Token: 0x04000B5A RID: 2906
		private ListManagedBlock[] _blocks;

		// Token: 0x04000B5B RID: 2907
		private BlockAllocationTableReader _bat;
	}
}
