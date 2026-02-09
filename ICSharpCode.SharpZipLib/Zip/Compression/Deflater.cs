using System;

namespace ICSharpCode.SharpZipLib.Zip.Compression
{
	// Token: 0x0200003C RID: 60
	public class Deflater
	{
		// Token: 0x06000268 RID: 616 RVA: 0x0000DB8C File Offset: 0x0000CB8C
		public Deflater() : this(-1, false)
		{
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000DBA4 File Offset: 0x0000CBA4
		public Deflater(int level) : this(level, false)
		{
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000DBBC File Offset: 0x0000CBBC
		public Deflater(int level, bool noZlibHeaderOrFooter)
		{
			if (level == -1)
			{
				level = 6;
			}
			else if (level < 0 || level > 9)
			{
				throw new ArgumentOutOfRangeException("level");
			}
			this.pending = new DeflaterPending();
			this.engine = new DeflaterEngine(this.pending);
			this.noZlibHeaderOrFooter = noZlibHeaderOrFooter;
			this.SetStrategy(DeflateStrategy.Default);
			this.SetLevel(level);
			this.Reset();
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000DC24 File Offset: 0x0000CC24
		public void Reset()
		{
			this.state = (this.noZlibHeaderOrFooter ? 16 : 0);
			this.totalOut = 0L;
			this.pending.Reset();
			this.engine.Reset();
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000DC64 File Offset: 0x0000CC64
		public int Adler
		{
			get
			{
				return this.engine.Adler;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600026D RID: 621 RVA: 0x0000DC7C File Offset: 0x0000CC7C
		public long TotalIn
		{
			get
			{
				return this.engine.TotalIn;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000DC94 File Offset: 0x0000CC94
		public long TotalOut
		{
			get
			{
				return this.totalOut;
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000DCA8 File Offset: 0x0000CCA8
		public void Flush()
		{
			this.state |= 4;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000DCC4 File Offset: 0x0000CCC4
		public void Finish()
		{
			this.state |= 12;
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000271 RID: 625 RVA: 0x0000DCE0 File Offset: 0x0000CCE0
		public bool IsFinished
		{
			get
			{
				return this.state == 30 && this.pending.IsFlushed;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000DD04 File Offset: 0x0000CD04
		public bool IsNeedingInput
		{
			get
			{
				return this.engine.NeedsInput();
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000DD1C File Offset: 0x0000CD1C
		public void SetInput(byte[] input)
		{
			this.SetInput(input, 0, input.Length);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000DD34 File Offset: 0x0000CD34
		public void SetInput(byte[] input, int offset, int count)
		{
			if ((this.state & 8) != 0)
			{
				throw new InvalidOperationException("Finish() already called");
			}
			this.engine.SetInput(input, offset, count);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000DD64 File Offset: 0x0000CD64
		public void SetLevel(int level)
		{
			if (level == -1)
			{
				level = 6;
			}
			else if (level < 0 || level > 9)
			{
				throw new ArgumentOutOfRangeException("level");
			}
			if (this.level != level)
			{
				this.level = level;
				this.engine.SetLevel(level);
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000DDAC File Offset: 0x0000CDAC
		public int GetLevel()
		{
			return this.level;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000DDC0 File Offset: 0x0000CDC0
		public void SetStrategy(DeflateStrategy strategy)
		{
			this.engine.Strategy = strategy;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000DDDC File Offset: 0x0000CDDC
		public int Deflate(byte[] output)
		{
			return this.Deflate(output, 0, output.Length);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000DDF4 File Offset: 0x0000CDF4
		public int Deflate(byte[] output, int offset, int length)
		{
			int num = length;
			if (this.state == 127)
			{
				throw new InvalidOperationException("Deflater closed");
			}
			if (this.state < 16)
			{
				int num2 = 30720;
				int num3 = this.level - 1 >> 1;
				if (num3 < 0 || num3 > 3)
				{
					num3 = 3;
				}
				num2 |= num3 << 6;
				if ((this.state & 1) != 0)
				{
					num2 |= 32;
				}
				num2 += 31 - num2 % 31;
				this.pending.WriteShortMSB(num2);
				if ((this.state & 1) != 0)
				{
					int adler = this.engine.Adler;
					this.engine.ResetAdler();
					this.pending.WriteShortMSB(adler >> 16);
					this.pending.WriteShortMSB(adler & 65535);
				}
				this.state = (16 | (this.state & 12));
			}
			for (;;)
			{
				int num4 = this.pending.Flush(output, offset, length);
				offset += num4;
				this.totalOut += (long)num4;
				length -= num4;
				if (length == 0 || this.state == 30)
				{
					goto IL_1DE;
				}
				if (!this.engine.Deflate((this.state & 4) != 0, (this.state & 8) != 0))
				{
					if (this.state == 16)
					{
						break;
					}
					if (this.state == 20)
					{
						if (this.level != 0)
						{
							for (int i = 8 + (-this.pending.BitCount & 7); i > 0; i -= 10)
							{
								this.pending.WriteBits(2, 10);
							}
						}
						this.state = 16;
					}
					else if (this.state == 28)
					{
						this.pending.AlignToByte();
						if (!this.noZlibHeaderOrFooter)
						{
							int adler2 = this.engine.Adler;
							this.pending.WriteShortMSB(adler2 >> 16);
							this.pending.WriteShortMSB(adler2 & 65535);
						}
						this.state = 30;
					}
				}
			}
			return num - length;
			IL_1DE:
			return num - length;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000DFE4 File Offset: 0x0000CFE4
		public void SetDictionary(byte[] dictionary)
		{
			this.SetDictionary(dictionary, 0, dictionary.Length);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000DFFC File Offset: 0x0000CFFC
		public void SetDictionary(byte[] dictionary, int index, int count)
		{
			if (this.state != 0)
			{
				throw new InvalidOperationException();
			}
			this.state = 1;
			this.engine.SetDictionary(dictionary, index, count);
		}

		// Token: 0x04000145 RID: 325
		public const int BEST_COMPRESSION = 9;

		// Token: 0x04000146 RID: 326
		public const int BEST_SPEED = 1;

		// Token: 0x04000147 RID: 327
		public const int DEFAULT_COMPRESSION = -1;

		// Token: 0x04000148 RID: 328
		public const int NO_COMPRESSION = 0;

		// Token: 0x04000149 RID: 329
		public const int DEFLATED = 8;

		// Token: 0x0400014A RID: 330
		private const int IS_SETDICT = 1;

		// Token: 0x0400014B RID: 331
		private const int IS_FLUSHING = 4;

		// Token: 0x0400014C RID: 332
		private const int IS_FINISHING = 8;

		// Token: 0x0400014D RID: 333
		private const int INIT_STATE = 0;

		// Token: 0x0400014E RID: 334
		private const int SETDICT_STATE = 1;

		// Token: 0x0400014F RID: 335
		private const int BUSY_STATE = 16;

		// Token: 0x04000150 RID: 336
		private const int FLUSHING_STATE = 20;

		// Token: 0x04000151 RID: 337
		private const int FINISHING_STATE = 28;

		// Token: 0x04000152 RID: 338
		private const int FINISHED_STATE = 30;

		// Token: 0x04000153 RID: 339
		private const int CLOSED_STATE = 127;

		// Token: 0x04000154 RID: 340
		private int level;

		// Token: 0x04000155 RID: 341
		private bool noZlibHeaderOrFooter;

		// Token: 0x04000156 RID: 342
		private int state;

		// Token: 0x04000157 RID: 343
		private long totalOut;

		// Token: 0x04000158 RID: 344
		private DeflaterPending pending;

		// Token: 0x04000159 RID: 345
		private DeflaterEngine engine;
	}
}
