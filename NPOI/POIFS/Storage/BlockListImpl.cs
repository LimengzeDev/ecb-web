using System;
using System.IO;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000327 RID: 807
	public class BlockListImpl : BlockList
	{
		// Token: 0x06001E8F RID: 7823 RVA: 0x0006A009 File Offset: 0x00068209
		public BlockListImpl()
		{
			this._blocks = new ListManagedBlock[0];
			this._bat = null;
		}

		// Token: 0x06001E90 RID: 7824 RVA: 0x0006A024 File Offset: 0x00068224
		public virtual void SetBlocks(ListManagedBlock[] blocks)
		{
			this._blocks = blocks;
		}

		// Token: 0x06001E91 RID: 7825 RVA: 0x0006A02D File Offset: 0x0006822D
		public virtual void Zap(int index)
		{
			if (index >= 0 && index < this._blocks.Length)
			{
				this._blocks[index] = null;
			}
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x0006A047 File Offset: 0x00068247
		protected ListManagedBlock Get(int index)
		{
			return this._blocks[index];
		}

		// Token: 0x06001E93 RID: 7827 RVA: 0x0006A054 File Offset: 0x00068254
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

		// Token: 0x06001E94 RID: 7828 RVA: 0x0006A0F0 File Offset: 0x000682F0
		public virtual ListManagedBlock[] FetchBlocks(int startBlock, int headerPropertiesStartBlock)
		{
			if (this._bat == null)
			{
				throw new IOException("Improperly initialized list: no block allocation table provided");
			}
			return this._bat.FetchBlocks(startBlock, headerPropertiesStartBlock, this);
		}

		// Token: 0x170008EF RID: 2287
		// (set) Token: 0x06001E95 RID: 7829 RVA: 0x0006A113 File Offset: 0x00068313
		public virtual BlockAllocationTableReader BAT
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

		// Token: 0x06001E96 RID: 7830 RVA: 0x0006A12F File Offset: 0x0006832F
		public virtual int BlockCount()
		{
			return this._blocks.Length;
		}

		// Token: 0x06001E97 RID: 7831 RVA: 0x0006A13C File Offset: 0x0006833C
		protected int RemainingBlocks()
		{
			int num = 0;
			for (int i = 0; i < this._blocks.Length; i++)
			{
				if (this._blocks[i] != null)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x04001111 RID: 4369
		private ListManagedBlock[] _blocks;

		// Token: 0x04001112 RID: 4370
		private BlockAllocationTableReader _bat;
	}
}
