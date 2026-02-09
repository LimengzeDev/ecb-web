using System;
using System.IO;

namespace zlib
{
	// Token: 0x02000038 RID: 56
	internal class ZInputStream : BinaryReader
	{
		// Token: 0x060002EC RID: 748 RVA: 0x00011CC2 File Offset: 0x00010CC2
		private void InitBlock()
		{
			this.flush = 0;
			this.buf = new byte[this.bufsize];
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060002ED RID: 749 RVA: 0x00011CDC File Offset: 0x00010CDC
		// (set) Token: 0x060002EE RID: 750 RVA: 0x00011CE4 File Offset: 0x00010CE4
		public virtual int FlushMode
		{
			get
			{
				return this.flush;
			}
			set
			{
				this.flush = value;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00011CED File Offset: 0x00010CED
		public virtual long TotalIn
		{
			get
			{
				return this.z.total_in;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x00011CFA File Offset: 0x00010CFA
		public virtual long TotalOut
		{
			get
			{
				return this.z.total_out;
			}
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00011D08 File Offset: 0x00010D08
		public ZInputStream(Stream in_Renamed) : base(in_Renamed)
		{
			this.InitBlock();
			this.in_Renamed = in_Renamed;
			this.z.inflateInit();
			this.compress = false;
			this.z.next_in = this.buf;
			this.z.next_in_index = 0;
			this.z.avail_in = 0;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00011D88 File Offset: 0x00010D88
		public ZInputStream(Stream in_Renamed, int level) : base(in_Renamed)
		{
			this.InitBlock();
			this.in_Renamed = in_Renamed;
			this.z.deflateInit(level);
			this.compress = true;
			this.z.next_in = this.buf;
			this.z.next_in_index = 0;
			this.z.avail_in = 0;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00011E08 File Offset: 0x00010E08
		public override int Read()
		{
			if (this.read(this.buf1, 0, 1) == -1)
			{
				return -1;
			}
			return (int)(this.buf1[0] & byte.MaxValue);
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00011E2C File Offset: 0x00010E2C
		public int read(byte[] b, int off, int len)
		{
			if (len == 0)
			{
				return 0;
			}
			this.z.next_out = b;
			this.z.next_out_index = off;
			this.z.avail_out = len;
			for (;;)
			{
				if (this.z.avail_in == 0 && !this.nomoreinput)
				{
					this.z.next_in_index = 0;
					int count = this.bufsize;
					if (this.maxInput > 0L)
					{
						if (this.TotalIn < this.maxInput)
						{
							count = (int)Math.Min(this.maxInput - this.TotalIn, (long)this.bufsize);
						}
						else
						{
							this.z.avail_in = -1;
						}
					}
					if (this.z.avail_in != -1)
					{
						this.z.avail_in = SupportClass.ReadInput(this.in_Renamed, this.buf, 0, count);
					}
					if (this.z.avail_in == -1)
					{
						this.z.avail_in = 0;
						this.nomoreinput = true;
					}
				}
				int num;
				if (this.compress)
				{
					num = this.z.deflate(this.flush);
				}
				else
				{
					num = this.z.inflate(this.flush);
				}
				if (this.nomoreinput && num == -5)
				{
					break;
				}
				if (num != 0 && num != 1)
				{
					goto Block_12;
				}
				if (this.nomoreinput && this.z.avail_out == len)
				{
					return -1;
				}
				if (this.z.avail_out <= 0 || num != 0)
				{
					goto IL_184;
				}
			}
			return -1;
			Block_12:
			throw new ZStreamException((this.compress ? "de" : "in") + "flating: " + this.z.msg);
			IL_184:
			return len - this.z.avail_out;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00011FCC File Offset: 0x00010FCC
		public long skip(long n)
		{
			int num = 512;
			if (n < (long)num)
			{
				num = (int)n;
			}
			byte[] array = new byte[num];
			return (long)SupportClass.ReadInput(this.BaseStream, array, 0, array.Length);
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00011FFF File Offset: 0x00010FFF
		public override void Close()
		{
			this.in_Renamed.Close();
		}

		// Token: 0x0400020B RID: 523
		public long maxInput;

		// Token: 0x0400020C RID: 524
		protected internal ZStream z = new ZStream();

		// Token: 0x0400020D RID: 525
		protected internal int bufsize = 512;

		// Token: 0x0400020E RID: 526
		protected internal int flush;

		// Token: 0x0400020F RID: 527
		protected internal byte[] buf;

		// Token: 0x04000210 RID: 528
		protected internal byte[] buf1 = new byte[1];

		// Token: 0x04000211 RID: 529
		protected internal bool compress;

		// Token: 0x04000212 RID: 530
		private Stream in_Renamed;

		// Token: 0x04000213 RID: 531
		private bool nomoreinput;
	}
}
