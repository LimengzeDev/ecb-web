using System;
using System.IO;
using NPOI.Util;

namespace NPOI.POIFS.NIO
{
	// Token: 0x0200020D RID: 525
	public class ByteArrayBackedDataSource : DataSource
	{
		// Token: 0x06001374 RID: 4980 RVA: 0x000463F2 File Offset: 0x000445F2
		public ByteArrayBackedDataSource(byte[] data, int size)
		{
			this.buffer = data;
			this.size = (long)size;
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x00046409 File Offset: 0x00044609
		public ByteArrayBackedDataSource(byte[] data) : this(data, data.Length)
		{
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x00046418 File Offset: 0x00044618
		public override ByteBuffer Read(int length, long position)
		{
			if (position >= this.size)
			{
				throw new IndexOutOfRangeException(string.Concat(new object[]
				{
					"Unable to read ",
					length,
					" bytes from ",
					position,
					" in stream of length ",
					this.size
				}));
			}
			int length2 = (int)Math.Min((long)length, this.size - position);
			return ByteBuffer.CreateBuffer(this.buffer, (int)position, length2);
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x00046498 File Offset: 0x00044698
		public override void Write(ByteBuffer src, long position)
		{
			long num = position + (long)src.Length;
			if (num > (long)this.buffer.Length)
			{
				this.Extend(num);
			}
			src.Read(this.buffer, (int)position, src.Length);
			if (num > this.size)
			{
				this.size = num;
			}
		}

		// Token: 0x06001378 RID: 4984 RVA: 0x000464E8 File Offset: 0x000446E8
		private void Extend(long length)
		{
			long num = length - (long)this.buffer.Length;
			if ((double)num < (double)this.buffer.Length * 0.25)
			{
				num = (long)((double)this.buffer.Length * 0.25);
			}
			if (num < 4096L)
			{
				num = 4096L;
			}
			byte[] destinationArray = new byte[(int)(num + (long)this.buffer.Length)];
			Array.Copy(this.buffer, 0, destinationArray, 0, (int)this.size);
			this.buffer = destinationArray;
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x0004656B File Offset: 0x0004476B
		public override void CopyTo(Stream stream)
		{
			stream.Write(this.buffer, 0, (int)this.size);
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x0600137A RID: 4986 RVA: 0x00046581 File Offset: 0x00044781
		public override long Size
		{
			get
			{
				return this.size;
			}
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x00046589 File Offset: 0x00044789
		public override void Close()
		{
			this.buffer = null;
			this.size = -1L;
		}

		// Token: 0x04000AE7 RID: 2791
		private byte[] buffer;

		// Token: 0x04000AE8 RID: 2792
		private long size;
	}
}
