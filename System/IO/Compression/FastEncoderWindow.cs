using System;
using System.Diagnostics;

namespace System.IO.Compression
{
	// Token: 0x02000429 RID: 1065
	internal class FastEncoderWindow
	{
		// Token: 0x060027F1 RID: 10225 RVA: 0x000B75B6 File Offset: 0x000B57B6
		public FastEncoderWindow()
		{
			this.ResetWindow();
		}

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x060027F2 RID: 10226 RVA: 0x000B75C4 File Offset: 0x000B57C4
		public int BytesAvailable
		{
			get
			{
				return this.bufEnd - this.bufPos;
			}
		}

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x060027F3 RID: 10227 RVA: 0x000B75D4 File Offset: 0x000B57D4
		public DeflateInput UnprocessedInput
		{
			get
			{
				return new DeflateInput
				{
					Buffer = this.window,
					StartIndex = this.bufPos,
					Count = this.bufEnd - this.bufPos
				};
			}
		}

		// Token: 0x060027F4 RID: 10228 RVA: 0x000B7613 File Offset: 0x000B5813
		public void FlushWindow()
		{
			this.ResetWindow();
		}

		// Token: 0x060027F5 RID: 10229 RVA: 0x000B761C File Offset: 0x000B581C
		private void ResetWindow()
		{
			this.window = new byte[16646];
			this.prev = new ushort[8450];
			this.lookup = new ushort[2048];
			this.bufPos = 8192;
			this.bufEnd = this.bufPos;
		}

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x060027F6 RID: 10230 RVA: 0x000B7670 File Offset: 0x000B5870
		public int FreeWindowSpace
		{
			get
			{
				return 16384 - this.bufEnd;
			}
		}

		// Token: 0x060027F7 RID: 10231 RVA: 0x000B767E File Offset: 0x000B587E
		public void CopyBytes(byte[] inputBuffer, int startIndex, int count)
		{
			Array.Copy(inputBuffer, startIndex, this.window, this.bufEnd, count);
			this.bufEnd += count;
		}

		// Token: 0x060027F8 RID: 10232 RVA: 0x000B76A4 File Offset: 0x000B58A4
		public void MoveWindows()
		{
			Array.Copy(this.window, this.bufPos - 8192, this.window, 0, 8192);
			for (int i = 0; i < 2048; i++)
			{
				int num = (int)(this.lookup[i] - 8192);
				if (num <= 0)
				{
					this.lookup[i] = 0;
				}
				else
				{
					this.lookup[i] = (ushort)num;
				}
			}
			for (int i = 0; i < 8192; i++)
			{
				long num2 = (long)((ulong)this.prev[i] - 8192UL);
				if (num2 <= 0L)
				{
					this.prev[i] = 0;
				}
				else
				{
					this.prev[i] = (ushort)num2;
				}
			}
			this.bufPos = 8192;
			this.bufEnd = this.bufPos;
		}

		// Token: 0x060027F9 RID: 10233 RVA: 0x000B775E File Offset: 0x000B595E
		private uint HashValue(uint hash, byte b)
		{
			return hash << 4 ^ (uint)b;
		}

		// Token: 0x060027FA RID: 10234 RVA: 0x000B7768 File Offset: 0x000B5968
		private uint InsertString(ref uint hash)
		{
			hash = this.HashValue(hash, this.window[this.bufPos + 2]);
			uint num = (uint)this.lookup[(int)(hash & 2047U)];
			this.lookup[(int)(hash & 2047U)] = (ushort)this.bufPos;
			this.prev[this.bufPos & 8191] = (ushort)num;
			return num;
		}

		// Token: 0x060027FB RID: 10235 RVA: 0x000B77CC File Offset: 0x000B59CC
		private void InsertStrings(ref uint hash, int matchLen)
		{
			if (this.bufEnd - this.bufPos <= matchLen)
			{
				this.bufPos += matchLen - 1;
				return;
			}
			while (--matchLen > 0)
			{
				this.InsertString(ref hash);
				this.bufPos++;
			}
		}

		// Token: 0x060027FC RID: 10236 RVA: 0x000B781C File Offset: 0x000B5A1C
		internal bool GetNextSymbolOrMatch(Match match)
		{
			uint hash = this.HashValue(0U, this.window[this.bufPos]);
			hash = this.HashValue(hash, this.window[this.bufPos + 1]);
			int position = 0;
			int num;
			if (this.bufEnd - this.bufPos <= 3)
			{
				num = 0;
			}
			else
			{
				int num2 = (int)this.InsertString(ref hash);
				if (num2 != 0)
				{
					num = this.FindMatch(num2, out position, 32, 32);
					if (this.bufPos + num > this.bufEnd)
					{
						num = this.bufEnd - this.bufPos;
					}
				}
				else
				{
					num = 0;
				}
			}
			if (num < 3)
			{
				match.State = MatchState.HasSymbol;
				match.Symbol = this.window[this.bufPos];
				this.bufPos++;
			}
			else
			{
				this.bufPos++;
				if (num <= 6)
				{
					int position2 = 0;
					int num3 = (int)this.InsertString(ref hash);
					int num4;
					if (num3 != 0)
					{
						num4 = this.FindMatch(num3, out position2, (num < 4) ? 32 : 8, 32);
						if (this.bufPos + num4 > this.bufEnd)
						{
							num4 = this.bufEnd - this.bufPos;
						}
					}
					else
					{
						num4 = 0;
					}
					if (num4 > num)
					{
						match.State = MatchState.HasSymbolAndMatch;
						match.Symbol = this.window[this.bufPos - 1];
						match.Position = position2;
						match.Length = num4;
						this.bufPos++;
						num = num4;
						this.InsertStrings(ref hash, num);
					}
					else
					{
						match.State = MatchState.HasMatch;
						match.Position = position;
						match.Length = num;
						num--;
						this.bufPos++;
						this.InsertStrings(ref hash, num);
					}
				}
				else
				{
					match.State = MatchState.HasMatch;
					match.Position = position;
					match.Length = num;
					this.InsertStrings(ref hash, num);
				}
			}
			if (this.bufPos == 16384)
			{
				this.MoveWindows();
			}
			return true;
		}

		// Token: 0x060027FD RID: 10237 RVA: 0x000B79EC File Offset: 0x000B5BEC
		private int FindMatch(int search, out int matchPos, int searchDepth, int niceLength)
		{
			int num = 0;
			int num2 = 0;
			int num3 = this.bufPos - 8192;
			byte b = this.window[this.bufPos];
			while (search > num3)
			{
				if (this.window[search + num] == b)
				{
					int num4 = 0;
					while (num4 < 258 && this.window[this.bufPos + num4] == this.window[search + num4])
					{
						num4++;
					}
					if (num4 > num)
					{
						num = num4;
						num2 = search;
						if (num4 > 32)
						{
							break;
						}
						b = this.window[this.bufPos + num4];
					}
				}
				if (--searchDepth == 0)
				{
					break;
				}
				search = (int)this.prev[search & 8191];
			}
			matchPos = this.bufPos - num2 - 1;
			if (num == 3 && matchPos >= 16384)
			{
				return 0;
			}
			return num;
		}

		// Token: 0x060027FE RID: 10238 RVA: 0x000B7AB4 File Offset: 0x000B5CB4
		[Conditional("DEBUG")]
		private void VerifyHashes()
		{
			for (int i = 0; i < 2048; i++)
			{
				ushort num = this.lookup[i];
				while (num != 0 && this.bufPos - (int)num < 8192)
				{
					ushort num2 = this.prev[(int)(num & 8191)];
					if (this.bufPos - (int)num2 >= 8192)
					{
						break;
					}
					num = num2;
				}
			}
		}

		// Token: 0x060027FF RID: 10239 RVA: 0x000B7B0E File Offset: 0x000B5D0E
		private uint RecalculateHash(int position)
		{
			return (uint)(((int)this.window[position] << 8 ^ (int)this.window[position + 1] << 4 ^ (int)this.window[position + 2]) & 2047);
		}

		// Token: 0x040021A4 RID: 8612
		private byte[] window;

		// Token: 0x040021A5 RID: 8613
		private int bufPos;

		// Token: 0x040021A6 RID: 8614
		private int bufEnd;

		// Token: 0x040021A7 RID: 8615
		private const int FastEncoderHashShift = 4;

		// Token: 0x040021A8 RID: 8616
		private const int FastEncoderHashtableSize = 2048;

		// Token: 0x040021A9 RID: 8617
		private const int FastEncoderHashMask = 2047;

		// Token: 0x040021AA RID: 8618
		private const int FastEncoderWindowSize = 8192;

		// Token: 0x040021AB RID: 8619
		private const int FastEncoderWindowMask = 8191;

		// Token: 0x040021AC RID: 8620
		private const int FastEncoderMatch3DistThreshold = 16384;

		// Token: 0x040021AD RID: 8621
		internal const int MaxMatch = 258;

		// Token: 0x040021AE RID: 8622
		internal const int MinMatch = 3;

		// Token: 0x040021AF RID: 8623
		private const int SearchDepth = 32;

		// Token: 0x040021B0 RID: 8624
		private const int GoodLength = 4;

		// Token: 0x040021B1 RID: 8625
		private const int NiceLength = 32;

		// Token: 0x040021B2 RID: 8626
		private const int LazyMatchThreshold = 6;

		// Token: 0x040021B3 RID: 8627
		private ushort[] prev;

		// Token: 0x040021B4 RID: 8628
		private ushort[] lookup;
	}
}
