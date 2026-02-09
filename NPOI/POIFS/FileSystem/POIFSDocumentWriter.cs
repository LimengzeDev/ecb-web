using System;
using System.IO;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000315 RID: 789
	[Obsolete]
	public class POIFSDocumentWriter : Stream
	{
		// Token: 0x06001DDF RID: 7647 RVA: 0x000681ED File Offset: 0x000663ED
		public POIFSDocumentWriter(Stream stream, int limit)
		{
			this.stream = stream;
			this.limit = limit;
			this.written = 0;
		}

		// Token: 0x06001DE0 RID: 7648 RVA: 0x0006820A File Offset: 0x0006640A
		public override void Close()
		{
			this.stream.Close();
		}

		// Token: 0x06001DE1 RID: 7649 RVA: 0x00068217 File Offset: 0x00066417
		public override void Flush()
		{
			this.stream.Flush();
		}

		// Token: 0x06001DE2 RID: 7650 RVA: 0x00068224 File Offset: 0x00066424
		private void LimitCheck(int toBeWritten)
		{
			if (this.written + toBeWritten > this.limit)
			{
				throw new IOException("tried to write too much data");
			}
			this.written += toBeWritten;
		}

		// Token: 0x06001DE3 RID: 7651 RVA: 0x0006824F File Offset: 0x0006644F
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001DE4 RID: 7652 RVA: 0x00068256 File Offset: 0x00066456
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x06001DE5 RID: 7653 RVA: 0x0006825A File Offset: 0x0006645A
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001DE6 RID: 7654 RVA: 0x00068261 File Offset: 0x00066461
		public void Write(int b)
		{
			this.LimitCheck(1);
			this.stream.WriteByte((byte)b);
		}

		// Token: 0x06001DE7 RID: 7655 RVA: 0x00068277 File Offset: 0x00066477
		public void Write(byte[] b)
		{
			this.Write(b, 0, b.Length);
		}

		// Token: 0x06001DE8 RID: 7656 RVA: 0x00068284 File Offset: 0x00066484
		public override void Write(byte[] b, int off, int len)
		{
			this.LimitCheck(len);
			this.stream.Write(b, off, len);
		}

		// Token: 0x06001DE9 RID: 7657 RVA: 0x0006829B File Offset: 0x0006649B
		public override void WriteByte(byte b)
		{
			this.LimitCheck(1);
			this.stream.WriteByte(b);
		}

		// Token: 0x06001DEA RID: 7658 RVA: 0x000682B0 File Offset: 0x000664B0
		public virtual void WriteFiller(int totalLimit, byte fill)
		{
			if (totalLimit > this.written)
			{
				byte[] array = new byte[totalLimit - this.written];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = fill;
				}
				this.stream.Write(array, 0, array.Length);
			}
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06001DEB RID: 7659 RVA: 0x000682F6 File Offset: 0x000664F6
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06001DEC RID: 7660 RVA: 0x000682F9 File Offset: 0x000664F9
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06001DED RID: 7661 RVA: 0x000682FC File Offset: 0x000664FC
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06001DEE RID: 7662 RVA: 0x000682FF File Offset: 0x000664FF
		public override long Length
		{
			get
			{
				return this.stream.Length;
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06001DEF RID: 7663 RVA: 0x0006830C File Offset: 0x0006650C
		// (set) Token: 0x06001DF0 RID: 7664 RVA: 0x00068319 File Offset: 0x00066519
		public override long Position
		{
			get
			{
				return this.stream.Position;
			}
			set
			{
				this.stream.Position = value;
			}
		}

		// Token: 0x040010C2 RID: 4290
		private int limit;

		// Token: 0x040010C3 RID: 4291
		private Stream stream;

		// Token: 0x040010C4 RID: 4292
		private int written;
	}
}
