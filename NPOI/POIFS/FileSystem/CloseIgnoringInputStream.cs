using System;
using System.IO;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x020001FA RID: 506
	internal class CloseIgnoringInputStream : Stream
	{
		// Token: 0x06001265 RID: 4709 RVA: 0x00042D61 File Offset: 0x00040F61
		public CloseIgnoringInputStream(Stream stream)
		{
			this._is = stream;
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x00042D70 File Offset: 0x00040F70
		public int Read()
		{
			return this._is.ReadByte();
		}

		// Token: 0x06001267 RID: 4711 RVA: 0x00042D7D File Offset: 0x00040F7D
		public override int Read(byte[] b, int off, int len)
		{
			return this._is.Read(b, off, len);
		}

		// Token: 0x06001268 RID: 4712 RVA: 0x00042D8D File Offset: 0x00040F8D
		public override void Close()
		{
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x00042D8F File Offset: 0x00040F8F
		public override void Flush()
		{
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x00042D91 File Offset: 0x00040F91
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x00042D95 File Offset: 0x00040F95
		public override void SetLength(long value)
		{
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x0600126C RID: 4716 RVA: 0x00042D97 File Offset: 0x00040F97
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x0600126D RID: 4717 RVA: 0x00042D9A File Offset: 0x00040F9A
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x0600126E RID: 4718 RVA: 0x00042D9D File Offset: 0x00040F9D
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x0600126F RID: 4719 RVA: 0x00042DA0 File Offset: 0x00040FA0
		public override long Length
		{
			get
			{
				return this._is.Length;
			}
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06001270 RID: 4720 RVA: 0x00042DAD File Offset: 0x00040FAD
		// (set) Token: 0x06001271 RID: 4721 RVA: 0x00042DBA File Offset: 0x00040FBA
		public override long Position
		{
			get
			{
				return this._is.Position;
			}
			set
			{
				this._is.Position = (long)Convert.ToInt32(value);
			}
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x00042DCE File Offset: 0x00040FCE
		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		// Token: 0x04000A98 RID: 2712
		private Stream _is;
	}
}
