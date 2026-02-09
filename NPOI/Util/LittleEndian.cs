using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x0200058B RID: 1419
	public class LittleEndian : LittleEndianConsts
	{
		// Token: 0x06003033 RID: 12339 RVA: 0x0009D019 File Offset: 0x0009B219
		private LittleEndian()
		{
		}

		// Token: 0x06003034 RID: 12340 RVA: 0x0009D024 File Offset: 0x0009B224
		public static short GetShort(byte[] data, int offset)
		{
			int num = (int)(data[offset] & byte.MaxValue);
			int num2 = (int)(data[offset + 1] & byte.MaxValue);
			return (short)((num2 << 8) + num);
		}

		// Token: 0x06003035 RID: 12341 RVA: 0x0009D050 File Offset: 0x0009B250
		public static int GetUShort(byte[] data, int offset)
		{
			int num = (int)(data[offset] & byte.MaxValue);
			int num2 = (int)(data[offset + 1] & byte.MaxValue);
			return (num2 << 8) + num;
		}

		// Token: 0x06003036 RID: 12342 RVA: 0x0009D078 File Offset: 0x0009B278
		public static short GetShort(byte[] data)
		{
			return LittleEndian.GetShort(data, 0);
		}

		// Token: 0x06003037 RID: 12343 RVA: 0x0009D081 File Offset: 0x0009B281
		public static int GetUShort(byte[] data)
		{
			return LittleEndian.GetUShort(data, 0);
		}

		// Token: 0x06003038 RID: 12344 RVA: 0x0009D08C File Offset: 0x0009B28C
		public static int GetInt(byte[] data, int offset)
		{
			int num = offset + 1;
			int num2 = (int)(data[offset] & byte.MaxValue);
			int num3 = (int)(data[num++] & byte.MaxValue);
			int num4 = (int)(data[num++] & byte.MaxValue);
			int num5 = (int)(data[num++] & byte.MaxValue);
			return (num5 << 24) + (num4 << 16) + (num3 << 8) + num2;
		}

		// Token: 0x06003039 RID: 12345 RVA: 0x0009D0E4 File Offset: 0x0009B2E4
		public static int GetInt(byte[] data)
		{
			return LittleEndian.GetInt(data, 0);
		}

		// Token: 0x0600303A RID: 12346 RVA: 0x0009D0F0 File Offset: 0x0009B2F0
		public static long GetUInt(byte[] data, int offset)
		{
			long num = (long)LittleEndian.GetInt(data, offset);
			return num & (long)((ulong)-1);
		}

		// Token: 0x0600303B RID: 12347 RVA: 0x0009D10A File Offset: 0x0009B30A
		public static long GetUInt(byte[] data)
		{
			return LittleEndian.GetUInt(data, 0);
		}

		// Token: 0x0600303C RID: 12348 RVA: 0x0009D114 File Offset: 0x0009B314
		public static long GetLong(byte[] data, int offset)
		{
			long num = 0L;
			for (int i = offset + 8 - 1; i >= offset; i--)
			{
				num <<= 8;
				num |= (long)(255UL & (ulong)data[i]);
			}
			return num;
		}

		// Token: 0x0600303D RID: 12349 RVA: 0x0009D147 File Offset: 0x0009B347
		public static double GetDouble(byte[] data, int offset)
		{
			return BitConverter.Int64BitsToDouble(LittleEndian.GetLong(data, offset));
		}

		// Token: 0x0600303E RID: 12350 RVA: 0x0009D158 File Offset: 0x0009B358
		public static void PutShort(byte[] data, int offset, short value)
		{
			int num = offset + 1;
			data[offset] = (byte)(value & 255);
			data[num++] = (byte)(value >> 8 & 255);
		}

		// Token: 0x0600303F RID: 12351 RVA: 0x0009D187 File Offset: 0x0009B387
		public static void PutByte(byte[] data, int offset, int value)
		{
			data[offset] = (byte)value;
		}

		// Token: 0x06003040 RID: 12352 RVA: 0x0009D190 File Offset: 0x0009B390
		public static void PutUShort(byte[] data, int offset, int value)
		{
			int num = offset + 1;
			data[offset] = (byte)(value & 255);
			data[num++] = (byte)(value >> 8 & 255);
		}

		// Token: 0x06003041 RID: 12353 RVA: 0x0009D1BF File Offset: 0x0009B3BF
		[Obsolete]
		public static void PutShort(byte[] data, short value)
		{
			LittleEndian.PutShort(data, 0, value);
		}

		// Token: 0x06003042 RID: 12354 RVA: 0x0009D1C9 File Offset: 0x0009B3C9
		public static void PutShort(Stream outputStream, short value)
		{
			outputStream.WriteByte((byte)(value & 255));
			outputStream.WriteByte((byte)(value >> 8 & 255));
		}

		// Token: 0x06003043 RID: 12355 RVA: 0x0009D1EC File Offset: 0x0009B3EC
		public static void PutInt(byte[] data, int offset, int value)
		{
			int num = offset + 1;
			data[offset] = (byte)(value & 255);
			data[num++] = (byte)(value >> 8 & 255);
			data[num++] = (byte)(value >> 16 & 255);
			data[num++] = (byte)(value >> 24 & 255);
		}

		// Token: 0x06003044 RID: 12356 RVA: 0x0009D23F File Offset: 0x0009B43F
		[Obsolete]
		public static void PutInt(byte[] data, int value)
		{
			LittleEndian.PutInt(data, 0, value);
		}

		// Token: 0x06003045 RID: 12357 RVA: 0x0009D24C File Offset: 0x0009B44C
		public static void PutInt(int value, Stream outputStream)
		{
			outputStream.WriteByte((byte)(value & 255));
			outputStream.WriteByte((byte)(value >> 8 & 255));
			outputStream.WriteByte((byte)(value >> 16 & 255));
			outputStream.WriteByte((byte)(value >> 24 & 255));
		}

		// Token: 0x06003046 RID: 12358 RVA: 0x0009D29C File Offset: 0x0009B49C
		public static void PutLong(byte[] data, int offset, long value)
		{
			int num = 8 + offset;
			long num2 = value;
			for (int i = offset; i < num; i++)
			{
				data[i] = (byte)(num2 & 255L);
				num2 >>= 8;
			}
		}

		// Token: 0x06003047 RID: 12359 RVA: 0x0009D2CC File Offset: 0x0009B4CC
		public static void PutDouble(byte[] data, int offset, double value)
		{
			long value2;
			if (double.IsNaN(value))
			{
				value2 = -276939487313920L;
			}
			else
			{
				value2 = BitConverter.DoubleToInt64Bits(value);
			}
			LittleEndian.PutLong(data, offset, value2);
		}

		// Token: 0x06003048 RID: 12360 RVA: 0x0009D2FF File Offset: 0x0009B4FF
		public static short ReadShort(Stream stream)
		{
			return (short)LittleEndian.ReadUShort(stream);
		}

		// Token: 0x06003049 RID: 12361 RVA: 0x0009D308 File Offset: 0x0009B508
		public static int ReadUShort(Stream stream)
		{
			int num = stream.ReadByte();
			int num2 = stream.ReadByte();
			if ((num | num2) < 0)
			{
				throw new BufferUnderrunException();
			}
			return (num2 << 8) + num;
		}

		// Token: 0x0600304A RID: 12362 RVA: 0x0009D334 File Offset: 0x0009B534
		public static int ReadInt(Stream stream)
		{
			int num = stream.ReadByte();
			int num2 = stream.ReadByte();
			int num3 = stream.ReadByte();
			int num4 = stream.ReadByte();
			if ((num | num2 | num3 | num4) < 0)
			{
				throw new BufferUnderrunException();
			}
			return (num4 << 24) + (num3 << 16) + (num2 << 8) + num;
		}

		// Token: 0x0600304B RID: 12363 RVA: 0x0009D37C File Offset: 0x0009B57C
		public static long ReadLong(Stream stream)
		{
			int num = stream.ReadByte();
			int num2 = stream.ReadByte();
			int num3 = stream.ReadByte();
			int num4 = stream.ReadByte();
			int num5 = stream.ReadByte();
			int num6 = stream.ReadByte();
			int num7 = stream.ReadByte();
			int num8 = stream.ReadByte();
			if ((num | num2 | num3 | num4 | num5 | num6 | num7 | num8) < 0)
			{
				throw new BufferUnderrunException();
			}
			return ((long)num8 << 56) + ((long)num7 << 48) + ((long)num6 << 40) + ((long)num5 << 32) + ((long)num4 << 24) + (long)((long)num3 << 16) + (long)((long)num2 << 8) + (long)num;
		}

		// Token: 0x0600304C RID: 12364 RVA: 0x0009D410 File Offset: 0x0009B610
		public static int UByteToInt(byte b)
		{
			if ((b & 128) == 0)
			{
				return (int)b;
			}
			return (int)((b & 127) + 128);
		}

		// Token: 0x0600304D RID: 12365 RVA: 0x0009D427 File Offset: 0x0009B627
		[Obsolete]
		public static int GetUnsignedByte(byte[] data, int offset)
		{
			return (int)(data[offset] & byte.MaxValue);
		}

		// Token: 0x0600304E RID: 12366 RVA: 0x0009D434 File Offset: 0x0009B634
		public static byte[] GetByteArray(byte[] data, int offset, int size)
		{
			byte[] array = new byte[size];
			Array.Copy(data, offset, array, 0, size);
			return array;
		}

		// Token: 0x0600304F RID: 12367 RVA: 0x0009D453 File Offset: 0x0009B653
		[Obsolete]
		public static double GetDouble(byte[] data)
		{
			return LittleEndian.GetDouble(data, 0);
		}

		// Token: 0x06003050 RID: 12368 RVA: 0x0009D45C File Offset: 0x0009B65C
		[Obsolete]
		public static long GetLong(byte[] data)
		{
			return LittleEndian.GetLong(data, 0);
		}

		// Token: 0x06003051 RID: 12369 RVA: 0x0009D465 File Offset: 0x0009B665
		[Obsolete]
		public static ulong GetULong(byte[] data)
		{
			return LittleEndian.GetULong(data, 0);
		}

		// Token: 0x06003052 RID: 12370 RVA: 0x0009D46E File Offset: 0x0009B66E
		[Obsolete]
		public static ulong GetULong(byte[] data, int offset)
		{
			return BitConverter.ToUInt64(data, offset);
		}

		// Token: 0x06003053 RID: 12371 RVA: 0x0009D478 File Offset: 0x0009B678
		private static long GetNumber(byte[] data, int offset, int size)
		{
			long num = 0L;
			for (int i = offset + size - 1; i >= offset; i--)
			{
				num <<= 8;
				num |= (long)(255UL & (ulong)data[i]);
			}
			return num;
		}

		// Token: 0x06003054 RID: 12372 RVA: 0x0009D4AB File Offset: 0x0009B6AB
		public static short GetUByte(byte[] data)
		{
			return (short)(data[0] & byte.MaxValue);
		}

		// Token: 0x06003055 RID: 12373 RVA: 0x0009D4B7 File Offset: 0x0009B6B7
		public static short GetUByte(byte[] data, int offset)
		{
			return (short)(data[offset] & byte.MaxValue);
		}

		// Token: 0x06003056 RID: 12374 RVA: 0x0009D4C3 File Offset: 0x0009B6C3
		[Obsolete]
		public static void PutDouble(byte[] data, double value)
		{
			LittleEndian.PutDouble(data, 0, value);
		}

		// Token: 0x06003057 RID: 12375 RVA: 0x0009D4CD File Offset: 0x0009B6CD
		public static void PutDouble(double value, Stream outputStream)
		{
			LittleEndian.PutLong(BitConverter.DoubleToInt64Bits(value), outputStream);
		}

		// Token: 0x06003058 RID: 12376 RVA: 0x0009D4DB File Offset: 0x0009B6DB
		[Obsolete]
		public static void PutUInt(byte[] data, uint value)
		{
			LittleEndian.PutUInt(data, 0, value);
		}

		// Token: 0x06003059 RID: 12377 RVA: 0x0009D4E8 File Offset: 0x0009B6E8
		public static void PutUInt(long value, Stream outputStream)
		{
			outputStream.WriteByte((byte)(value & 255L));
			outputStream.WriteByte((byte)(value >> 8 & 255L));
			outputStream.WriteByte((byte)(value >> 16 & 255L));
			outputStream.WriteByte((byte)(value >> 24 & 255L));
		}

		// Token: 0x0600305A RID: 12378 RVA: 0x0009D539 File Offset: 0x0009B739
		[Obsolete]
		public static void PutUInt(byte[] data, int offset, uint value)
		{
			LittleEndian.PutNumber(data, offset, Convert.ToInt64(value), 4);
		}

		// Token: 0x0600305B RID: 12379 RVA: 0x0009D549 File Offset: 0x0009B749
		[Obsolete]
		public static void PutLong(byte[] data, long value)
		{
			LittleEndian.PutLong(data, 0, value);
		}

		// Token: 0x0600305C RID: 12380 RVA: 0x0009D554 File Offset: 0x0009B754
		public static void PutLong(long value, Stream outputStream)
		{
			outputStream.WriteByte((byte)(value & 255L));
			outputStream.WriteByte((byte)(value >> 8 & 255L));
			outputStream.WriteByte((byte)(value >> 16 & 255L));
			outputStream.WriteByte((byte)(value >> 24 & 255L));
			outputStream.WriteByte((byte)(value >> 32 & 255L));
			outputStream.WriteByte((byte)(value >> 40 & 255L));
			outputStream.WriteByte((byte)(value >> 48 & 255L));
			outputStream.WriteByte((byte)(value >> 56 & 255L));
		}

		// Token: 0x0600305D RID: 12381 RVA: 0x0009D5ED File Offset: 0x0009B7ED
		[Obsolete]
		public static void PutULong(byte[] data, ulong value)
		{
			LittleEndian.PutULong(data, 0, value);
		}

		// Token: 0x0600305E RID: 12382 RVA: 0x0009D5F7 File Offset: 0x0009B7F7
		[Obsolete]
		public static void PutULong(byte[] data, int offset, ulong value)
		{
			LittleEndian.PutNumber(data, offset, value, 8);
		}

		// Token: 0x0600305F RID: 12383 RVA: 0x0009D604 File Offset: 0x0009B804
		private static void PutNumber(byte[] data, int offset, long value, int size)
		{
			int num = size + offset;
			long num2 = value;
			for (int i = offset; i < num; i++)
			{
				data[i] = (byte)(num2 & 255L);
				num2 >>= 8;
			}
		}

		// Token: 0x06003060 RID: 12384 RVA: 0x0009D634 File Offset: 0x0009B834
		private static void PutNumber(byte[] data, int offset, ulong value, int size)
		{
			int num = size + offset;
			ulong num2 = value;
			for (int i = offset; i < num; i++)
			{
				data[i] = (byte)(num2 & 255UL);
				num2 >>= 8;
			}
		}

		// Token: 0x06003061 RID: 12385 RVA: 0x0009D664 File Offset: 0x0009B864
		[Obsolete]
		public static void PutShortArray(byte[] data, int offset, short[] value)
		{
			LittleEndian.PutNumber(data, offset, Convert.ToInt64(value.Length), 2);
			for (int i = 0; i < value.Length; i++)
			{
				LittleEndian.PutNumber(data, offset + 2 + i * 2, Convert.ToInt64(value[i]), 2);
			}
		}

		// Token: 0x06003062 RID: 12386 RVA: 0x0009D6A5 File Offset: 0x0009B8A5
		[Obsolete]
		public static void PutUShort(byte[] data, int value)
		{
			LittleEndian.PutNumber(data, 0, Convert.ToInt64(value), 2);
		}

		// Token: 0x06003063 RID: 12387 RVA: 0x0009D6B5 File Offset: 0x0009B8B5
		public static void PutUShort(int value, Stream outputStream)
		{
			outputStream.WriteByte((byte)(value & 255));
			outputStream.WriteByte((byte)(value >> 8 & 255));
		}

		// Token: 0x06003064 RID: 12388 RVA: 0x0009D6D8 File Offset: 0x0009B8D8
		[Obsolete]
		public static byte[] ReadFromStream(Stream stream, int size)
		{
			byte[] array = new byte[size];
			int num = stream.Read(array, 0, array.Length);
			if (num == 0)
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = 0;
				}
				return array;
			}
			if (num != size)
			{
				throw new BufferUnderrunException();
			}
			return array;
		}

		// Token: 0x06003065 RID: 12389 RVA: 0x0009D71A File Offset: 0x0009B91A
		[Obsolete]
		public static ulong ReadULong(Stream stream)
		{
			return BitConverter.ToUInt64(LittleEndian.ReadFromStream(stream, 8), 0);
		}
	}
}
