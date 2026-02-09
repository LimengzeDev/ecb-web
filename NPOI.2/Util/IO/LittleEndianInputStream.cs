using System;
using System.IO;

namespace NPOI.Util.IO
{
	// Token: 0x02000159 RID: 345
	public class LittleEndianInputStream : LittleEndianInput
	{
		// Token: 0x06000CEE RID: 3310 RVA: 0x00020652 File Offset: 0x0001E852
		public int Available()
		{
			return (int)(this.in1.Length - this.in1.Position);
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x0002066C File Offset: 0x0001E86C
		public LittleEndianInputStream(Stream is1)
		{
			this.in1 = is1;
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x0002067B File Offset: 0x0001E87B
		public int ReadByte()
		{
			return (int)((byte)this.ReadUByte());
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x00020684 File Offset: 0x0001E884
		public int ReadUByte()
		{
			int num;
			try
			{
				num = this.in1.ReadByte();
			}
			catch (IOException)
			{
				throw;
			}
			LittleEndianInputStream.CheckEOF(num);
			return num;
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x000206BC File Offset: 0x0001E8BC
		public double ReadDouble()
		{
			return BitConverter.Int64BitsToDouble(this.ReadLong());
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x000206CC File Offset: 0x0001E8CC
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
			catch (IOException)
			{
				throw;
			}
			LittleEndianInputStream.CheckEOF(num | num2 | num3 | num4);
			return (num4 << 24) + (num3 << 16) + (num2 << 8) + num;
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x0002073C File Offset: 0x0001E93C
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
			catch (IOException)
			{
				throw;
			}
			LittleEndianInputStream.CheckEOF(num | num2 | num3 | num4 | num5 | num6 | num7 | num8);
			return ((long)num8 << 56) + ((long)num7 << 48) + ((long)num6 << 40) + ((long)num5 << 32) + ((long)num4 << 24) + (long)((long)num3 << 16) + (long)((long)num2 << 8) + (long)num;
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x0002080C File Offset: 0x0001EA0C
		public short ReadShort()
		{
			return (short)this.ReadUShort();
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x00020818 File Offset: 0x0001EA18
		public int ReadUShort()
		{
			int num;
			int num2;
			try
			{
				num = this.in1.ReadByte();
				num2 = this.in1.ReadByte();
			}
			catch (IOException)
			{
				throw;
			}
			LittleEndianInputStream.CheckEOF(num | num2);
			return (num2 << 8) + num;
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x00020860 File Offset: 0x0001EA60
		private static void CheckEOF(int value)
		{
			if (value < 0)
			{
				throw new Exception("Unexpected end-of-file");
			}
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x00020871 File Offset: 0x0001EA71
		public void ReadFully(byte[] buf)
		{
			this.ReadFully(buf, 0, buf.Length);
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x00020880 File Offset: 0x0001EA80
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
				catch (IOException)
				{
					throw;
				}
				buf[i] = b;
			}
		}

		// Token: 0x040004D5 RID: 1237
		private Stream in1;
	}
}
