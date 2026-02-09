using System;

namespace zlib
{
	// Token: 0x02000016 RID: 22
	internal sealed class Inflate
	{
		// Token: 0x060000D0 RID: 208 RVA: 0x000057D4 File Offset: 0x000047D4
		internal int inflateReset(ZStream z)
		{
			if (z == null || z.istate == null)
			{
				return -2;
			}
			z.total_in = (z.total_out = 0L);
			z.msg = null;
			z.istate.mode = ((z.istate.nowrap != 0) ? 7 : 0);
			z.istate.blocks.reset(z, null);
			return 0;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00005836 File Offset: 0x00004836
		internal int inflateEnd(ZStream z)
		{
			if (this.blocks != null)
			{
				this.blocks.free(z);
			}
			this.blocks = null;
			return 0;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00005854 File Offset: 0x00004854
		internal int inflateInit(ZStream z, int w)
		{
			z.msg = null;
			this.blocks = null;
			this.nowrap = 0;
			if (w < 0)
			{
				w = -w;
				this.nowrap = 1;
			}
			if (w < 8 || w > 15)
			{
				this.inflateEnd(z);
				return -2;
			}
			this.wbits = w;
			z.istate.blocks = new InfBlocks(z, (z.istate.nowrap != 0) ? null : this, 1 << w);
			this.inflateReset(z);
			return 0;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000058D4 File Offset: 0x000048D4
		internal int inflate(ZStream z, int f)
		{
			if (z == null || z.istate == null || z.next_in == null)
			{
				return -2;
			}
			f = ((f == 4) ? -5 : 0);
			int num = -5;
			for (;;)
			{
				switch (z.istate.mode)
				{
				case 0:
					if (z.avail_in == 0)
					{
						return num;
					}
					num = f;
					z.avail_in--;
					z.total_in += 1L;
					if (((z.istate.method = (int)z.next_in[z.next_in_index++]) & 15) != 8)
					{
						z.istate.mode = 13;
						z.msg = "unknown compression method";
						z.istate.marker = 5;
						continue;
					}
					if ((z.istate.method >> 4) + 8 > z.istate.wbits)
					{
						z.istate.mode = 13;
						z.msg = "invalid window size";
						z.istate.marker = 5;
						continue;
					}
					z.istate.mode = 1;
					goto IL_144;
				case 1:
					goto IL_144;
				case 2:
					goto IL_1EE;
				case 3:
					goto IL_258;
				case 4:
					goto IL_2CA;
				case 5:
					goto IL_33B;
				case 6:
					goto IL_3B7;
				case 7:
					num = z.istate.blocks.proc(z, num);
					if (num == -3)
					{
						z.istate.mode = 13;
						z.istate.marker = 0;
						continue;
					}
					if (num == 0)
					{
						num = f;
					}
					if (num != 1)
					{
						return num;
					}
					num = f;
					z.istate.blocks.reset(z, z.istate.was);
					if (z.istate.nowrap != 0)
					{
						z.istate.mode = 12;
						continue;
					}
					z.istate.mode = 8;
					goto IL_468;
				case 8:
					goto IL_468;
				case 9:
					goto IL_4D3;
				case 10:
					goto IL_546;
				case 11:
					goto IL_5B8;
				case 12:
					return 1;
				case 13:
					return -3;
				}
				break;
				IL_144:
				if (z.avail_in == 0)
				{
					return num;
				}
				num = f;
				z.avail_in--;
				z.total_in += 1L;
				int num2 = (int)(z.next_in[z.next_in_index++] & byte.MaxValue);
				if (((z.istate.method << 8) + num2) % 31 != 0)
				{
					z.istate.mode = 13;
					z.msg = "incorrect header check";
					z.istate.marker = 5;
					continue;
				}
				if ((num2 & 32) == 0)
				{
					z.istate.mode = 7;
					continue;
				}
				goto IL_1E2;
				IL_5B8:
				if (z.avail_in == 0)
				{
					return num;
				}
				num = f;
				z.avail_in--;
				z.total_in += 1L;
				z.istate.need += (long)((ulong)z.next_in[z.next_in_index++] & 255UL);
				if ((int)z.istate.was[0] != (int)z.istate.need)
				{
					z.istate.mode = 13;
					z.msg = "incorrect data check";
					z.istate.marker = 5;
					continue;
				}
				goto IL_65A;
				IL_546:
				if (z.avail_in == 0)
				{
					return num;
				}
				num = f;
				z.avail_in--;
				z.total_in += 1L;
				z.istate.need += ((long)((long)(z.next_in[z.next_in_index++] & byte.MaxValue) << 8) & 65280L);
				z.istate.mode = 11;
				goto IL_5B8;
				IL_4D3:
				if (z.avail_in == 0)
				{
					return num;
				}
				num = f;
				z.avail_in--;
				z.total_in += 1L;
				z.istate.need += ((long)((long)(z.next_in[z.next_in_index++] & byte.MaxValue) << 16) & 16711680L);
				z.istate.mode = 10;
				goto IL_546;
				IL_468:
				if (z.avail_in == 0)
				{
					return num;
				}
				num = f;
				z.avail_in--;
				z.total_in += 1L;
				z.istate.need = (long)((int)(z.next_in[z.next_in_index++] & byte.MaxValue) << 24 & -16777216);
				z.istate.mode = 9;
				goto IL_4D3;
			}
			return -2;
			IL_1E2:
			z.istate.mode = 2;
			IL_1EE:
			if (z.avail_in == 0)
			{
				return num;
			}
			num = f;
			z.avail_in--;
			z.total_in += 1L;
			z.istate.need = (long)((int)(z.next_in[z.next_in_index++] & byte.MaxValue) << 24 & -16777216);
			z.istate.mode = 3;
			IL_258:
			if (z.avail_in == 0)
			{
				return num;
			}
			num = f;
			z.avail_in--;
			z.total_in += 1L;
			z.istate.need += ((long)((long)(z.next_in[z.next_in_index++] & byte.MaxValue) << 16) & 16711680L);
			z.istate.mode = 4;
			IL_2CA:
			if (z.avail_in == 0)
			{
				return num;
			}
			num = f;
			z.avail_in--;
			z.total_in += 1L;
			z.istate.need += ((long)((long)(z.next_in[z.next_in_index++] & byte.MaxValue) << 8) & 65280L);
			z.istate.mode = 5;
			IL_33B:
			if (z.avail_in == 0)
			{
				return num;
			}
			z.avail_in--;
			z.total_in += 1L;
			z.istate.need += (long)((ulong)z.next_in[z.next_in_index++] & 255UL);
			z.adler = z.istate.need;
			z.istate.mode = 6;
			return 2;
			IL_3B7:
			z.istate.mode = 13;
			z.msg = "need dictionary";
			z.istate.marker = 0;
			return -2;
			IL_65A:
			z.istate.mode = 12;
			return 1;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00005F50 File Offset: 0x00004F50
		internal int inflateSetDictionary(ZStream z, byte[] dictionary, int dictLength)
		{
			int start = 0;
			int num = dictLength;
			if (z == null || z.istate == null || z.istate.mode != 6)
			{
				return -2;
			}
			if (z._adler.adler32(1L, dictionary, 0, dictLength) != z.adler)
			{
				return -3;
			}
			z.adler = z._adler.adler32(0L, null, 0, 0);
			if (num >= 1 << z.istate.wbits)
			{
				num = (1 << z.istate.wbits) - 1;
				start = dictLength - num;
			}
			z.istate.blocks.set_dictionary(dictionary, start, num);
			z.istate.mode = 7;
			return 0;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00005FF8 File Offset: 0x00004FF8
		internal int inflateSync(ZStream z)
		{
			if (z == null || z.istate == null)
			{
				return -2;
			}
			if (z.istate.mode != 13)
			{
				z.istate.mode = 13;
				z.istate.marker = 0;
			}
			int num;
			if ((num = z.avail_in) == 0)
			{
				return -5;
			}
			int num2 = z.next_in_index;
			int num3 = z.istate.marker;
			while (num != 0 && num3 < 4)
			{
				if (z.next_in[num2] == Inflate.mark[num3])
				{
					num3++;
				}
				else if (z.next_in[num2] != 0)
				{
					num3 = 0;
				}
				else
				{
					num3 = 4 - num3;
				}
				num2++;
				num--;
			}
			z.total_in += (long)(num2 - z.next_in_index);
			z.next_in_index = num2;
			z.avail_in = num;
			z.istate.marker = num3;
			if (num3 != 4)
			{
				return -3;
			}
			long total_in = z.total_in;
			long total_out = z.total_out;
			this.inflateReset(z);
			z.total_in = total_in;
			z.total_out = total_out;
			z.istate.mode = 7;
			return 0;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000060FF File Offset: 0x000050FF
		internal int inflateSyncPoint(ZStream z)
		{
			if (z == null || z.istate == null || z.istate.blocks == null)
			{
				return -2;
			}
			return z.istate.blocks.sync_point();
		}

		// Token: 0x040000EB RID: 235
		private const int MAX_WBITS = 15;

		// Token: 0x040000EC RID: 236
		private const int PRESET_DICT = 32;

		// Token: 0x040000ED RID: 237
		internal const int Z_NO_FLUSH = 0;

		// Token: 0x040000EE RID: 238
		internal const int Z_PARTIAL_FLUSH = 1;

		// Token: 0x040000EF RID: 239
		internal const int Z_SYNC_FLUSH = 2;

		// Token: 0x040000F0 RID: 240
		internal const int Z_FULL_FLUSH = 3;

		// Token: 0x040000F1 RID: 241
		internal const int Z_FINISH = 4;

		// Token: 0x040000F2 RID: 242
		private const int Z_DEFLATED = 8;

		// Token: 0x040000F3 RID: 243
		private const int Z_OK = 0;

		// Token: 0x040000F4 RID: 244
		private const int Z_STREAM_END = 1;

		// Token: 0x040000F5 RID: 245
		private const int Z_NEED_DICT = 2;

		// Token: 0x040000F6 RID: 246
		private const int Z_ERRNO = -1;

		// Token: 0x040000F7 RID: 247
		private const int Z_STREAM_ERROR = -2;

		// Token: 0x040000F8 RID: 248
		private const int Z_DATA_ERROR = -3;

		// Token: 0x040000F9 RID: 249
		private const int Z_MEM_ERROR = -4;

		// Token: 0x040000FA RID: 250
		private const int Z_BUF_ERROR = -5;

		// Token: 0x040000FB RID: 251
		private const int Z_VERSION_ERROR = -6;

		// Token: 0x040000FC RID: 252
		private const int METHOD = 0;

		// Token: 0x040000FD RID: 253
		private const int FLAG = 1;

		// Token: 0x040000FE RID: 254
		private const int DICT4 = 2;

		// Token: 0x040000FF RID: 255
		private const int DICT3 = 3;

		// Token: 0x04000100 RID: 256
		private const int DICT2 = 4;

		// Token: 0x04000101 RID: 257
		private const int DICT1 = 5;

		// Token: 0x04000102 RID: 258
		private const int DICT0 = 6;

		// Token: 0x04000103 RID: 259
		private const int BLOCKS = 7;

		// Token: 0x04000104 RID: 260
		private const int CHECK4 = 8;

		// Token: 0x04000105 RID: 261
		private const int CHECK3 = 9;

		// Token: 0x04000106 RID: 262
		private const int CHECK2 = 10;

		// Token: 0x04000107 RID: 263
		private const int CHECK1 = 11;

		// Token: 0x04000108 RID: 264
		private const int DONE = 12;

		// Token: 0x04000109 RID: 265
		private const int BAD = 13;

		// Token: 0x0400010A RID: 266
		internal int mode;

		// Token: 0x0400010B RID: 267
		internal int method;

		// Token: 0x0400010C RID: 268
		internal long[] was = new long[1];

		// Token: 0x0400010D RID: 269
		internal long need;

		// Token: 0x0400010E RID: 270
		internal int marker;

		// Token: 0x0400010F RID: 271
		internal int nowrap;

		// Token: 0x04000110 RID: 272
		internal int wbits;

		// Token: 0x04000111 RID: 273
		internal InfBlocks blocks;

		// Token: 0x04000112 RID: 274
		private static byte[] mark = new byte[]
		{
			0,
			0,
			(byte)SupportClass.Identity(255L),
			(byte)SupportClass.Identity(255L)
		};
	}
}
