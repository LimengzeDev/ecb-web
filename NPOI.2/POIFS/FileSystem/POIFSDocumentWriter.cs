using System;
using System.IO;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000241 RID: 577
	public class POIFSDocumentWriter : Stream
	{
		// Token: 0x0600151B RID: 5403 RVA: 0x000391CF File Offset: 0x000373CF
		public POIFSDocumentWriter(Stream stream, int limit)
		{
			this.stream = stream;
			this.limit = limit;
			this.written = 0;
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x000391EC File Offset: 0x000373EC
		public override void Close()
		{
			this.stream.Close();
		}

		// Token: 0x0600151D RID: 5405 RVA: 0x000391F9 File Offset: 0x000373F9
		public override void Flush()
		{
			this.stream.Flush();
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x00039206 File Offset: 0x00037406
		private void LimitCheck(int toBeWritten)
		{
			if (this.written + toBeWritten > this.limit)
			{
				throw new IOException("tried to write too much data");
			}
			this.written += toBeWritten;
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x00039231 File Offset: 0x00037431
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001520 RID: 5408 RVA: 0x00039238 File Offset: 0x00037438
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x06001521 RID: 5409 RVA: 0x0003923C File Offset: 0x0003743C
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001522 RID: 5410 RVA: 0x00039243 File Offset: 0x00037443
		public void Write(byte[] b)
		{
			this.Write(b, 0, b.Length);
		}

		// Token: 0x06001523 RID: 5411 RVA: 0x00039250 File Offset: 0x00037450
		public override void Write(byte[] b, int off, int len)
		{
			this.LimitCheck(len);
			this.stream.Write(b, off, len);
		}

		// Token: 0x06001524 RID: 5412 RVA: 0x00039267 File Offset: 0x00037467
		public override void WriteByte(byte b)
		{
			this.LimitCheck(1);
			this.stream.WriteByte(b);
		}

		// Token: 0x06001525 RID: 5413 RVA: 0x0003927C File Offset: 0x0003747C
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

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06001526 RID: 5414 RVA: 0x000392C2 File Offset: 0x000374C2
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06001527 RID: 5415 RVA: 0x000392C5 File Offset: 0x000374C5
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001528 RID: 5416 RVA: 0x000392C8 File Offset: 0x000374C8
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001529 RID: 5417 RVA: 0x000392CB File Offset: 0x000374CB
		public override long Length
		{
			get
			{
				return this.stream.Length;
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x0600152A RID: 5418 RVA: 0x000392D8 File Offset: 0x000374D8
		// (set) Token: 0x0600152B RID: 5419 RVA: 0x000392E5 File Offset: 0x000374E5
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

		// Token: 0x0400095E RID: 2398
		private int limit;

		// Token: 0x0400095F RID: 2399
		private Stream stream;

		// Token: 0x04000960 RID: 2400
		private int written;
	}
}
