using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.LZW
{
	// Token: 0x0200002D RID: 45
	public class LzwInputStream : Stream
	{
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00009550 File Offset: 0x00008550
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00009564 File Offset: 0x00008564
		public bool IsStreamOwner
		{
			get
			{
				return this.isStreamOwner;
			}
			set
			{
				this.isStreamOwner = value;
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00009578 File Offset: 0x00008578
		public LzwInputStream(Stream baseInputStream)
		{
			this.baseInputStream = baseInputStream;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000095C8 File Offset: 0x000085C8
		public override int ReadByte()
		{
			int num = this.Read(this.one, 0, 1);
			if (num == 1)
			{
				return (int)(this.one[0] & byte.MaxValue);
			}
			return -1;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x000095F8 File Offset: 0x000085F8
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (!this.headerParsed)
			{
				this.ParseHeader();
			}
			if (this.eof)
			{
				return -1;
			}
			int num = offset;
			int[] array = this.tabPrefix;
			byte[] array2 = this.tabSuffix;
			byte[] array3 = this.stack;
			int num2 = this.nBits;
			int num3 = this.maxCode;
			int num4 = this.maxMaxCode;
			int num5 = this.bitMask;
			int num6 = this.oldCode;
			byte b = this.finChar;
			int num7 = this.stackP;
			int num8 = this.freeEnt;
			byte[] array4 = this.data;
			int i = this.bitPos;
			int num9 = array3.Length - num7;
			if (num9 > 0)
			{
				int num10 = (num9 >= count) ? count : num9;
				Array.Copy(array3, num7, buffer, offset, num10);
				offset += num10;
				count -= num10;
				num7 += num10;
			}
			if (count == 0)
			{
				this.stackP = num7;
				return offset - num;
			}
			int j;
			for (;;)
			{
				IL_C6:
				if (this.end < 64)
				{
					this.Fill();
				}
				int num11 = (this.got > 0) ? (this.end - this.end % num2 << 3) : ((this.end << 3) - (num2 - 1));
				while (i < num11)
				{
					if (count == 0)
					{
						goto Block_8;
					}
					if (num8 > num3)
					{
						int num12 = num2 << 3;
						i = i - 1 + num12 - (i - 1 + num12) % num12;
						num2++;
						num3 = ((num2 == this.maxBits) ? num4 : ((1 << num2) - 1));
						num5 = (1 << num2) - 1;
						i = this.ResetBuf(i);
						goto IL_C6;
					}
					int num13 = i >> 3;
					j = (((int)(array4[num13] & byte.MaxValue) | (int)(array4[num13 + 1] & byte.MaxValue) << 8 | (int)(array4[num13 + 2] & byte.MaxValue) << 16) >> (i & 7) & num5);
					i += num2;
					if (num6 == -1)
					{
						if (j >= 256)
						{
							goto Block_12;
						}
						b = (byte)(num6 = j);
						buffer[offset++] = b;
						count--;
					}
					else
					{
						if (j == 256 && this.blockMode)
						{
							Array.Copy(this.zeros, 0, array, 0, this.zeros.Length);
							num8 = 256;
							int num14 = num2 << 3;
							i = i - 1 + num14 - (i - 1 + num14) % num14;
							num2 = 9;
							num3 = (1 << num2) - 1;
							num5 = num3;
							i = this.ResetBuf(i);
							goto IL_C6;
						}
						int num15 = j;
						num7 = array3.Length;
						if (j >= num8)
						{
							if (j > num8)
							{
								goto Block_16;
							}
							array3[--num7] = b;
							j = num6;
						}
						while (j >= 256)
						{
							array3[--num7] = array2[j];
							j = array[j];
						}
						b = array2[j];
						buffer[offset++] = b;
						count--;
						num9 = array3.Length - num7;
						int num16 = (num9 >= count) ? count : num9;
						Array.Copy(array3, num7, buffer, offset, num16);
						offset += num16;
						count -= num16;
						num7 += num16;
						if (num8 < num4)
						{
							array[num8] = num6;
							array2[num8] = b;
							num8++;
						}
						num6 = num15;
						if (count == 0)
						{
							goto Block_20;
						}
					}
				}
				i = this.ResetBuf(i);
				if (this.got <= 0)
				{
					goto Block_22;
				}
			}
			Block_8:
			this.nBits = num2;
			this.maxCode = num3;
			this.maxMaxCode = num4;
			this.bitMask = num5;
			this.oldCode = num6;
			this.finChar = b;
			this.stackP = num7;
			this.freeEnt = num8;
			this.bitPos = i;
			return offset - num;
			Block_12:
			throw new LzwException("corrupt input: " + j + " > 255");
			Block_16:
			throw new LzwException(string.Concat(new object[]
			{
				"corrupt input: code=",
				j,
				", freeEnt=",
				num8
			}));
			Block_20:
			this.nBits = num2;
			this.maxCode = num3;
			this.bitMask = num5;
			this.oldCode = num6;
			this.finChar = b;
			this.stackP = num7;
			this.freeEnt = num8;
			this.bitPos = i;
			return offset - num;
			Block_22:
			this.nBits = num2;
			this.maxCode = num3;
			this.bitMask = num5;
			this.oldCode = num6;
			this.finChar = b;
			this.stackP = num7;
			this.freeEnt = num8;
			this.bitPos = i;
			this.eof = true;
			return offset - num;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00009A40 File Offset: 0x00008A40
		private int ResetBuf(int bitPosition)
		{
			int num = bitPosition >> 3;
			Array.Copy(this.data, num, this.data, 0, this.end - num);
			this.end -= num;
			return 0;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00009A7C File Offset: 0x00008A7C
		private void Fill()
		{
			this.got = this.baseInputStream.Read(this.data, this.end, this.data.Length - 1 - this.end);
			if (this.got > 0)
			{
				this.end += this.got;
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00009AD4 File Offset: 0x00008AD4
		private void ParseHeader()
		{
			this.headerParsed = true;
			byte[] array = new byte[3];
			int num = this.baseInputStream.Read(array, 0, array.Length);
			if (num < 0)
			{
				throw new LzwException("Failed to read LZW header");
			}
			if (array[0] != 31 || array[1] != 157)
			{
				throw new LzwException(string.Format("Wrong LZW header. Magic bytes don't match. 0x{0:x2} 0x{1:x2}", array[0], array[1]));
			}
			this.blockMode = ((array[2] & 128) > 0);
			this.maxBits = (int)(array[2] & 31);
			if (this.maxBits > 16)
			{
				throw new LzwException(string.Concat(new object[]
				{
					"Stream compressed with ",
					this.maxBits,
					" bits, but decompression can only handle ",
					16,
					" bits."
				}));
			}
			if ((array[2] & 96) > 0)
			{
				throw new LzwException("Unsupported bits set in the header.");
			}
			this.maxMaxCode = 1 << this.maxBits;
			this.nBits = 9;
			this.maxCode = (1 << this.nBits) - 1;
			this.bitMask = this.maxCode;
			this.oldCode = -1;
			this.finChar = 0;
			this.freeEnt = (this.blockMode ? 257 : 256);
			this.tabPrefix = new int[1 << this.maxBits];
			this.tabSuffix = new byte[1 << this.maxBits];
			this.stack = new byte[1 << this.maxBits];
			this.stackP = this.stack.Length;
			for (int i = 255; i >= 0; i--)
			{
				this.tabSuffix[i] = (byte)i;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00009C8C File Offset: 0x00008C8C
		public override bool CanRead
		{
			get
			{
				return this.baseInputStream.CanRead;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00009CA4 File Offset: 0x00008CA4
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00009CB4 File Offset: 0x00008CB4
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00009CC4 File Offset: 0x00008CC4
		public override long Length
		{
			get
			{
				return (long)this.got;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00009CD8 File Offset: 0x00008CD8
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00009CF0 File Offset: 0x00008CF0
		public override long Position
		{
			get
			{
				return this.baseInputStream.Position;
			}
			set
			{
				throw new NotSupportedException("InflaterInputStream Position not supported");
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00009D08 File Offset: 0x00008D08
		public override void Flush()
		{
			this.baseInputStream.Flush();
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00009D20 File Offset: 0x00008D20
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException("Seek not supported");
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00009D38 File Offset: 0x00008D38
		public override void SetLength(long value)
		{
			throw new NotSupportedException("InflaterInputStream SetLength not supported");
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00009D50 File Offset: 0x00008D50
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException("InflaterInputStream Write not supported");
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00009D68 File Offset: 0x00008D68
		public override void WriteByte(byte value)
		{
			throw new NotSupportedException("InflaterInputStream WriteByte not supported");
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00009D80 File Offset: 0x00008D80
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			throw new NotSupportedException("InflaterInputStream BeginWrite not supported");
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00009D98 File Offset: 0x00008D98
		public override void Close()
		{
			if (!this.isClosed)
			{
				this.isClosed = true;
				if (this.isStreamOwner)
				{
					this.baseInputStream.Close();
				}
			}
		}

		// Token: 0x040000B0 RID: 176
		private const int TBL_CLEAR = 256;

		// Token: 0x040000B1 RID: 177
		private const int TBL_FIRST = 257;

		// Token: 0x040000B2 RID: 178
		private const int EXTRA = 64;

		// Token: 0x040000B3 RID: 179
		private Stream baseInputStream;

		// Token: 0x040000B4 RID: 180
		private bool isStreamOwner = true;

		// Token: 0x040000B5 RID: 181
		private bool isClosed;

		// Token: 0x040000B6 RID: 182
		private readonly byte[] one = new byte[1];

		// Token: 0x040000B7 RID: 183
		private bool headerParsed;

		// Token: 0x040000B8 RID: 184
		private int[] tabPrefix;

		// Token: 0x040000B9 RID: 185
		private byte[] tabSuffix;

		// Token: 0x040000BA RID: 186
		private readonly int[] zeros = new int[256];

		// Token: 0x040000BB RID: 187
		private byte[] stack;

		// Token: 0x040000BC RID: 188
		private bool blockMode;

		// Token: 0x040000BD RID: 189
		private int nBits;

		// Token: 0x040000BE RID: 190
		private int maxBits;

		// Token: 0x040000BF RID: 191
		private int maxMaxCode;

		// Token: 0x040000C0 RID: 192
		private int maxCode;

		// Token: 0x040000C1 RID: 193
		private int bitMask;

		// Token: 0x040000C2 RID: 194
		private int oldCode;

		// Token: 0x040000C3 RID: 195
		private byte finChar;

		// Token: 0x040000C4 RID: 196
		private int stackP;

		// Token: 0x040000C5 RID: 197
		private int freeEnt;

		// Token: 0x040000C6 RID: 198
		private readonly byte[] data = new byte[8192];

		// Token: 0x040000C7 RID: 199
		private int bitPos;

		// Token: 0x040000C8 RID: 200
		private int end;

		// Token: 0x040000C9 RID: 201
		private int got;

		// Token: 0x040000CA RID: 202
		private bool eof;
	}
}
