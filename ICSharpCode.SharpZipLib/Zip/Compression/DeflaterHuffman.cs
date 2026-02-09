using System;

namespace ICSharpCode.SharpZipLib.Zip.Compression
{
	// Token: 0x02000040 RID: 64
	public class DeflaterHuffman
	{
		// Token: 0x06000292 RID: 658 RVA: 0x0000F0A8 File Offset: 0x0000E0A8
		static DeflaterHuffman()
		{
			int i = 0;
			while (i < 144)
			{
				DeflaterHuffman.staticLCodes[i] = DeflaterHuffman.BitReverse(48 + i << 8);
				DeflaterHuffman.staticLLength[i++] = 8;
			}
			while (i < 256)
			{
				DeflaterHuffman.staticLCodes[i] = DeflaterHuffman.BitReverse(256 + i << 7);
				DeflaterHuffman.staticLLength[i++] = 9;
			}
			while (i < 280)
			{
				DeflaterHuffman.staticLCodes[i] = DeflaterHuffman.BitReverse(-256 + i << 9);
				DeflaterHuffman.staticLLength[i++] = 7;
			}
			while (i < 286)
			{
				DeflaterHuffman.staticLCodes[i] = DeflaterHuffman.BitReverse(-88 + i << 8);
				DeflaterHuffman.staticLLength[i++] = 8;
			}
			DeflaterHuffman.staticDCodes = new short[30];
			DeflaterHuffman.staticDLength = new byte[30];
			for (i = 0; i < 30; i++)
			{
				DeflaterHuffman.staticDCodes[i] = DeflaterHuffman.BitReverse(i << 11);
				DeflaterHuffman.staticDLength[i] = 5;
			}
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000F1E8 File Offset: 0x0000E1E8
		public DeflaterHuffman(DeflaterPending pending)
		{
			this.pending = pending;
			this.literalTree = new DeflaterHuffman.Tree(this, 286, 257, 15);
			this.distTree = new DeflaterHuffman.Tree(this, 30, 1, 15);
			this.blTree = new DeflaterHuffman.Tree(this, 19, 4, 7);
			this.d_buf = new short[16384];
			this.l_buf = new byte[16384];
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000F25C File Offset: 0x0000E25C
		public void Reset()
		{
			this.last_lit = 0;
			this.extra_bits = 0;
			this.literalTree.Reset();
			this.distTree.Reset();
			this.blTree.Reset();
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000F298 File Offset: 0x0000E298
		public void SendAllTrees(int blTreeCodes)
		{
			this.blTree.BuildCodes();
			this.literalTree.BuildCodes();
			this.distTree.BuildCodes();
			this.pending.WriteBits(this.literalTree.numCodes - 257, 5);
			this.pending.WriteBits(this.distTree.numCodes - 1, 5);
			this.pending.WriteBits(blTreeCodes - 4, 4);
			for (int i = 0; i < blTreeCodes; i++)
			{
				this.pending.WriteBits((int)this.blTree.length[DeflaterHuffman.BL_ORDER[i]], 3);
			}
			this.literalTree.WriteTree(this.blTree);
			this.distTree.WriteTree(this.blTree);
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000F358 File Offset: 0x0000E358
		public void CompressBlock()
		{
			for (int i = 0; i < this.last_lit; i++)
			{
				int num = (int)(this.l_buf[i] & byte.MaxValue);
				int num2 = (int)this.d_buf[i];
				if (num2-- != 0)
				{
					int num3 = DeflaterHuffman.Lcode(num);
					this.literalTree.WriteSymbol(num3);
					int num4 = (num3 - 261) / 4;
					if (num4 > 0 && num4 <= 5)
					{
						this.pending.WriteBits(num & (1 << num4) - 1, num4);
					}
					int num5 = DeflaterHuffman.Dcode(num2);
					this.distTree.WriteSymbol(num5);
					num4 = num5 / 2 - 1;
					if (num4 > 0)
					{
						this.pending.WriteBits(num2 & (1 << num4) - 1, num4);
					}
				}
				else
				{
					this.literalTree.WriteSymbol(num);
				}
			}
			this.literalTree.WriteSymbol(256);
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000F434 File Offset: 0x0000E434
		public void FlushStoredBlock(byte[] stored, int storedOffset, int storedLength, bool lastBlock)
		{
			this.pending.WriteBits(lastBlock ? 1 : 0, 3);
			this.pending.AlignToByte();
			this.pending.WriteShort(storedLength);
			this.pending.WriteShort(~storedLength);
			this.pending.WriteBlock(stored, storedOffset, storedLength);
			this.Reset();
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000F490 File Offset: 0x0000E490
		public void FlushBlock(byte[] stored, int storedOffset, int storedLength, bool lastBlock)
		{
			short[] freqs;
			(freqs = this.literalTree.freqs)[256] = freqs[256] + 1;
			this.literalTree.BuildTree();
			this.distTree.BuildTree();
			this.literalTree.CalcBLFreq(this.blTree);
			this.distTree.CalcBLFreq(this.blTree);
			this.blTree.BuildTree();
			int num = 4;
			for (int i = 18; i > num; i--)
			{
				if (this.blTree.length[DeflaterHuffman.BL_ORDER[i]] > 0)
				{
					num = i + 1;
				}
			}
			int num2 = 14 + num * 3 + this.blTree.GetEncodedLength() + this.literalTree.GetEncodedLength() + this.distTree.GetEncodedLength() + this.extra_bits;
			int num3 = this.extra_bits;
			for (int j = 0; j < 286; j++)
			{
				num3 += (int)(this.literalTree.freqs[j] * (short)DeflaterHuffman.staticLLength[j]);
			}
			for (int k = 0; k < 30; k++)
			{
				num3 += (int)(this.distTree.freqs[k] * (short)DeflaterHuffman.staticDLength[k]);
			}
			if (num2 >= num3)
			{
				num2 = num3;
			}
			if (storedOffset >= 0 && storedLength + 4 < num2 >> 3)
			{
				this.FlushStoredBlock(stored, storedOffset, storedLength, lastBlock);
				return;
			}
			if (num2 == num3)
			{
				this.pending.WriteBits(2 + (lastBlock ? 1 : 0), 3);
				this.literalTree.SetStaticCodes(DeflaterHuffman.staticLCodes, DeflaterHuffman.staticLLength);
				this.distTree.SetStaticCodes(DeflaterHuffman.staticDCodes, DeflaterHuffman.staticDLength);
				this.CompressBlock();
				this.Reset();
				return;
			}
			this.pending.WriteBits(4 + (lastBlock ? 1 : 0), 3);
			this.SendAllTrees(num);
			this.CompressBlock();
			this.Reset();
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000F654 File Offset: 0x0000E654
		public bool IsFull()
		{
			return this.last_lit >= 16384;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000F674 File Offset: 0x0000E674
		public bool TallyLit(int literal)
		{
			this.d_buf[this.last_lit] = 0;
			this.l_buf[this.last_lit++] = (byte)literal;
			short[] freqs;
			(freqs = this.literalTree.freqs)[literal] = freqs[literal] + 1;
			return this.IsFull();
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000F6C8 File Offset: 0x0000E6C8
		public bool TallyDist(int distance, int length)
		{
			this.d_buf[this.last_lit] = (short)distance;
			this.l_buf[this.last_lit++] = (byte)(length - 3);
			int num = DeflaterHuffman.Lcode(length - 3);
			short[] freqs;
			IntPtr intPtr;
			(freqs = this.literalTree.freqs)[(int)(intPtr = (IntPtr)num)] = freqs[(int)intPtr] + 1;
			if (num >= 265 && num < 285)
			{
				this.extra_bits += (num - 261) / 4;
			}
			int num2 = DeflaterHuffman.Dcode(distance - 1);
			(freqs = this.distTree.freqs)[(int)(intPtr = (IntPtr)num2)] = freqs[(int)intPtr] + 1;
			if (num2 >= 4)
			{
				this.extra_bits += num2 / 2 - 1;
			}
			return this.IsFull();
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000F788 File Offset: 0x0000E788
		public static short BitReverse(int toReverse)
		{
			return (short)((int)DeflaterHuffman.bit4Reverse[toReverse & 15] << 12 | (int)DeflaterHuffman.bit4Reverse[toReverse >> 4 & 15] << 8 | (int)DeflaterHuffman.bit4Reverse[toReverse >> 8 & 15] << 4 | (int)DeflaterHuffman.bit4Reverse[toReverse >> 12]);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000F7CC File Offset: 0x0000E7CC
		private static int Lcode(int length)
		{
			if (length == 255)
			{
				return 285;
			}
			int num = 257;
			while (length >= 8)
			{
				num += 4;
				length >>= 1;
			}
			return num + length;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000F800 File Offset: 0x0000E800
		private static int Dcode(int distance)
		{
			int num = 0;
			while (distance >= 4)
			{
				num += 2;
				distance >>= 1;
			}
			return num + distance;
		}

		// Token: 0x04000191 RID: 401
		private const int BUFSIZE = 16384;

		// Token: 0x04000192 RID: 402
		private const int LITERAL_NUM = 286;

		// Token: 0x04000193 RID: 403
		private const int DIST_NUM = 30;

		// Token: 0x04000194 RID: 404
		private const int BITLEN_NUM = 19;

		// Token: 0x04000195 RID: 405
		private const int REP_3_6 = 16;

		// Token: 0x04000196 RID: 406
		private const int REP_3_10 = 17;

		// Token: 0x04000197 RID: 407
		private const int REP_11_138 = 18;

		// Token: 0x04000198 RID: 408
		private const int EOF_SYMBOL = 256;

		// Token: 0x04000199 RID: 409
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

		// Token: 0x0400019A RID: 410
		private static readonly byte[] bit4Reverse = new byte[]
		{
			0,
			8,
			4,
			12,
			2,
			10,
			6,
			14,
			1,
			9,
			5,
			13,
			3,
			11,
			7,
			15
		};

		// Token: 0x0400019B RID: 411
		private static short[] staticLCodes = new short[286];

		// Token: 0x0400019C RID: 412
		private static byte[] staticLLength = new byte[286];

		// Token: 0x0400019D RID: 413
		private static short[] staticDCodes;

		// Token: 0x0400019E RID: 414
		private static byte[] staticDLength;

		// Token: 0x0400019F RID: 415
		public DeflaterPending pending;

		// Token: 0x040001A0 RID: 416
		private DeflaterHuffman.Tree literalTree;

		// Token: 0x040001A1 RID: 417
		private DeflaterHuffman.Tree distTree;

		// Token: 0x040001A2 RID: 418
		private DeflaterHuffman.Tree blTree;

		// Token: 0x040001A3 RID: 419
		private short[] d_buf;

		// Token: 0x040001A4 RID: 420
		private byte[] l_buf;

		// Token: 0x040001A5 RID: 421
		private int last_lit;

		// Token: 0x040001A6 RID: 422
		private int extra_bits;

		// Token: 0x02000041 RID: 65
		private class Tree
		{
			// Token: 0x0600029F RID: 671 RVA: 0x0000F824 File Offset: 0x0000E824
			public Tree(DeflaterHuffman dh, int elems, int minCodes, int maxLength)
			{
				this.dh = dh;
				this.minNumCodes = minCodes;
				this.maxLength = maxLength;
				this.freqs = new short[elems];
				this.bl_counts = new int[maxLength];
			}

			// Token: 0x060002A0 RID: 672 RVA: 0x0000F868 File Offset: 0x0000E868
			public void Reset()
			{
				for (int i = 0; i < this.freqs.Length; i++)
				{
					this.freqs[i] = 0;
				}
				this.codes = null;
				this.length = null;
			}

			// Token: 0x060002A1 RID: 673 RVA: 0x0000F8A0 File Offset: 0x0000E8A0
			public void WriteSymbol(int code)
			{
				this.dh.pending.WriteBits((int)this.codes[code] & 65535, (int)this.length[code]);
			}

			// Token: 0x060002A2 RID: 674 RVA: 0x0000F8D4 File Offset: 0x0000E8D4
			public void CheckEmpty()
			{
				bool flag = true;
				for (int i = 0; i < this.freqs.Length; i++)
				{
					if (this.freqs[i] != 0)
					{
						flag = false;
					}
				}
				if (!flag)
				{
					throw new SharpZipBaseException("!Empty");
				}
			}

			// Token: 0x060002A3 RID: 675 RVA: 0x0000F910 File Offset: 0x0000E910
			public void SetStaticCodes(short[] staticCodes, byte[] staticLengths)
			{
				this.codes = staticCodes;
				this.length = staticLengths;
			}

			// Token: 0x060002A4 RID: 676 RVA: 0x0000F92C File Offset: 0x0000E92C
			public void BuildCodes()
			{
				int num = this.freqs.Length;
				int[] array = new int[this.maxLength];
				int num2 = 0;
				this.codes = new short[this.freqs.Length];
				for (int i = 0; i < this.maxLength; i++)
				{
					array[i] = num2;
					num2 += this.bl_counts[i] << 15 - i;
				}
				for (int j = 0; j < this.numCodes; j++)
				{
					int num3 = (int)this.length[j];
					if (num3 > 0)
					{
						this.codes[j] = DeflaterHuffman.BitReverse(array[num3 - 1]);
						int[] array2;
						IntPtr intPtr;
						(array2 = array)[(int)(intPtr = (IntPtr)(num3 - 1))] = array2[(int)intPtr] + (1 << 16 - num3);
					}
				}
			}

			// Token: 0x060002A5 RID: 677 RVA: 0x0000F9DC File Offset: 0x0000E9DC
			public void BuildTree()
			{
				int num = this.freqs.Length;
				int[] array = new int[num];
				int i = 0;
				int num2 = 0;
				for (int j = 0; j < num; j++)
				{
					int num3 = (int)this.freqs[j];
					if (num3 != 0)
					{
						int num4 = i++;
						int num5;
						while (num4 > 0 && (int)this.freqs[array[num5 = (num4 - 1) / 2]] > num3)
						{
							array[num4] = array[num5];
							num4 = num5;
						}
						array[num4] = j;
						num2 = j;
					}
				}
				while (i < 2)
				{
					int num6 = (num2 < 2) ? (++num2) : 0;
					array[i++] = num6;
				}
				this.numCodes = Math.Max(num2 + 1, this.minNumCodes);
				int num7 = i;
				int[] array2 = new int[4 * i - 2];
				int[] array3 = new int[2 * i - 1];
				int num8 = num7;
				for (int k = 0; k < i; k++)
				{
					int num9 = array[k];
					array2[2 * k] = num9;
					array2[2 * k + 1] = -1;
					array3[k] = (int)this.freqs[num9] << 8;
					array[k] = k;
				}
				do
				{
					int num10 = array[0];
					int num11 = array[--i];
					int num12 = 0;
					int l;
					for (l = 1; l < i; l = l * 2 + 1)
					{
						if (l + 1 < i && array3[array[l]] > array3[array[l + 1]])
						{
							l++;
						}
						array[num12] = array[l];
						num12 = l;
					}
					int num13 = array3[num11];
					while ((l = num12) > 0 && array3[array[num12 = (l - 1) / 2]] > num13)
					{
						array[l] = array[num12];
					}
					array[l] = num11;
					int num14 = array[0];
					num11 = num8++;
					array2[2 * num11] = num10;
					array2[2 * num11 + 1] = num14;
					int num15 = Math.Min(array3[num10] & 255, array3[num14] & 255);
					num13 = (array3[num11] = array3[num10] + array3[num14] - num15 + 1);
					num12 = 0;
					for (l = 1; l < i; l = num12 * 2 + 1)
					{
						if (l + 1 < i && array3[array[l]] > array3[array[l + 1]])
						{
							l++;
						}
						array[num12] = array[l];
						num12 = l;
					}
					while ((l = num12) > 0 && array3[array[num12 = (l - 1) / 2]] > num13)
					{
						array[l] = array[num12];
					}
					array[l] = num11;
				}
				while (i > 1);
				if (array[0] != array2.Length / 2 - 1)
				{
					throw new SharpZipBaseException("Heap invariant violated");
				}
				this.BuildLength(array2);
			}

			// Token: 0x060002A6 RID: 678 RVA: 0x0000FC4C File Offset: 0x0000EC4C
			public int GetEncodedLength()
			{
				int num = 0;
				for (int i = 0; i < this.freqs.Length; i++)
				{
					num += (int)(this.freqs[i] * (short)this.length[i]);
				}
				return num;
			}

			// Token: 0x060002A7 RID: 679 RVA: 0x0000FC84 File Offset: 0x0000EC84
			public void CalcBLFreq(DeflaterHuffman.Tree blTree)
			{
				int num = -1;
				int i = 0;
				while (i < this.numCodes)
				{
					int num2 = 1;
					int num3 = (int)this.length[i];
					int num4;
					int num5;
					if (num3 == 0)
					{
						num4 = 138;
						num5 = 3;
					}
					else
					{
						num4 = 6;
						num5 = 3;
						if (num != num3)
						{
							short[] array;
							IntPtr intPtr;
							(array = blTree.freqs)[(int)(intPtr = (IntPtr)num3)] = array[(int)intPtr] + 1;
							num2 = 0;
						}
					}
					num = num3;
					i++;
					while (i < this.numCodes && num == (int)this.length[i])
					{
						i++;
						if (++num2 >= num4)
						{
							break;
						}
					}
					if (num2 < num5)
					{
						short[] array;
						IntPtr intPtr;
						(array = blTree.freqs)[(int)(intPtr = (IntPtr)num)] = array[(int)intPtr] + (short)num2;
					}
					else if (num != 0)
					{
						short[] array;
						(array = blTree.freqs)[16] = array[16] + 1;
					}
					else if (num2 <= 10)
					{
						short[] array;
						(array = blTree.freqs)[17] = array[17] + 1;
					}
					else
					{
						short[] array;
						(array = blTree.freqs)[18] = array[18] + 1;
					}
				}
			}

			// Token: 0x060002A8 RID: 680 RVA: 0x0000FD7C File Offset: 0x0000ED7C
			public void WriteTree(DeflaterHuffman.Tree blTree)
			{
				int num = -1;
				int i = 0;
				while (i < this.numCodes)
				{
					int num2 = 1;
					int num3 = (int)this.length[i];
					int num4;
					int num5;
					if (num3 == 0)
					{
						num4 = 138;
						num5 = 3;
					}
					else
					{
						num4 = 6;
						num5 = 3;
						if (num != num3)
						{
							blTree.WriteSymbol(num3);
							num2 = 0;
						}
					}
					num = num3;
					i++;
					while (i < this.numCodes && num == (int)this.length[i])
					{
						i++;
						if (++num2 >= num4)
						{
							break;
						}
					}
					if (num2 < num5)
					{
						while (num2-- > 0)
						{
							blTree.WriteSymbol(num);
						}
					}
					else if (num != 0)
					{
						blTree.WriteSymbol(16);
						this.dh.pending.WriteBits(num2 - 3, 2);
					}
					else if (num2 <= 10)
					{
						blTree.WriteSymbol(17);
						this.dh.pending.WriteBits(num2 - 3, 3);
					}
					else
					{
						blTree.WriteSymbol(18);
						this.dh.pending.WriteBits(num2 - 11, 7);
					}
				}
			}

			// Token: 0x060002A9 RID: 681 RVA: 0x0000FE78 File Offset: 0x0000EE78
			private void BuildLength(int[] childs)
			{
				this.length = new byte[this.freqs.Length];
				int num = childs.Length / 2;
				int num2 = (num + 1) / 2;
				int num3 = 0;
				for (int i = 0; i < this.maxLength; i++)
				{
					this.bl_counts[i] = 0;
				}
				int[] array = new int[num];
				array[num - 1] = 0;
				int[] array2;
				IntPtr intPtr;
				for (int j = num - 1; j >= 0; j--)
				{
					if (childs[2 * j + 1] != -1)
					{
						int num4 = array[j] + 1;
						if (num4 > this.maxLength)
						{
							num4 = this.maxLength;
							num3++;
						}
						array[childs[2 * j]] = (array[childs[2 * j + 1]] = num4);
					}
					else
					{
						int num5 = array[j];
						(array2 = this.bl_counts)[(int)(intPtr = (IntPtr)(num5 - 1))] = array2[(int)intPtr] + 1;
						this.length[childs[2 * j]] = (byte)array[j];
					}
				}
				if (num3 == 0)
				{
					return;
				}
				int num6 = this.maxLength - 1;
				for (;;)
				{
					if (this.bl_counts[--num6] != 0)
					{
						do
						{
							(array2 = this.bl_counts)[(int)(intPtr = (IntPtr)num6)] = array2[(int)intPtr] - 1;
							(array2 = this.bl_counts)[(int)(intPtr = (IntPtr)(++num6))] = array2[(int)intPtr] + 1;
							num3 -= 1 << this.maxLength - 1 - num6;
						}
						while (num3 > 0 && num6 < this.maxLength - 1);
						if (num3 <= 0)
						{
							break;
						}
					}
				}
				(array2 = this.bl_counts)[(int)(intPtr = (IntPtr)(this.maxLength - 1))] = array2[(int)intPtr] + num3;
				(array2 = this.bl_counts)[(int)(intPtr = (IntPtr)(this.maxLength - 2))] = array2[(int)intPtr] - num3;
				int num7 = 2 * num2;
				for (int num8 = this.maxLength; num8 != 0; num8--)
				{
					int k = this.bl_counts[num8 - 1];
					while (k > 0)
					{
						int num9 = 2 * childs[num7++];
						if (childs[num9 + 1] == -1)
						{
							this.length[childs[num9]] = (byte)num8;
							k--;
						}
					}
				}
			}

			// Token: 0x040001A7 RID: 423
			public short[] freqs;

			// Token: 0x040001A8 RID: 424
			public byte[] length;

			// Token: 0x040001A9 RID: 425
			public int minNumCodes;

			// Token: 0x040001AA RID: 426
			public int numCodes;

			// Token: 0x040001AB RID: 427
			private short[] codes;

			// Token: 0x040001AC RID: 428
			private int[] bl_counts;

			// Token: 0x040001AD RID: 429
			private int maxLength;

			// Token: 0x040001AE RID: 430
			private DeflaterHuffman dh;
		}
	}
}
