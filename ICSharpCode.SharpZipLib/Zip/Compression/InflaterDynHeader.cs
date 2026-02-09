using System;
using ICSharpCode.SharpZipLib.Zip.Compression.Streams;

namespace ICSharpCode.SharpZipLib.Zip.Compression
{
	// Token: 0x02000045 RID: 69
	internal class InflaterDynHeader
	{
		// Token: 0x060002D0 RID: 720 RVA: 0x00011070 File Offset: 0x00010070
		public bool Decode(StreamManipulator input)
		{
			for (;;)
			{
				switch (this.mode)
				{
				case 0:
					this.lnum = input.PeekBits(5);
					if (this.lnum < 0)
					{
						return false;
					}
					this.lnum += 257;
					input.DropBits(5);
					this.mode = 1;
					goto IL_61;
				case 1:
					goto IL_61;
				case 2:
					goto IL_B9;
				case 3:
					break;
				case 4:
					goto IL_1A8;
				case 5:
					goto IL_1EE;
				default:
					continue;
				}
				IL_13B:
				while (this.ptr < this.blnum)
				{
					int num = input.PeekBits(3);
					if (num < 0)
					{
						return false;
					}
					input.DropBits(3);
					this.blLens[InflaterDynHeader.BL_ORDER[this.ptr]] = (byte)num;
					this.ptr++;
				}
				this.blTree = new InflaterHuffmanTree(this.blLens);
				this.blLens = null;
				this.ptr = 0;
				this.mode = 4;
				IL_1A8:
				int symbol;
				while (((symbol = this.blTree.GetSymbol(input)) & -16) == 0)
				{
					this.litdistLens[this.ptr++] = (this.lastLen = (byte)symbol);
					if (this.ptr == this.num)
					{
						return true;
					}
				}
				if (symbol < 0)
				{
					return false;
				}
				if (symbol >= 17)
				{
					this.lastLen = 0;
				}
				else if (this.ptr == 0)
				{
					goto Block_10;
				}
				this.repSymbol = symbol - 16;
				this.mode = 5;
				IL_1EE:
				int bitCount = InflaterDynHeader.repBits[this.repSymbol];
				int num2 = input.PeekBits(bitCount);
				if (num2 < 0)
				{
					return false;
				}
				input.DropBits(bitCount);
				num2 += InflaterDynHeader.repMin[this.repSymbol];
				if (this.ptr + num2 > this.num)
				{
					goto Block_12;
				}
				while (num2-- > 0)
				{
					this.litdistLens[this.ptr++] = this.lastLen;
				}
				if (this.ptr == this.num)
				{
					return true;
				}
				this.mode = 4;
				continue;
				IL_B9:
				this.blnum = input.PeekBits(4);
				if (this.blnum < 0)
				{
					return false;
				}
				this.blnum += 4;
				input.DropBits(4);
				this.blLens = new byte[19];
				this.ptr = 0;
				this.mode = 3;
				goto IL_13B;
				IL_61:
				this.dnum = input.PeekBits(5);
				if (this.dnum < 0)
				{
					return false;
				}
				this.dnum++;
				input.DropBits(5);
				this.num = this.lnum + this.dnum;
				this.litdistLens = new byte[this.num];
				this.mode = 2;
				goto IL_B9;
			}
			return false;
			Block_10:
			throw new SharpZipBaseException();
			Block_12:
			throw new SharpZipBaseException();
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x000112F8 File Offset: 0x000102F8
		public InflaterHuffmanTree BuildLitLenTree()
		{
			byte[] array = new byte[this.lnum];
			Array.Copy(this.litdistLens, 0, array, 0, this.lnum);
			return new InflaterHuffmanTree(array);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0001132C File Offset: 0x0001032C
		public InflaterHuffmanTree BuildDistTree()
		{
			byte[] array = new byte[this.dnum];
			Array.Copy(this.litdistLens, this.lnum, array, 0, this.dnum);
			return new InflaterHuffmanTree(array);
		}

		// Token: 0x040001D5 RID: 469
		private const int LNUM = 0;

		// Token: 0x040001D6 RID: 470
		private const int DNUM = 1;

		// Token: 0x040001D7 RID: 471
		private const int BLNUM = 2;

		// Token: 0x040001D8 RID: 472
		private const int BLLENS = 3;

		// Token: 0x040001D9 RID: 473
		private const int LENS = 4;

		// Token: 0x040001DA RID: 474
		private const int REPS = 5;

		// Token: 0x040001DB RID: 475
		private static readonly int[] repMin = new int[]
		{
			3,
			3,
			11
		};

		// Token: 0x040001DC RID: 476
		private static readonly int[] repBits = new int[]
		{
			2,
			3,
			7
		};

		// Token: 0x040001DD RID: 477
		private static readonly int[] BL_ORDER = new int[]
		{
			16,
			17,
			18,
			0,
			8,
			7,
			9,
			6,
			10,
			5,
			11,
			4,
			12,
			3,
			13,
			2,
			14,
			1,
			15
		};

		// Token: 0x040001DE RID: 478
		private byte[] blLens;

		// Token: 0x040001DF RID: 479
		private byte[] litdistLens;

		// Token: 0x040001E0 RID: 480
		private InflaterHuffmanTree blTree;

		// Token: 0x040001E1 RID: 481
		private int mode;

		// Token: 0x040001E2 RID: 482
		private int lnum;

		// Token: 0x040001E3 RID: 483
		private int dnum;

		// Token: 0x040001E4 RID: 484
		private int blnum;

		// Token: 0x040001E5 RID: 485
		private int num;

		// Token: 0x040001E6 RID: 486
		private int repSymbol;

		// Token: 0x040001E7 RID: 487
		private byte lastLen;

		// Token: 0x040001E8 RID: 488
		private int ptr;
	}
}
