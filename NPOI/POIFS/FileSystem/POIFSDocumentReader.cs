using System;
using System.IO;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000314 RID: 788
	[Obsolete]
	public class POIFSDocumentReader : Stream
	{
		// Token: 0x06001DCB RID: 7627 RVA: 0x00067EB8 File Offset: 0x000660B8
		public POIFSDocumentReader(DocumentEntry document)
		{
			this._current_offset = 0;
			this._document_size = document.Size;
			this._closed = false;
			this._tiny_buffer = null;
			if (!(document is DocumentNode))
			{
				throw new IOException("Cannot open internal document storage");
			}
			this._document = ((DocumentNode)document).Document;
		}

		// Token: 0x06001DCC RID: 7628 RVA: 0x00067F10 File Offset: 0x00066110
		public POIFSDocumentReader(POIFSDocument document)
		{
			this._current_offset = 0;
			this._document_size = document.Size;
			this._closed = false;
			this._tiny_buffer = null;
			this._document = document;
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06001DCD RID: 7629 RVA: 0x00067F40 File Offset: 0x00066140
		private bool EOD
		{
			get
			{
				return this._current_offset == this._document_size;
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06001DCE RID: 7630 RVA: 0x00067F50 File Offset: 0x00066150
		public int Available
		{
			get
			{
				if (this._closed)
				{
					throw new IOException("This stream is closed");
				}
				return (int)(this.Length - this.Position);
			}
		}

		// Token: 0x06001DCF RID: 7631 RVA: 0x00067F73 File Offset: 0x00066173
		public override void Close()
		{
			this._closed = true;
		}

		// Token: 0x06001DD0 RID: 7632 RVA: 0x00067F7C File Offset: 0x0006617C
		private void DieIfClosed()
		{
			if (this._closed)
			{
				throw new IOException("cannot perform requested operation on a closed stream");
			}
		}

		// Token: 0x06001DD1 RID: 7633 RVA: 0x00067F91 File Offset: 0x00066191
		public override void Flush()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001DD2 RID: 7634 RVA: 0x00067F98 File Offset: 0x00066198
		public int Read(byte[] b)
		{
			return this.Read(b, 0, b.Length);
		}

		// Token: 0x06001DD3 RID: 7635 RVA: 0x00067FA8 File Offset: 0x000661A8
		public override int Read(byte[] b, int off, int len)
		{
			this.DieIfClosed();
			if (b == null)
			{
				throw new NullReferenceException("buffer is null");
			}
			if (off < 0 || len < 0 || b.Length < off + len)
			{
				throw new IndexOutOfRangeException("can't read past buffer boundaries");
			}
			if (len == 0)
			{
				return 0;
			}
			if (this.EOD)
			{
				return -1;
			}
			int num = Math.Min(this.Available, len);
			if (off == 0 && num == b.Length)
			{
				this._document.Read(b, this._current_offset);
			}
			else
			{
				byte[] array = new byte[num];
				this._document.Read(array, this._current_offset);
				Array.Copy(array, 0, b, off, num);
			}
			this._current_offset += num;
			return num;
		}

		// Token: 0x06001DD4 RID: 7636 RVA: 0x00068050 File Offset: 0x00066250
		public override int ReadByte()
		{
			this.DieIfClosed();
			if (this.EOD)
			{
				return -1;
			}
			if (this._tiny_buffer == null)
			{
				this._tiny_buffer = new byte[1];
			}
			this._document.Read(this._tiny_buffer, this._current_offset++);
			return (int)(this._tiny_buffer[0] & byte.MaxValue);
		}

		// Token: 0x06001DD5 RID: 7637 RVA: 0x000680B4 File Offset: 0x000662B4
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

		// Token: 0x06001DD6 RID: 7638 RVA: 0x00068160 File Offset: 0x00066360
		public override void SetLength(long value)
		{
		}

		// Token: 0x06001DD7 RID: 7639 RVA: 0x00068164 File Offset: 0x00066364
		public long Skip(long n)
		{
			this.DieIfClosed();
			if (n < 0L)
			{
				return 0L;
			}
			int num = this._current_offset + (int)n;
			if (num < this._current_offset)
			{
				num = this._document_size;
			}
			else if (num > this._document_size)
			{
				num = this._document_size;
			}
			long result = (long)(num - this._current_offset);
			this._current_offset = num;
			return result;
		}

		// Token: 0x06001DD8 RID: 7640 RVA: 0x000681BD File Offset: 0x000663BD
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06001DD9 RID: 7641 RVA: 0x000681C4 File Offset: 0x000663C4
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06001DDA RID: 7642 RVA: 0x000681C7 File Offset: 0x000663C7
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06001DDB RID: 7643 RVA: 0x000681CA File Offset: 0x000663CA
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06001DDC RID: 7644 RVA: 0x000681CD File Offset: 0x000663CD
		public override long Length
		{
			get
			{
				return (long)this._document_size;
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06001DDD RID: 7645 RVA: 0x000681D6 File Offset: 0x000663D6
		// (set) Token: 0x06001DDE RID: 7646 RVA: 0x000681DF File Offset: 0x000663DF
		public override long Position
		{
			get
			{
				return (long)this._current_offset;
			}
			set
			{
				this._current_offset = Convert.ToInt32(value);
			}
		}

		// Token: 0x040010BC RID: 4284
		private const int _EOD = 0;

		// Token: 0x040010BD RID: 4285
		private bool _closed;

		// Token: 0x040010BE RID: 4286
		private int _current_offset;

		// Token: 0x040010BF RID: 4287
		private POIFSDocument _document;

		// Token: 0x040010C0 RID: 4288
		private int _document_size;

		// Token: 0x040010C1 RID: 4289
		private byte[] _tiny_buffer;
	}
}
