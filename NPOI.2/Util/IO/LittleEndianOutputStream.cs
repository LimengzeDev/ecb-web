using System;
using System.IO;

namespace NPOI.Util.IO
{
	// Token: 0x020003B6 RID: 950
	public class LittleEndianOutputStream : LittleEndianOutput, IDisposable
	{
		// Token: 0x06002292 RID: 8850 RVA: 0x00065560 File Offset: 0x00063760
		public void Dispose()
		{
			this.out1.Dispose();
		}

		// Token: 0x06002293 RID: 8851 RVA: 0x0006556D File Offset: 0x0006376D
		public LittleEndianOutputStream(Stream out1)
		{
			this.out1 = out1;
		}

		// Token: 0x06002294 RID: 8852 RVA: 0x0006557C File Offset: 0x0006377C
		public void WriteByte(int v)
		{
			try
			{
				this.out1.WriteByte((byte)v);
			}
			catch (IOException)
			{
				throw;
			}
		}

		// Token: 0x06002295 RID: 8853 RVA: 0x000655AC File Offset: 0x000637AC
		public void WriteDouble(double v)
		{
			this.WriteLong(BitConverter.DoubleToInt64Bits(v));
		}

		// Token: 0x06002296 RID: 8854 RVA: 0x000655BC File Offset: 0x000637BC
		public void WriteInt(int v)
		{
			int num = v >> 24 & 255;
			int num2 = v >> 16 & 255;
			int num3 = v >> 8 & 255;
			int num4 = v & 255;
			try
			{
				this.out1.WriteByte((byte)num4);
				this.out1.WriteByte((byte)num3);
				this.out1.WriteByte((byte)num2);
				this.out1.WriteByte((byte)num);
			}
			catch (IOException)
			{
				throw;
			}
		}

		// Token: 0x06002297 RID: 8855 RVA: 0x0006563C File Offset: 0x0006383C
		public void WriteLong(long v)
		{
			this.WriteInt((int)v);
			this.WriteInt((int)(v >> 32));
		}

		// Token: 0x06002298 RID: 8856 RVA: 0x00065654 File Offset: 0x00063854
		public void WriteShort(int v)
		{
			int num = v >> 8 & 255;
			int num2 = v & 255;
			this.out1.WriteByte((byte)num2);
			this.out1.WriteByte((byte)num);
		}

		// Token: 0x06002299 RID: 8857 RVA: 0x0006568D File Offset: 0x0006388D
		public void Write(byte[] b)
		{
			this.out1.Write(b, 0, b.Length);
		}

		// Token: 0x0600229A RID: 8858 RVA: 0x0006569F File Offset: 0x0006389F
		public void Write(byte[] b, int off, int len)
		{
			this.out1.Write(b, off, len);
		}

		// Token: 0x0400104B RID: 4171
		private Stream out1;
	}
}
