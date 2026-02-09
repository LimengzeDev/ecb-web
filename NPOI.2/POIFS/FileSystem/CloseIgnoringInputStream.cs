using System;
using System.IO;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x020000F9 RID: 249
	internal class CloseIgnoringInputStream : Stream
	{
		// Token: 0x060008CA RID: 2250 RVA: 0x00014C86 File Offset: 0x00012E86
		public CloseIgnoringInputStream(Stream stream)
		{
			this._is = stream;
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x00014C95 File Offset: 0x00012E95
		public int Read()
		{
			return this._is.ReadByte();
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00014CA2 File Offset: 0x00012EA2
		public override int Read(byte[] b, int off, int len)
		{
			return this._is.Read(b, off, len);
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00014CB2 File Offset: 0x00012EB2
		public override void Close()
		{
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x00014CB4 File Offset: 0x00012EB4
		public override void Flush()
		{
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x00014CB6 File Offset: 0x00012EB6
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x00014CBA File Offset: 0x00012EBA
		public override void SetLength(long value)
		{
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x060008D1 RID: 2257 RVA: 0x00014CBC File Offset: 0x00012EBC
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x00014CBF File Offset: 0x00012EBF
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x00014CC2 File Offset: 0x00012EC2
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x00014CC5 File Offset: 0x00012EC5
		public override long Length
		{
			get
			{
				return this._is.Length;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x060008D5 RID: 2261 RVA: 0x00014CD2 File Offset: 0x00012ED2
		// (set) Token: 0x060008D6 RID: 2262 RVA: 0x00014CDF File Offset: 0x00012EDF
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

		// Token: 0x060008D7 RID: 2263 RVA: 0x00014CF3 File Offset: 0x00012EF3
		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		// Token: 0x0400039B RID: 923
		private Stream _is;
	}
}
