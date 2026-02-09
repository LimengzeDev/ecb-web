using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x02000589 RID: 1417
	public class LittleEndianOutputStream : ILittleEndianOutput, IDisposable
	{
		// Token: 0x06003027 RID: 12327 RVA: 0x0009CE1C File Offset: 0x0009B01C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06003028 RID: 12328 RVA: 0x0009CE2B File Offset: 0x0009B02B
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.out1 != null)
			{
				this.out1.Dispose();
				this.out1 = null;
			}
		}

		// Token: 0x06003029 RID: 12329 RVA: 0x0009CE4A File Offset: 0x0009B04A
		public LittleEndianOutputStream(Stream out1)
		{
			this.out1 = out1;
		}

		// Token: 0x0600302A RID: 12330 RVA: 0x0009CE5C File Offset: 0x0009B05C
		public void WriteByte(int v)
		{
			try
			{
				this.out1.WriteByte((byte)v);
			}
			catch (IOException e)
			{
				throw new RuntimeException(e);
			}
		}

		// Token: 0x0600302B RID: 12331 RVA: 0x0009CE90 File Offset: 0x0009B090
		public void WriteDouble(double v)
		{
			this.WriteLong(BitConverter.DoubleToInt64Bits(v));
		}

		// Token: 0x0600302C RID: 12332 RVA: 0x0009CEA0 File Offset: 0x0009B0A0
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
			catch (IOException e)
			{
				throw new RuntimeException(e);
			}
		}

		// Token: 0x0600302D RID: 12333 RVA: 0x0009CF28 File Offset: 0x0009B128
		public void WriteLong(long v)
		{
			this.WriteInt((int)v);
			this.WriteInt((int)(v >> 32));
		}

		// Token: 0x0600302E RID: 12334 RVA: 0x0009CF40 File Offset: 0x0009B140
		public void WriteShort(int v)
		{
			int num = v >> 8 & 255;
			int num2 = v & 255;
			try
			{
				this.out1.WriteByte((byte)num2);
				this.out1.WriteByte((byte)num);
			}
			catch (IOException e)
			{
				throw new RuntimeException(e);
			}
		}

		// Token: 0x0600302F RID: 12335 RVA: 0x0009CF94 File Offset: 0x0009B194
		public void Write(byte[] b)
		{
			try
			{
				this.out1.Write(b, 0, b.Length);
			}
			catch (IOException e)
			{
				throw new RuntimeException(e);
			}
		}

		// Token: 0x06003030 RID: 12336 RVA: 0x0009CFCC File Offset: 0x0009B1CC
		public void Write(byte[] b, int off, int len)
		{
			try
			{
				this.out1.Write(b, off, len);
			}
			catch (IOException e)
			{
				throw new RuntimeException(e);
			}
		}

		// Token: 0x06003031 RID: 12337 RVA: 0x0009D004 File Offset: 0x0009B204
		public void Flush()
		{
			this.out1.Flush();
		}

		// Token: 0x040017EC RID: 6124
		private Stream out1;
	}
}
