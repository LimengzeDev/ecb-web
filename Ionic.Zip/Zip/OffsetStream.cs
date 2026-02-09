using System;
using System.IO;

namespace Ionic.Zip
{
	// Token: 0x02000008 RID: 8
	internal class OffsetStream : Stream, IDisposable
	{
		// Token: 0x0600007D RID: 125 RVA: 0x000034C8 File Offset: 0x000016C8
		public OffsetStream(Stream s)
		{
			this._originalPosition = s.Position;
			this._innerStream = s;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000034E4 File Offset: 0x000016E4
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this._innerStream.Read(buffer, offset, count);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000034F4 File Offset: 0x000016F4
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000080 RID: 128 RVA: 0x000034FC File Offset: 0x000016FC
		public override bool CanRead
		{
			get
			{
				return this._innerStream.CanRead;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0000350C File Offset: 0x0000170C
		public override bool CanSeek
		{
			get
			{
				return this._innerStream.CanSeek;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000082 RID: 130 RVA: 0x0000351C File Offset: 0x0000171C
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003520 File Offset: 0x00001720
		public override void Flush()
		{
			this._innerStream.Flush();
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00003530 File Offset: 0x00001730
		public override long Length
		{
			get
			{
				return this._innerStream.Length;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00003540 File Offset: 0x00001740
		// (set) Token: 0x06000086 RID: 134 RVA: 0x00003554 File Offset: 0x00001754
		public override long Position
		{
			get
			{
				return this._innerStream.Position - this._originalPosition;
			}
			set
			{
				this._innerStream.Position = this._originalPosition + value;
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000356C File Offset: 0x0000176C
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this._innerStream.Seek(this._originalPosition + offset, origin) - this._originalPosition;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000358C File Offset: 0x0000178C
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00003594 File Offset: 0x00001794
		void IDisposable.Dispose()
		{
			this.Close();
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000359C File Offset: 0x0000179C
		public override void Close()
		{
			base.Close();
		}

		// Token: 0x04000041 RID: 65
		private long _originalPosition;

		// Token: 0x04000042 RID: 66
		private Stream _innerStream;
	}
}
