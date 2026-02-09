using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x020001FB RID: 507
	public class ByteArrayInputStream : Stream
	{
		// Token: 0x06001273 RID: 4723 RVA: 0x00042DD0 File Offset: 0x00040FD0
		public ByteArrayInputStream()
		{
		}

		// Token: 0x06001274 RID: 4724 RVA: 0x00042DD8 File Offset: 0x00040FD8
		public ByteArrayInputStream(byte[] buf)
		{
			this.buf = buf;
			this.pos = 0;
			this.count = buf.Length;
		}

		// Token: 0x06001275 RID: 4725 RVA: 0x00042DF7 File Offset: 0x00040FF7
		public ByteArrayInputStream(byte[] buf, int offset, int length)
		{
			this.buf = buf;
			this.pos = offset;
			this.count = Math.Min(offset + length, buf.Length);
			this.mark = offset;
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x00042E28 File Offset: 0x00041028
		public virtual int Read()
		{
			int result;
			lock (this)
			{
				result = ((this.pos < this.count) ? ((int)(this.buf[this.pos++] & byte.MaxValue)) : -1);
			}
			return result;
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x00042E90 File Offset: 0x00041090
		public override int Read(byte[] b, int off, int len)
		{
			int result;
			lock (this)
			{
				if (b == null)
				{
					throw new NullReferenceException();
				}
				if (off < 0 || len < 0 || len > b.Length - off)
				{
					throw new IndexOutOfRangeException();
				}
				if (this.pos >= this.count)
				{
					result = -1;
				}
				else
				{
					int num = this.count - this.pos;
					if (len > num)
					{
						len = num;
					}
					if (len <= 0)
					{
						result = 0;
					}
					else
					{
						Array.Copy(this.buf, this.pos, b, off, len);
						this.pos += len;
						result = len;
					}
				}
			}
			return result;
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x00042F38 File Offset: 0x00041138
		public virtual int Available()
		{
			return this.count - this.pos;
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x00042F47 File Offset: 0x00041147
		public virtual bool MarkSupported()
		{
			return true;
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x00042F4A File Offset: 0x0004114A
		public virtual void Mark(int readAheadLimit)
		{
			this.mark = this.pos;
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x00042F58 File Offset: 0x00041158
		public virtual void Reset()
		{
			this.pos = this.mark;
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x00042F66 File Offset: 0x00041166
		public override void Close()
		{
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x0600127D RID: 4733 RVA: 0x00042F68 File Offset: 0x00041168
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x0600127E RID: 4734 RVA: 0x00042F6B File Offset: 0x0004116B
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x0600127F RID: 4735 RVA: 0x00042F6E File Offset: 0x0004116E
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x00042F71 File Offset: 0x00041171
		public override void Flush()
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06001281 RID: 4737 RVA: 0x00042F78 File Offset: 0x00041178
		public override long Length
		{
			get
			{
				return (long)this.count;
			}
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06001282 RID: 4738 RVA: 0x00042F81 File Offset: 0x00041181
		// (set) Token: 0x06001283 RID: 4739 RVA: 0x00042F8A File Offset: 0x0004118A
		public override long Position
		{
			get
			{
				return (long)this.pos;
			}
			set
			{
				this.pos = (int)value;
			}
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x00042F94 File Offset: 0x00041194
		public override long Seek(long offset, SeekOrigin origin)
		{
			if (!this.CanSeek)
			{
				throw new NotSupportedException();
			}
			switch (origin)
			{
			case SeekOrigin.Begin:
				if (0L > offset)
				{
					throw new ArgumentOutOfRangeException("offset", "offset must be positive");
				}
				this.Position = ((offset < this.Length) ? offset : this.Length);
				break;
			case SeekOrigin.Current:
				this.Position = ((this.Position + offset < this.Length) ? (this.Position + offset) : this.Length);
				break;
			case SeekOrigin.End:
				this.Position = this.Length;
				break;
			default:
				throw new ArgumentException("incorrect SeekOrigin", "origin");
			}
			return this.Position;
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x00043040 File Offset: 0x00041240
		public override void SetLength(long value)
		{
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x00043042 File Offset: 0x00041242
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04000A99 RID: 2713
		protected byte[] buf;

		// Token: 0x04000A9A RID: 2714
		protected int pos;

		// Token: 0x04000A9B RID: 2715
		protected int mark;

		// Token: 0x04000A9C RID: 2716
		protected int count;
	}
}
