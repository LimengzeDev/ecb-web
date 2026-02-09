using System;

namespace zlib
{
	// Token: 0x0200003F RID: 63
	internal sealed class ZStream
	{
		// Token: 0x06000381 RID: 897 RVA: 0x00015E1F File Offset: 0x00014E1F
		public int inflateInit()
		{
			return this.inflateInit(ZStream.DEF_WBITS);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00015E2C File Offset: 0x00014E2C
		public int inflateInit(int w)
		{
			this.istate = new Inflate();
			return this.istate.inflateInit(this, w);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00015E46 File Offset: 0x00014E46
		public int inflate(int f)
		{
			if (this.istate == null)
			{
				return -2;
			}
			return this.istate.inflate(this, f);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00015E60 File Offset: 0x00014E60
		public int inflateEnd()
		{
			if (this.istate == null)
			{
				return -2;
			}
			int result = this.istate.inflateEnd(this);
			this.istate = null;
			return result;
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00015E8D File Offset: 0x00014E8D
		public int inflateSync()
		{
			if (this.istate == null)
			{
				return -2;
			}
			return this.istate.inflateSync(this);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00015EA6 File Offset: 0x00014EA6
		public int inflateSetDictionary(byte[] dictionary, int dictLength)
		{
			if (this.istate == null)
			{
				return -2;
			}
			return this.istate.inflateSetDictionary(this, dictionary, dictLength);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00015EC1 File Offset: 0x00014EC1
		public int deflateInit(int level)
		{
			return this.deflateInit(level, 15);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00015ECC File Offset: 0x00014ECC
		public int deflateInit(int level, int bits)
		{
			this.dstate = new Deflate();
			return this.dstate.deflateInit(this, level, bits);
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00015EE7 File Offset: 0x00014EE7
		public int deflate(int flush)
		{
			if (this.dstate == null)
			{
				return -2;
			}
			return this.dstate.deflate(this, flush);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00015F04 File Offset: 0x00014F04
		public int deflateEnd()
		{
			if (this.dstate == null)
			{
				return -2;
			}
			int result = this.dstate.deflateEnd();
			this.dstate = null;
			return result;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00015F30 File Offset: 0x00014F30
		public int deflateParams(int level, int strategy)
		{
			if (this.dstate == null)
			{
				return -2;
			}
			return this.dstate.deflateParams(this, level, strategy);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00015F4B File Offset: 0x00014F4B
		public int deflateSetDictionary(byte[] dictionary, int dictLength)
		{
			if (this.dstate == null)
			{
				return -2;
			}
			return this.dstate.deflateSetDictionary(this, dictionary, dictLength);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00015F68 File Offset: 0x00014F68
		internal void flush_pending()
		{
			int pending = this.dstate.pending;
			if (pending > this.avail_out)
			{
				pending = this.avail_out;
			}
			if (pending == 0)
			{
				return;
			}
			if (this.dstate.pending_buf.Length <= this.dstate.pending_out || this.next_out.Length <= this.next_out_index || this.dstate.pending_buf.Length < this.dstate.pending_out + pending || this.next_out.Length < this.next_out_index + pending)
			{
				Console.Out.WriteLine(string.Concat(new object[]
				{
					this.dstate.pending_buf.Length,
					", ",
					this.dstate.pending_out,
					", ",
					this.next_out.Length,
					", ",
					this.next_out_index,
					", ",
					pending
				}));
				Console.Out.WriteLine("avail_out=" + this.avail_out);
			}
			Array.Copy(this.dstate.pending_buf, this.dstate.pending_out, this.next_out, this.next_out_index, pending);
			this.next_out_index += pending;
			this.dstate.pending_out += pending;
			this.total_out += (long)pending;
			this.avail_out -= pending;
			this.dstate.pending -= pending;
			if (this.dstate.pending == 0)
			{
				this.dstate.pending_out = 0;
			}
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00016128 File Offset: 0x00015128
		internal int read_buf(byte[] buf, int start, int size)
		{
			int num = this.avail_in;
			if (num > size)
			{
				num = size;
			}
			if (num == 0)
			{
				return 0;
			}
			this.avail_in -= num;
			if (this.dstate.noheader == 0)
			{
				this.adler = this._adler.adler32(this.adler, this.next_in, this.next_in_index, num);
			}
			Array.Copy(this.next_in, this.next_in_index, buf, start, num);
			this.next_in_index += num;
			this.total_in += (long)num;
			return num;
		}

		// Token: 0x0600038F RID: 911 RVA: 0x000161B8 File Offset: 0x000151B8
		public void free()
		{
			this.next_in = null;
			this.next_out = null;
			this.msg = null;
			this._adler = null;
		}

		// Token: 0x040002A3 RID: 675
		private const int MAX_WBITS = 15;

		// Token: 0x040002A4 RID: 676
		private const int Z_NO_FLUSH = 0;

		// Token: 0x040002A5 RID: 677
		private const int Z_PARTIAL_FLUSH = 1;

		// Token: 0x040002A6 RID: 678
		private const int Z_SYNC_FLUSH = 2;

		// Token: 0x040002A7 RID: 679
		private const int Z_FULL_FLUSH = 3;

		// Token: 0x040002A8 RID: 680
		private const int Z_FINISH = 4;

		// Token: 0x040002A9 RID: 681
		private const int MAX_MEM_LEVEL = 9;

		// Token: 0x040002AA RID: 682
		private const int Z_OK = 0;

		// Token: 0x040002AB RID: 683
		private const int Z_STREAM_END = 1;

		// Token: 0x040002AC RID: 684
		private const int Z_NEED_DICT = 2;

		// Token: 0x040002AD RID: 685
		private const int Z_ERRNO = -1;

		// Token: 0x040002AE RID: 686
		private const int Z_STREAM_ERROR = -2;

		// Token: 0x040002AF RID: 687
		private const int Z_DATA_ERROR = -3;

		// Token: 0x040002B0 RID: 688
		private const int Z_MEM_ERROR = -4;

		// Token: 0x040002B1 RID: 689
		private const int Z_BUF_ERROR = -5;

		// Token: 0x040002B2 RID: 690
		private const int Z_VERSION_ERROR = -6;

		// Token: 0x040002B3 RID: 691
		private static readonly int DEF_WBITS = 15;

		// Token: 0x040002B4 RID: 692
		public byte[] next_in;

		// Token: 0x040002B5 RID: 693
		public int next_in_index;

		// Token: 0x040002B6 RID: 694
		public int avail_in;

		// Token: 0x040002B7 RID: 695
		public long total_in;

		// Token: 0x040002B8 RID: 696
		public byte[] next_out;

		// Token: 0x040002B9 RID: 697
		public int next_out_index;

		// Token: 0x040002BA RID: 698
		public int avail_out;

		// Token: 0x040002BB RID: 699
		public long total_out;

		// Token: 0x040002BC RID: 700
		public string msg;

		// Token: 0x040002BD RID: 701
		internal Deflate dstate;

		// Token: 0x040002BE RID: 702
		internal Inflate istate;

		// Token: 0x040002BF RID: 703
		internal int data_type;

		// Token: 0x040002C0 RID: 704
		public long adler;

		// Token: 0x040002C1 RID: 705
		internal Adler32 _adler = new Adler32();
	}
}
