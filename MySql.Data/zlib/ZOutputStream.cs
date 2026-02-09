using System;
using System.IO;

namespace zlib
{
	// Token: 0x02000050 RID: 80
	internal class ZOutputStream : Stream
	{
		// Token: 0x06000466 RID: 1126 RVA: 0x0001CA8C File Offset: 0x0001BA8C
		private void InitBlock()
		{
			this.flush_Renamed_Field = 0;
			this.buf = new byte[this.bufsize];
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x0001CAA6 File Offset: 0x0001BAA6
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x0001CAAE File Offset: 0x0001BAAE
		public virtual int FlushMode
		{
			get
			{
				return this.flush_Renamed_Field;
			}
			set
			{
				this.flush_Renamed_Field = value;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x0001CAB7 File Offset: 0x0001BAB7
		public virtual long TotalIn
		{
			get
			{
				return this.z.total_in;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x0001CAC4 File Offset: 0x0001BAC4
		public virtual long TotalOut
		{
			get
			{
				return this.z.total_out;
			}
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0001CAD4 File Offset: 0x0001BAD4
		public ZOutputStream(Stream out_Renamed)
		{
			this.InitBlock();
			this.out_Renamed = out_Renamed;
			this.z.inflateInit();
			this.compress = false;
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0001CB2C File Offset: 0x0001BB2C
		public ZOutputStream(Stream out_Renamed, int level)
		{
			this.InitBlock();
			this.out_Renamed = out_Renamed;
			this.z.deflateInit(level);
			this.compress = true;
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0001CB82 File Offset: 0x0001BB82
		public void WriteByte(int b)
		{
			this.buf1[0] = (byte)b;
			this.Write(this.buf1, 0, 1);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0001CB9C File Offset: 0x0001BB9C
		public override void WriteByte(byte b)
		{
			this.WriteByte((int)b);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0001CBA8 File Offset: 0x0001BBA8
		public override void Write(byte[] b1, int off, int len)
		{
			if (len == 0)
			{
				return;
			}
			byte[] array = new byte[b1.Length];
			Array.Copy(b1, array, b1.Length);
			this.z.next_in = array;
			this.z.next_in_index = off;
			this.z.avail_in = len;
			for (;;)
			{
				this.z.next_out = this.buf;
				this.z.next_out_index = 0;
				this.z.avail_out = this.bufsize;
				int num;
				if (this.compress)
				{
					num = this.z.deflate(this.flush_Renamed_Field);
				}
				else
				{
					num = this.z.inflate(this.flush_Renamed_Field);
				}
				if (num != 0)
				{
					break;
				}
				this.out_Renamed.Write(this.buf, 0, this.bufsize - this.z.avail_out);
				if (this.z.avail_in <= 0 && this.z.avail_out != 0)
				{
					return;
				}
			}
			throw new ZStreamException((this.compress ? "de" : "in") + "flating: " + this.z.msg);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0001CCC4 File Offset: 0x0001BCC4
		public virtual void finish()
		{
			for (;;)
			{
				this.z.next_out = this.buf;
				this.z.next_out_index = 0;
				this.z.avail_out = this.bufsize;
				int num;
				if (this.compress)
				{
					num = this.z.deflate(4);
				}
				else
				{
					num = this.z.inflate(4);
				}
				if (num != 1 && num != 0)
				{
					break;
				}
				if (this.bufsize - this.z.avail_out > 0)
				{
					this.out_Renamed.Write(this.buf, 0, this.bufsize - this.z.avail_out);
				}
				if (this.z.avail_in <= 0 && this.z.avail_out != 0)
				{
					goto Block_6;
				}
			}
			throw new ZStreamException((this.compress ? "de" : "in") + "flating: " + this.z.msg);
			Block_6:
			try
			{
				this.Flush();
			}
			catch
			{
			}
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0001CDD0 File Offset: 0x0001BDD0
		public virtual void end()
		{
			if (this.compress)
			{
				this.z.deflateEnd();
			}
			else
			{
				this.z.inflateEnd();
			}
			this.z.free();
			this.z = null;
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0001CE08 File Offset: 0x0001BE08
		public override void Close()
		{
			try
			{
				this.finish();
			}
			catch
			{
			}
			finally
			{
				this.end();
				this.out_Renamed.Close();
				this.out_Renamed = null;
			}
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0001CE58 File Offset: 0x0001BE58
		public override void Flush()
		{
			this.out_Renamed.Flush();
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0001CE65 File Offset: 0x0001BE65
		public override int Read(byte[] buffer, int offset, int count)
		{
			return 0;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0001CE68 File Offset: 0x0001BE68
		public override void SetLength(long value)
		{
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0001CE6A File Offset: 0x0001BE6A
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0001CE6E File Offset: 0x0001BE6E
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x0001CE71 File Offset: 0x0001BE71
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x0001CE74 File Offset: 0x0001BE74
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x0001CE77 File Offset: 0x0001BE77
		public override long Length
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x0001CE7B File Offset: 0x0001BE7B
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x0001CE7F File Offset: 0x0001BE7F
		public override long Position
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		// Token: 0x0400031F RID: 799
		protected internal ZStream z = new ZStream();

		// Token: 0x04000320 RID: 800
		protected internal int bufsize = 512;

		// Token: 0x04000321 RID: 801
		protected internal int flush_Renamed_Field;

		// Token: 0x04000322 RID: 802
		protected internal byte[] buf;

		// Token: 0x04000323 RID: 803
		protected internal byte[] buf1 = new byte[1];

		// Token: 0x04000324 RID: 804
		protected internal bool compress;

		// Token: 0x04000325 RID: 805
		private Stream out_Renamed;
	}
}
