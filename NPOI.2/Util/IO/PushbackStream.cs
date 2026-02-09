using System;
using System.IO;

namespace NPOI.Util.IO
{
	// Token: 0x02000120 RID: 288
	public class PushbackStream : Stream
	{
		// Token: 0x06000A21 RID: 2593 RVA: 0x00017AF2 File Offset: 0x00015CF2
		public PushbackStream(Stream s)
		{
			this.s = s;
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x00017B08 File Offset: 0x00015D08
		protected override void Dispose(bool disposing)
		{
			this.s = null;
			base.Dispose(disposing);
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x00017B18 File Offset: 0x00015D18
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

		// Token: 0x06000A24 RID: 2596 RVA: 0x00017B49 File Offset: 0x00015D49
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

		// Token: 0x06000A25 RID: 2597 RVA: 0x00017B79 File Offset: 0x00015D79
		public virtual void Unread(int b)
		{
			if (this.buf != -1)
			{
				throw new InvalidOperationException("Can only push back one byte");
			}
			this.buf = (b & 255);
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000A26 RID: 2598 RVA: 0x00017B9C File Offset: 0x00015D9C
		public override bool CanRead
		{
			get
			{
				return this.s.CanRead;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x00017BA9 File Offset: 0x00015DA9
		public override bool CanSeek
		{
			get
			{
				return this.s.CanSeek;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000A28 RID: 2600 RVA: 0x00017BB6 File Offset: 0x00015DB6
		public override bool CanWrite
		{
			get
			{
				return this.s.CanWrite;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x00017BC3 File Offset: 0x00015DC3
		public override long Length
		{
			get
			{
				return this.s.Length;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x00017BD0 File Offset: 0x00015DD0
		// (set) Token: 0x06000A2B RID: 2603 RVA: 0x00017BDD File Offset: 0x00015DDD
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

		// Token: 0x06000A2C RID: 2604 RVA: 0x00017BEB File Offset: 0x00015DEB
		public override void Close()
		{
			this.s.Close();
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00017BF8 File Offset: 0x00015DF8
		public override void Flush()
		{
			this.s.Flush();
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00017C05 File Offset: 0x00015E05
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.s.Seek(offset, origin);
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00017C14 File Offset: 0x00015E14
		public override void SetLength(long value)
		{
			this.s.SetLength(value);
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00017C22 File Offset: 0x00015E22
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.s.Write(buffer, offset, count);
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x00017C32 File Offset: 0x00015E32
		public override void WriteByte(byte value)
		{
			this.s.WriteByte(value);
		}

		// Token: 0x04000403 RID: 1027
		private int buf = -1;

		// Token: 0x04000404 RID: 1028
		private Stream s;
	}
}
