using System;
using System.Data.Common;
using System.IO;

namespace System.Data.SqlTypes
{
	// Token: 0x0200018A RID: 394
	internal sealed class SqlXmlStreamWrapper : Stream
	{
		// Token: 0x060017AB RID: 6059 RVA: 0x000AA1D0 File Offset: 0x000A95D0
		internal SqlXmlStreamWrapper(Stream stream)
		{
			this.m_stream = stream;
			this.m_lPosition = 0L;
			this.m_isClosed = false;
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060017AC RID: 6060 RVA: 0x000AA1FC File Offset: 0x000A95FC
		public override bool CanRead
		{
			get
			{
				return !this.IsStreamClosed() && this.m_stream.CanRead;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060017AD RID: 6061 RVA: 0x000AA220 File Offset: 0x000A9620
		public override bool CanSeek
		{
			get
			{
				return !this.IsStreamClosed() && this.m_stream.CanSeek;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060017AE RID: 6062 RVA: 0x000AA244 File Offset: 0x000A9644
		public override bool CanWrite
		{
			get
			{
				return !this.IsStreamClosed() && this.m_stream.CanWrite;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060017AF RID: 6063 RVA: 0x000AA268 File Offset: 0x000A9668
		public override long Length
		{
			get
			{
				this.ThrowIfStreamClosed("get_Length");
				this.ThrowIfStreamCannotSeek("get_Length");
				return this.m_stream.Length;
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060017B0 RID: 6064 RVA: 0x000AA298 File Offset: 0x000A9698
		// (set) Token: 0x060017B1 RID: 6065 RVA: 0x000AA2C4 File Offset: 0x000A96C4
		public override long Position
		{
			get
			{
				this.ThrowIfStreamClosed("get_Position");
				this.ThrowIfStreamCannotSeek("get_Position");
				return this.m_lPosition;
			}
			set
			{
				this.ThrowIfStreamClosed("set_Position");
				this.ThrowIfStreamCannotSeek("set_Position");
				if (value < 0L || value > this.m_stream.Length)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_lPosition = value;
			}
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x000AA30C File Offset: 0x000A970C
		public override long Seek(long offset, SeekOrigin origin)
		{
			this.ThrowIfStreamClosed("Seek");
			this.ThrowIfStreamCannotSeek("Seek");
			switch (origin)
			{
			case SeekOrigin.Begin:
				if (offset < 0L || offset > this.m_stream.Length)
				{
					throw new ArgumentOutOfRangeException("offset");
				}
				this.m_lPosition = offset;
				break;
			case SeekOrigin.Current:
			{
				long num = this.m_lPosition + offset;
				if (num < 0L || num > this.m_stream.Length)
				{
					throw new ArgumentOutOfRangeException("offset");
				}
				this.m_lPosition = num;
				break;
			}
			case SeekOrigin.End:
			{
				long num = this.m_stream.Length + offset;
				if (num < 0L || num > this.m_stream.Length)
				{
					throw new ArgumentOutOfRangeException("offset");
				}
				this.m_lPosition = num;
				break;
			}
			default:
				throw ADP.InvalidSeekOrigin("offset");
			}
			return this.m_lPosition;
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x000AA3E8 File Offset: 0x000A97E8
		public override int Read(byte[] buffer, int offset, int count)
		{
			this.ThrowIfStreamClosed("Read");
			this.ThrowIfStreamCannotRead("Read");
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0 || offset > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0 || count > buffer.Length - offset)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this.m_stream.CanSeek && this.m_stream.Position != this.m_lPosition)
			{
				this.m_stream.Seek(this.m_lPosition, SeekOrigin.Begin);
			}
			int num = this.m_stream.Read(buffer, offset, count);
			this.m_lPosition += (long)num;
			return num;
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x000AA498 File Offset: 0x000A9898
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.ThrowIfStreamClosed("Write");
			this.ThrowIfStreamCannotWrite("Write");
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0 || offset > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0 || count > buffer.Length - offset)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this.m_stream.CanSeek && this.m_stream.Position != this.m_lPosition)
			{
				this.m_stream.Seek(this.m_lPosition, SeekOrigin.Begin);
			}
			this.m_stream.Write(buffer, offset, count);
			this.m_lPosition += (long)count;
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x000AA548 File Offset: 0x000A9948
		public override int ReadByte()
		{
			this.ThrowIfStreamClosed("ReadByte");
			this.ThrowIfStreamCannotRead("ReadByte");
			if (this.m_stream.CanSeek && this.m_lPosition >= this.m_stream.Length)
			{
				return -1;
			}
			if (this.m_stream.CanSeek && this.m_stream.Position != this.m_lPosition)
			{
				this.m_stream.Seek(this.m_lPosition, SeekOrigin.Begin);
			}
			int result = this.m_stream.ReadByte();
			this.m_lPosition += 1L;
			return result;
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x000AA5DC File Offset: 0x000A99DC
		public override void WriteByte(byte value)
		{
			this.ThrowIfStreamClosed("WriteByte");
			this.ThrowIfStreamCannotWrite("WriteByte");
			if (this.m_stream.CanSeek && this.m_stream.Position != this.m_lPosition)
			{
				this.m_stream.Seek(this.m_lPosition, SeekOrigin.Begin);
			}
			this.m_stream.WriteByte(value);
			this.m_lPosition += 1L;
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x000AA650 File Offset: 0x000A9A50
		public override void SetLength(long value)
		{
			this.ThrowIfStreamClosed("SetLength");
			this.ThrowIfStreamCannotSeek("SetLength");
			this.m_stream.SetLength(value);
			if (this.m_lPosition > value)
			{
				this.m_lPosition = value;
			}
		}

		// Token: 0x060017B8 RID: 6072 RVA: 0x000AA690 File Offset: 0x000A9A90
		public override void Flush()
		{
			if (this.m_stream != null)
			{
				this.m_stream.Flush();
			}
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x000AA6B0 File Offset: 0x000A9AB0
		protected override void Dispose(bool disposing)
		{
			try
			{
				this.m_isClosed = true;
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x000AA6EC File Offset: 0x000A9AEC
		private void ThrowIfStreamCannotSeek(string method)
		{
			if (!this.m_stream.CanSeek)
			{
				throw new NotSupportedException(SQLResource.InvalidOpStreamNonSeekable(method));
			}
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x000AA714 File Offset: 0x000A9B14
		private void ThrowIfStreamCannotRead(string method)
		{
			if (!this.m_stream.CanRead)
			{
				throw new NotSupportedException(SQLResource.InvalidOpStreamNonReadable(method));
			}
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x000AA73C File Offset: 0x000A9B3C
		private void ThrowIfStreamCannotWrite(string method)
		{
			if (!this.m_stream.CanWrite)
			{
				throw new NotSupportedException(SQLResource.InvalidOpStreamNonWritable(method));
			}
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x000AA764 File Offset: 0x000A9B64
		private void ThrowIfStreamClosed(string method)
		{
			if (this.IsStreamClosed())
			{
				throw new ObjectDisposedException(SQLResource.InvalidOpStreamClosed(method));
			}
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x000AA788 File Offset: 0x000A9B88
		private bool IsStreamClosed()
		{
			return this.m_isClosed || this.m_stream == null || (!this.m_stream.CanRead && !this.m_stream.CanWrite && !this.m_stream.CanSeek);
		}

		// Token: 0x04000E58 RID: 3672
		private Stream m_stream;

		// Token: 0x04000E59 RID: 3673
		private long m_lPosition;

		// Token: 0x04000E5A RID: 3674
		private bool m_isClosed;
	}
}
