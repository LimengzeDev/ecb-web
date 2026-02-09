using System;
using System.IO;
using NPOI.POIFS.Common;
using NPOI.Util;

namespace NPOI.POIFS.Storage
{
	// Token: 0x0200032B RID: 811
	public class HeaderBlockWriter : HeaderBlockConstants, BlockWritable
	{
		// Token: 0x06001EB9 RID: 7865 RVA: 0x0006AAD1 File Offset: 0x00068CD1
		public HeaderBlockWriter(POIFSBigBlockSize bigBlockSize)
		{
			this._header_block = new HeaderBlock(bigBlockSize);
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x0006AAE5 File Offset: 0x00068CE5
		public HeaderBlockWriter(HeaderBlock headerBlock)
		{
			this._header_block = headerBlock;
		}

		// Token: 0x06001EBB RID: 7867 RVA: 0x0006AAF4 File Offset: 0x00068CF4
		public BATBlock[] SetBATBlocks(int blockCount, int startBlock)
		{
			POIFSBigBlockSize bigBlockSize = this._header_block.BigBlockSize;
			this._header_block.BATCount = blockCount;
			int num = Math.Min(blockCount, 109);
			int[] array = new int[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = startBlock + i;
			}
			this._header_block.BATArray = array;
			BATBlock[] array3;
			if (blockCount > 109)
			{
				int num2 = blockCount - 109;
				int[] array2 = new int[num2];
				for (int j = 0; j < num2; j++)
				{
					array2[j] = startBlock + j + 109;
				}
				array3 = BATBlock.CreateXBATBlocks(bigBlockSize, array2, startBlock + blockCount);
				this._header_block.XBATStart = startBlock + blockCount;
			}
			else
			{
				array3 = BATBlock.CreateXBATBlocks(bigBlockSize, new int[0], 0);
				this._header_block.XBATStart = -2;
			}
			this._header_block.XBATCount = array3.Length;
			return array3;
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06001EBC RID: 7868 RVA: 0x0006ABC4 File Offset: 0x00068DC4
		// (set) Token: 0x06001EBD RID: 7869 RVA: 0x0006ABD1 File Offset: 0x00068DD1
		public int PropertyStart
		{
			get
			{
				return this._header_block.PropertyStart;
			}
			set
			{
				this._header_block.PropertyStart = value;
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06001EBE RID: 7870 RVA: 0x0006ABDF File Offset: 0x00068DDF
		// (set) Token: 0x06001EBF RID: 7871 RVA: 0x0006ABEC File Offset: 0x00068DEC
		public int SBAStart
		{
			get
			{
				return this._header_block.SBATStart;
			}
			set
			{
				this._header_block.SBATStart = value;
			}
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06001EC0 RID: 7872 RVA: 0x0006ABFA File Offset: 0x00068DFA
		// (set) Token: 0x06001EC1 RID: 7873 RVA: 0x0006AC07 File Offset: 0x00068E07
		public int SBATStart
		{
			get
			{
				return this._header_block.SBATStart;
			}
			set
			{
				this._header_block.SBATStart = value;
			}
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06001EC2 RID: 7874 RVA: 0x0006AC15 File Offset: 0x00068E15
		// (set) Token: 0x06001EC3 RID: 7875 RVA: 0x0006AC22 File Offset: 0x00068E22
		public int SBATBlockCount
		{
			get
			{
				return this._header_block.SBATBlockCount;
			}
			set
			{
				this._header_block.SBATBlockCount = value;
			}
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x0006AC30 File Offset: 0x00068E30
		public static int CalculateXBATStorageRequirements(POIFSBigBlockSize bigBlockSize, int blockCount)
		{
			if (blockCount <= 109)
			{
				return 0;
			}
			return BATBlock.CalculateXBATStorageRequirements(bigBlockSize, blockCount - 109);
		}

		// Token: 0x06001EC5 RID: 7877 RVA: 0x0006AC44 File Offset: 0x00068E44
		public void WriteBlocks(Stream stream)
		{
			try
			{
				this._header_block.WriteData(stream);
			}
			catch (IOException ex)
			{
				throw ex;
			}
		}

		// Token: 0x06001EC6 RID: 7878 RVA: 0x0006AC74 File Offset: 0x00068E74
		public void WriteBlock(ByteBuffer block)
		{
			MemoryStream memoryStream = new MemoryStream(this._header_block.BigBlockSize.GetBigBlockSize());
			this._header_block.WriteData(memoryStream);
			block.Write(memoryStream.ToArray());
		}

		// Token: 0x06001EC7 RID: 7879 RVA: 0x0006ACB0 File Offset: 0x00068EB0
		public void WriteBlock(byte[] block)
		{
			MemoryStream memoryStream = new MemoryStream(this._header_block.BigBlockSize.GetBigBlockSize());
			this._header_block.WriteData(memoryStream);
			byte[] array = memoryStream.ToArray();
			Array.Copy(array, 0, block, 0, array.Length);
		}

		// Token: 0x04001121 RID: 4385
		private HeaderBlock _header_block;
	}
}
