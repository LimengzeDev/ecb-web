using System;
using System.IO;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000242 RID: 578
	public class POIFSDocumentReader : Stream
	{
		// Token: 0x0600152C RID: 5420 RVA: 0x000392F4 File Offset: 0x000374F4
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

		// Token: 0x0600152D RID: 5421 RVA: 0x0003934C File Offset: 0x0003754C
		public POIFSDocumentReader(POIFSDocument document)
		{
			this._current_offset = 0;
			this._document_size = document.Size;
			this._closed = false;
			this._tiny_buffer = null;
			this._document = document;
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x0600152E RID: 5422 RVA: 0x0003937C File Offset: 0x0003757C
		private bool EOD
		{
			get
			{
				return this._current_offset == this._document_size;
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x0600152F RID: 5423 RVA: 0x0003938C File Offset: 0x0003758C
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

		// Token: 0x06001530 RID: 5424 RVA: 0x000393AF File Offset: 0x000375AF
		public override void Close()
		{
			this._closed = true;
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x000393B8 File Offset: 0x000375B8
		private void DieIfClosed()
		{
			if (this._closed)
			{
				throw new IOException("cannot perform requested operation on a closed stream");
			}
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x000393CD File Offset: 0x000375CD
		public override void Flush()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x000393D4 File Offset: 0x000375D4
		public int Read(byte[] b)
		{
			return this.Read(b, 0, b.Length);
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x000393E4 File Offset: 0x000375E4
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

		// Token: 0x06001535 RID: 5429 RVA: 0x0003948C File Offset: 0x0003768C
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

		// Token: 0x06001536 RID: 5430 RVA: 0x000394F0 File Offset: 0x000376F0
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

		// Token: 0x06001537 RID: 5431 RVA: 0x0003959C File Offset: 0x0003779C
		public override void SetLength(long value)
		{
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x000395A0 File Offset: 0x000377A0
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

		// Token: 0x06001539 RID: 5433 RVA: 0x000395F9 File Offset: 0x000377F9
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x0600153A RID: 5434 RVA: 0x00039600 File Offset: 0x00037800
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x0600153B RID: 5435 RVA: 0x00039603 File Offset: 0x00037803
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x0600153C RID: 5436 RVA: 0x00039606 File Offset: 0x00037806
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x0600153D RID: 5437 RVA: 0x00039609 File Offset: 0x00037809
		public override long Length
		{
			get
			{
				return (long)this._document_size;
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x0600153E RID: 5438 RVA: 0x00039612 File Offset: 0x00037812
		// (set) Token: 0x0600153F RID: 5439 RVA: 0x0003961B File Offset: 0x0003781B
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

		// Token: 0x04000961 RID: 2401
		private const int _EOD = 0;

		// Token: 0x04000962 RID: 2402
		private bool _closed;

		// Token: 0x04000963 RID: 2403
		private int _current_offset;

		// Token: 0x04000964 RID: 2404
		private POIFSDocument _document;

		// Token: 0x04000965 RID: 2405
		private int _document_size;

		// Token: 0x04000966 RID: 2406
		private byte[] _tiny_buffer;
	}
}
