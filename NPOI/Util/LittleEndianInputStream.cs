using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x02000588 RID: 1416
	public class LittleEndianInputStream : ILittleEndianInput
	{
		// Token: 0x0600301B RID: 12315 RVA: 0x0009CB8E File Offset: 0x0009AD8E
		public int Available()
		{
			return (int)(this.in1.Length - this.in1.Position);
		}

		// Token: 0x0600301C RID: 12316 RVA: 0x0009CBA8 File Offset: 0x0009ADA8
		public LittleEndianInputStream(Stream is1)
		{
			this.in1 = is1;
		}

		// Token: 0x0600301D RID: 12317 RVA: 0x0009CBB7 File Offset: 0x0009ADB7
		public int ReadByte()
		{
			return (int)((byte)this.ReadUByte());
		}

		// Token: 0x0600301E RID: 12318 RVA: 0x0009CBC0 File Offset: 0x0009ADC0
		public int ReadUByte()
		{
			int num;
			try
			{
				num = this.in1.ReadByte();
			}
			catch (IOException e)
			{
				throw new RuntimeException(e);
			}
			LittleEndianInputStream.CheckEOF(num);
			return num;
		}

		// Token: 0x0600301F RID: 12319 RVA: 0x0009CBFC File Offset: 0x0009ADFC
		public double ReadDouble()
		{
			return BitConverter.Int64BitsToDouble(this.ReadLong());
		}

		// Token: 0x06003020 RID: 12320 RVA: 0x0009CC0C File Offset: 0x0009AE0C
		public int ReadInt()
		{
			int num;
			int num2;
			int num3;
			int num4;
			try
			{
				num = this.in1.ReadByte();
				num2 = this.in1.ReadByte();
				num3 = this.in1.ReadByte();
				num4 = this.in1.ReadByte();
			}
			catch (IOException e)
			{
				throw new RuntimeException(e);
			}
			LittleEndianInputStream.CheckEOF(num | num2 | num3 | num4);
			return (num4 << 24) + (num3 << 16) + (num2 << 8) + num;
		}

		// Token: 0x06003021 RID: 12321 RVA: 0x0009CC80 File Offset: 0x0009AE80
		public long ReadLong()
		{
			int num;
			int num2;
			int num3;
			int num4;
			int num5;
			int num6;
			int num7;
			int num8;
			try
			{
				num = this.in1.ReadByte();
				num2 = this.in1.ReadByte();
				num3 = this.in1.ReadByte();
				num4 = this.in1.ReadByte();
				num5 = this.in1.ReadByte();
				num6 = this.in1.ReadByte();
				num7 = this.in1.ReadByte();
				num8 = this.in1.ReadByte();
			}
			catch (IOException e)
			{
				throw new RuntimeException(e);
			}
			LittleEndianInputStream.CheckEOF(num | num2 | num3 | num4 | num5 | num6 | num7 | num8);
			return ((long)num8 << 56) + ((long)num7 << 48) + ((long)num6 << 40) + ((long)num5 << 32) + ((long)num4 << 24) + (long)((long)num3 << 16) + (long)((long)num2 << 8) + (long)num;
		}

		// Token: 0x06003022 RID: 12322 RVA: 0x0009CD54 File Offset: 0x0009AF54
		public short ReadShort()
		{
			return (short)this.ReadUShort();
		}

		// Token: 0x06003023 RID: 12323 RVA: 0x0009CD60 File Offset: 0x0009AF60
		public int ReadUShort()
		{
			int num;
			int num2;
			try
			{
				num = this.in1.ReadByte();
				num2 = this.in1.ReadByte();
			}
			catch (IOException e)
			{
				throw new RuntimeException(e);
			}
			LittleEndianInputStream.CheckEOF(num | num2);
			return (num2 << 8) + num;
		}

		// Token: 0x06003024 RID: 12324 RVA: 0x0009CDAC File Offset: 0x0009AFAC
		private static void CheckEOF(int value)
		{
			if (value < 0)
			{
				throw new RuntimeException("Unexpected end-of-file");
			}
		}

		// Token: 0x06003025 RID: 12325 RVA: 0x0009CDBD File Offset: 0x0009AFBD
		public void ReadFully(byte[] buf)
		{
			this.ReadFully(buf, 0, buf.Length);
		}

		// Token: 0x06003026 RID: 12326 RVA: 0x0009CDCC File Offset: 0x0009AFCC
		public void ReadFully(byte[] buf, int off, int len)
		{
			int num = off + len;
			for (int i = off; i < num; i++)
			{
				byte b;
				try
				{
					b = (byte)this.in1.ReadByte();
				}
				catch (IOException e)
				{
					throw new RuntimeException(e);
				}
				LittleEndianInputStream.CheckEOF((int)b);
				buf[i] = b;
			}
		}

		// Token: 0x040017EB RID: 6123
		private Stream in1;
	}
}
