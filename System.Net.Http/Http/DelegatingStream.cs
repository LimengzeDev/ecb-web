using System;
using System.IO;

namespace System.Net.Http
{
	// Token: 0x0200000B RID: 11
	internal abstract class DelegatingStream : Stream
	{
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000070 RID: 112 RVA: 0x0000356B File Offset: 0x0000176B
		public override bool CanRead
		{
			get
			{
				return this.innerStream.CanRead;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00003578 File Offset: 0x00001778
		public override bool CanSeek
		{
			get
			{
				return this.innerStream.CanSeek;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00003585 File Offset: 0x00001785
		public override bool CanWrite
		{
			get
			{
				return this.innerStream.CanWrite;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00003592 File Offset: 0x00001792
		public override long Length
		{
			get
			{
				return this.innerStream.Length;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000074 RID: 116 RVA: 0x0000359F File Offset: 0x0000179F
		// (set) Token: 0x06000075 RID: 117 RVA: 0x000035AC File Offset: 0x000017AC
		public override long Position
		{
			get
			{
				return this.innerStream.Position;
			}
			set
			{
				this.innerStream.Position = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000076 RID: 118 RVA: 0x000035BA File Offset: 0x000017BA
		// (set) Token: 0x06000077 RID: 119 RVA: 0x000035C7 File Offset: 0x000017C7
		public override int ReadTimeout
		{
			get
			{
				return this.innerStream.ReadTimeout;
			}
			set
			{
				this.innerStream.ReadTimeout = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000078 RID: 120 RVA: 0x000035D5 File Offset: 0x000017D5
		public override bool CanTimeout
		{
			get
			{
				return this.innerStream.CanTimeout;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000079 RID: 121 RVA: 0x000035E2 File Offset: 0x000017E2
		// (set) Token: 0x0600007A RID: 122 RVA: 0x000035EF File Offset: 0x000017EF
		public override int WriteTimeout
		{
			get
			{
				return this.innerStream.WriteTimeout;
			}
			set
			{
				this.innerStream.WriteTimeout = value;
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000035FD File Offset: 0x000017FD
		protected DelegatingStream(Stream innerStream)
		{
			this.innerStream = innerStream;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000360C File Offset: 0x0000180C
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.innerStream.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003623 File Offset: 0x00001823
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.innerStream.Seek(offset, origin);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00003632 File Offset: 0x00001832
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this.innerStream.Read(buffer, offset, count);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003642 File Offset: 0x00001842
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.innerStream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003656 File Offset: 0x00001856
		public override int EndRead(IAsyncResult asyncResult)
		{
			return this.innerStream.EndRead(asyncResult);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003664 File Offset: 0x00001864
		public override int ReadByte()
		{
			return this.innerStream.ReadByte();
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003671 File Offset: 0x00001871
		public override void Flush()
		{
			this.innerStream.Flush();
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000367E File Offset: 0x0000187E
		public override void SetLength(long value)
		{
			this.innerStream.SetLength(value);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000368C File Offset: 0x0000188C
		public override void Write(byte[] buffer, int offset, int count)
		{
			this.innerStream.Write(buffer, offset, count);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000369C File Offset: 0x0000189C
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this.innerStream.BeginWrite(buffer, offset, count, callback, state);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000036B0 File Offset: 0x000018B0
		public override void EndWrite(IAsyncResult asyncResult)
		{
			this.innerStream.EndWrite(asyncResult);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000036BE File Offset: 0x000018BE
		public override void WriteByte(byte value)
		{
			this.innerStream.WriteByte(value);
		}

		// Token: 0x04000018 RID: 24
		private Stream innerStream;
	}
}
