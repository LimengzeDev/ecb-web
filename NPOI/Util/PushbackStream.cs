using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x02000596 RID: 1430
	public class PushbackStream : Stream
	{
		// Token: 0x060030BC RID: 12476 RVA: 0x0009E43C File Offset: 0x0009C63C
		public PushbackStream(Stream s)
		{
			this.s = s;
		}

		// Token: 0x060030BD RID: 12477 RVA: 0x0009E452 File Offset: 0x0009C652
		protected override void Dispose(bool disposing)
		{
			this.s = null;
			base.Dispose(disposing);
		}

		// Token: 0x060030BE RID: 12478 RVA: 0x0009E464 File Offset: 0x0009C664
		public override int ReadByte()
		{
			if (this.buf != -1)
			{
				int result = this.buf;
				this.buf = -1;
				return result;
			}
			return this.s.ReadByte();
		}

		// Token: 0x060030BF RID: 12479 RVA: 0x0009E495 File Offset: 0x0009C695
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this.buf != -1 && count > 0)
			{
				buffer[offset] = (byte)this.buf;
				this.buf = -1;
				return 1;
			}
			return this.s.Read(buffer, offset, count);
		}

		// Token: 0x060030C0 RID: 12480 RVA: 0x0009E4C5 File Offset: 0x0009C6C5
		public virtual void Unread(int b)
		{
			if (this.buf != -1)
			{
				throw new InvalidOperationException("Can only push back one byte");
			}
			this.buf = (b & 255);
			this.s.Position -= (long)b;
		}

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x060030C1 RID: 12481 RVA: 0x0009E4FC File Offset: 0x0009C6FC
		public override bool CanRead
		{
			get
			{
				return this.s.CanRead;
			}
		}

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x060030C2 RID: 12482 RVA: 0x0009E509 File Offset: 0x0009C709
		public override bool CanSeek
		{
			get
			{
				return this.s.CanSeek;
			}
		}

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x060030C3 RID: 12483 RVA: 0x0009E516 File Offset: 0x0009C716
		public override bool CanWrite
		{
			get
			{
				return this.s.CanWrite;
			}
		}

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x060030C4 RID: 12484 RVA: 0x0009E523 File Offset: 0x0009C723
		public override long Length
		{
			get
			{
				return this.s.Length;
			}
		}

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x060030C5 RID: 12485 RVA: 0x0009E530 File Offset: 0x0009C730
		// (set) Token: 0x060030C6 RID: 12486 RVA: 0x0009E53D File Offset: 0x0009C73D
		public override long Position
		{
			get
			{
				return this.s.Position;
			}
			set
			{
				this.s.Position = value;
			}
		}

		// Token: 0x060030C7 RID: 12487 RVA: 0x0009E54B File Offset: 0x0009C74B
		public override void Close()
		{
			this.s.Close();
		}

		// Token: 0x060030C8 RID: 12488 RVA: 0x0009E558 File Offset: 0x0009C758
		public override void Flush()
		{
			this.s.Flush();
		}

		// Token: 0x060030C9 RID: 12489 RVA: 0x0009E565 File Offset: 0x0009C765
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.s.Seek(offset, origin);
		}

		// Token: 0x060030CA RID: 12490 RVA: 0x0009E574 File Offset: 0x0009C774
		public override void SetLength(long value)
		{
			this.s.SetLength(value);
		}

		// Token: 0x060030CB RID: 12491 RVA: 0x0009E582 File Offset: 0x0009C782
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.s.Write(buffer, offset, count);
		}

		// Token: 0x060030CC RID: 12492 RVA: 0x0009E592 File Offset: 0x0009C792
		public override void WriteByte(byte value)
		{
			this.s.WriteByte(value);
		}

		// Token: 0x04001807 RID: 6151
		private int buf = -1;

		// Token: 0x04001808 RID: 6152
		private Stream s;
	}
}
