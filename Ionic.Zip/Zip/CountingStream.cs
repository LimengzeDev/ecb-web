using System;
using System.IO;

namespace Ionic.Zip
{
	// Token: 0x02000022 RID: 34
	internal class CountingStream : Stream
	{
		// Token: 0x06000111 RID: 273 RVA: 0x000066C0 File Offset: 0x000048C0
		public CountingStream(Stream s)
		{
			this._s = s;
			try
			{
				this._initialOffset = this._s.Position;
			}
			catch
			{
				this._initialOffset = 0L;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00006710 File Offset: 0x00004910
		public Stream WrappedStream
		{
			get
			{
				return this._s;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00006718 File Offset: 0x00004918
		public long BytesWritten
		{
			get
			{
				return this._bytesWritten;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00006720 File Offset: 0x00004920
		public long BytesRead
		{
			get
			{
				return this._bytesRead;
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00006728 File Offset: 0x00004928
		public void Adjust(long delta)
		{
			this._bytesWritten -= delta;
			if (this._bytesWritten < 0L)
			{
				throw new InvalidOperationException();
			}
			if (this._s is CountingStream)
			{
				((CountingStream)this._s).Adjust(delta);
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000677C File Offset: 0x0000497C
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = this._s.Read(buffer, offset, count);
			this._bytesRead += (long)num;
			return num;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000067AC File Offset: 0x000049AC
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (count == 0)
			{
				return;
			}
			this._s.Write(buffer, offset, count);
			this._bytesWritten += (long)count;
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000118 RID: 280 RVA: 0x000067D4 File Offset: 0x000049D4
		public override bool CanRead
		{
			get
			{
				return this._s.CanRead;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000119 RID: 281 RVA: 0x000067E4 File Offset: 0x000049E4
		public override bool CanSeek
		{
			get
			{
				return this._s.CanSeek;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600011A RID: 282 RVA: 0x000067F4 File Offset: 0x000049F4
		public override bool CanWrite
		{
			get
			{
				return this._s.CanWrite;
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00006804 File Offset: 0x00004A04
		public override void Flush()
		{
			this._s.Flush();
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00006814 File Offset: 0x00004A14
		public override long Length
		{
			get
			{
				return this._s.Length;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00006824 File Offset: 0x00004A24
		public long ComputedPosition
		{
			get
			{
				return this._initialOffset + this._bytesWritten;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00006834 File Offset: 0x00004A34
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00006844 File Offset: 0x00004A44
		public override long Position
		{
			get
			{
				return this._s.Position;
			}
			set
			{
				this._s.Seek(value, SeekOrigin.Begin);
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00006854 File Offset: 0x00004A54
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this._s.Seek(offset, origin);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00006864 File Offset: 0x00004A64
		public override void SetLength(long value)
		{
			this._s.SetLength(value);
		}

		// Token: 0x040000A2 RID: 162
		private Stream _s;

		// Token: 0x040000A3 RID: 163
		private long _bytesWritten;

		// Token: 0x040000A4 RID: 164
		private long _bytesRead;

		// Token: 0x040000A5 RID: 165
		private long _initialOffset;
	}
}
