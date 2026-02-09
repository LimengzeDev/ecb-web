using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x02000309 RID: 777
	internal class CloseIgnoringInputStream : Stream
	{
		// Token: 0x06001D51 RID: 7505 RVA: 0x00066E96 File Offset: 0x00065096
		public CloseIgnoringInputStream(Stream stream)
		{
			this._is = stream;
		}

		// Token: 0x06001D52 RID: 7506 RVA: 0x00066EA5 File Offset: 0x000650A5
		public int Read()
		{
			return this._is.ReadByte();
		}

		// Token: 0x06001D53 RID: 7507 RVA: 0x00066EB2 File Offset: 0x000650B2
		public override int Read(byte[] b, int off, int len)
		{
			return this._is.Read(b, off, len);
		}

		// Token: 0x06001D54 RID: 7508 RVA: 0x00066EC2 File Offset: 0x000650C2
		public override void Close()
		{
		}

		// Token: 0x06001D55 RID: 7509 RVA: 0x00066EC4 File Offset: 0x000650C4
		public override void Flush()
		{
		}

		// Token: 0x06001D56 RID: 7510 RVA: 0x00066EC6 File Offset: 0x000650C6
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x06001D57 RID: 7511 RVA: 0x00066ECA File Offset: 0x000650CA
		public override void SetLength(long value)
		{
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06001D58 RID: 7512 RVA: 0x00066ECC File Offset: 0x000650CC
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06001D59 RID: 7513 RVA: 0x00066ECF File Offset: 0x000650CF
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06001D5A RID: 7514 RVA: 0x00066ED2 File Offset: 0x000650D2
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06001D5B RID: 7515 RVA: 0x00066ED5 File Offset: 0x000650D5
		public override long Length
		{
			get
			{
				return this._is.Length;
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06001D5C RID: 7516 RVA: 0x00066EE2 File Offset: 0x000650E2
		// (set) Token: 0x06001D5D RID: 7517 RVA: 0x00066EEF File Offset: 0x000650EF
		public override long Position
		{
			get
			{
				return this._is.Position;
			}
			set
			{
				this._is.Position = value;
			}
		}

		// Token: 0x06001D5E RID: 7518 RVA: 0x00066EFD File Offset: 0x000650FD
		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		// Token: 0x0400109E RID: 4254
		private Stream _is;
	}
}
