using System;
using System.IO;
using NPOI.Util;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x020001FD RID: 509
	public class DocumentOutputStream : MemoryStream
	{
		// Token: 0x060012A2 RID: 4770 RVA: 0x00043233 File Offset: 0x00041433
		public DocumentOutputStream(Stream stream, int limit)
		{
			this._stream = stream;
			this._limit = limit;
			this._written = 0;
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x00043250 File Offset: 0x00041450
		public void Write(int b)
		{
			this.LimitCheck(1);
			this._stream.WriteByte((byte)b);
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x00043266 File Offset: 0x00041466
		public void Write(byte[] b)
		{
			this.Write(b, 0, b.Length);
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x00043273 File Offset: 0x00041473
		public override void Write(byte[] b, int off, int len)
		{
			this.LimitCheck(len);
			this._stream.Write(b, off, len);
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x0004328A File Offset: 0x0004148A
		public override void Flush()
		{
			this._stream.Flush();
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x00043297 File Offset: 0x00041497
		public override void Close()
		{
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x0004329C File Offset: 0x0004149C
		public void WriteFiller(int totalLimit, byte Fill)
		{
			if (totalLimit > this._written)
			{
				byte[] array = new byte[totalLimit - this._written];
				Arrays.Fill(array, Fill);
				this._stream.Write(array, 0, array.Length);
			}
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x000432D7 File Offset: 0x000414D7
		private void LimitCheck(int toBeWritten)
		{
			if (this._written + toBeWritten > this._limit)
			{
				throw new IOException("tried to write too much data");
			}
			this._written += toBeWritten;
		}

		// Token: 0x04000AA2 RID: 2722
		private Stream _stream;

		// Token: 0x04000AA3 RID: 2723
		private int _limit;

		// Token: 0x04000AA4 RID: 2724
		private int _written;
	}
}
