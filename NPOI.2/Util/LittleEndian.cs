using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x0200011E RID: 286
	public class LittleEndian
	{
		// Token: 0x060009F5 RID: 2549 RVA: 0x0001779D File Offset: 0x0001599D
		private LittleEndian()
		{
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x000177A8 File Offset: 0x000159A8
		public static byte[] GetByteArray(byte[] data, int offset, int size)
		{
			byte[] array = new byte[size];
			Array.Copy(data, offset, array, 0, size);
			return array;
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x000177C7 File Offset: 0x000159C7
		public static double GetDouble(byte[] data)
		{
			return LittleEndian.GetDouble(data, 0);
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x000177D0 File Offset: 0x000159D0
		public static double GetDouble(byte[] data, int offset)
		{
			return BitConverter.Int64BitsToDouble(LittleEndian.GetNumber(data, offset, 8));
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x000177DF File Offset: 0x000159DF
		public static int GetInt(byte[] data)
		{
			return LittleEndian.GetInt(data, 0);
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x000177E8 File Offset: 0x000159E8
		public static int GetInt(byte[] data, int offset)
		{
			return (int)LittleEndian.GetNumber(data, offset, 4);
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x000177F3 File Offset: 0x000159F3
		public static long GetLong(byte[] data)
		{
			return LittleEndian.GetLong(data, 0);
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x000177FC File Offset: 0x000159FC
		public static long GetLong(byte[] data, int offset)
		{
			return LittleEndian.GetNumber(data, offset, 8);
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00017806 File Offset: 0x00015A06
		public static ulong GetULong(byte[] data)
		{
			return LittleEndian.GetULong(data, 0);
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x0001780F File Offset: 0x00015A0F
		public static ulong GetULong(byte[] data, int offset)
		{
			return BitConverter.ToUInt64(data, offset);
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x00017818 File Offset: 0x00015A18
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

		// Token: 0x06000A00 RID: 2560 RVA: 0x0001784B File Offset: 0x00015A4B
		public static short GetShort(byte[] data)
		{
			return LittleEndian.GetShort(data, 0);
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x00017854 File Offset: 0x00015A54
		public static short GetShort(byte[] data, int offset)
		{
			return (short)LittleEndian.GetNumber(data, offset, 2);
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x0001785F File Offset: 0x00015A5F
		public static uint GetUInt(byte[] data)
		{
			return LittleEndian.GetUInt(data, 0);
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00017868 File Offset: 0x00015A68
		public static uint GetUInt(byte[] data, int offset)
		{
			uint num = (uint)LittleEndian.GetNumber(data, offset, 4);
			if (num < 0U)
			{
				return (uint)(4294967296UL + (ulong)num);
			}
			return num;
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x00017892 File Offset: 0x00015A92
		public static byte GetUByte(byte[] data)
		{
			return LittleEndian.GetUByte(data, 0);
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x0001789B File Offset: 0x00015A9B
		public static byte GetUByte(byte[] data, int offset)
		{
			return (byte)LittleEndian.GetNumber(data, offset, 1);
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x000178A6 File Offset: 0x00015AA6
		public static ushort GetUShort(byte[] data)
		{
			return LittleEndian.GetUShort(data, 0);
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x000178B0 File Offset: 0x00015AB0
		public static ushort GetUShort(byte[] data, int offset)
		{
			short num = (short)LittleEndian.GetNumber(data, offset, 2);
			if (num < 0)
			{
				return (ushort)(65536 + (int)num);
			}
			return (ushort)num;
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x000178D6 File Offset: 0x00015AD6
		public static void PutDouble(byte[] data, double value)
		{
			LittleEndian.PutDouble(data, 0, value);
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x000178E0 File Offset: 0x00015AE0
		public static void PutDouble(byte[] data, int offset, double value)
		{
			if (double.IsNaN(value))
			{
				LittleEndian.PutNumber(data, offset, -276939487313920L, 8);
				return;
			}
			LittleEndian.PutNumber(data, offset, BitConverter.DoubleToInt64Bits(value), 8);
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x0001790A File Offset: 0x00015B0A
		public static void PutInt(byte[] data, int value)
		{
			LittleEndian.PutInt(data, 0, value);
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x00017914 File Offset: 0x00015B14
		public static void PutInt(byte[] data, int offset, int value)
		{
			LittleEndian.PutNumber(data, offset, Convert.ToInt64(value), 4);
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x00017924 File Offset: 0x00015B24
		public static void PutUInt(byte[] data, uint value)
		{
			LittleEndian.PutUInt(data, 0, value);
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x0001792E File Offset: 0x00015B2E
		public static void PutUInt(byte[] data, int offset, uint value)
		{
			LittleEndian.PutNumber(data, offset, Convert.ToInt64(value), 4);
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x0001793E File Offset: 0x00015B3E
		public static void PutLong(byte[] data, long value)
		{
			LittleEndian.PutLong(data, 0, value);
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00017948 File Offset: 0x00015B48
		public static void PutLong(byte[] data, int offset, long value)
		{
			LittleEndian.PutNumber(data, offset, value, 8);
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x00017953 File Offset: 0x00015B53
		public static void PutULong(byte[] data, ulong value)
		{
			LittleEndian.PutULong(data, 0, value);
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x0001795D File Offset: 0x00015B5D
		public static void PutULong(byte[] data, int offset, ulong value)
		{
			LittleEndian.PutNumber(data, offset, value, 8);
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x00017968 File Offset: 0x00015B68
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

		// Token: 0x06000A13 RID: 2579 RVA: 0x00017998 File Offset: 0x00015B98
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

		// Token: 0x06000A14 RID: 2580 RVA: 0x000179C7 File Offset: 0x00015BC7
		public static void PutShort(byte[] data, short value)
		{
			LittleEndian.PutShort(data, 0, value);
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x000179D1 File Offset: 0x00015BD1
		public static void PutShort(byte[] data, int offset, short value)
		{
			LittleEndian.PutNumber(data, offset, Convert.ToInt64(value), 2);
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x000179E4 File Offset: 0x00015BE4
		public static void PutShortArray(byte[] data, int offset, short[] value)
		{
			LittleEndian.PutNumber(data, offset, Convert.ToInt64(value.Length), 2);
			for (int i = 0; i < value.Length; i++)
			{
				LittleEndian.PutNumber(data, offset + 2 + i * 2, Convert.ToInt64(value[i]), 2);
			}
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x00017A25 File Offset: 0x00015C25
		public static void PutByte(byte[] data, int offset, int value)
		{
			LittleEndian.PutNumber(data, offset, (long)value, 1);
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x00017A31 File Offset: 0x00015C31
		public static void PutUShort(byte[] data, int value)
		{
			LittleEndian.PutNumber(data, 0, Convert.ToInt64(value), 2);
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x00017A41 File Offset: 0x00015C41
		public static void PutUShort(byte[] data, int offset, int value)
		{
			LittleEndian.PutNumber(data, offset, Convert.ToInt64(value), 2);
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x00017A54 File Offset: 0x00015C54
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

		// Token: 0x06000A1B RID: 2587 RVA: 0x00017A96 File Offset: 0x00015C96
		public static int ReadInt(Stream stream)
		{
			return LittleEndian.GetInt(LittleEndian.ReadFromStream(stream, 4));
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x00017AA4 File Offset: 0x00015CA4
		public static long ReadLong(Stream stream)
		{
			return LittleEndian.GetLong(LittleEndian.ReadFromStream(stream, 8));
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x00017AB2 File Offset: 0x00015CB2
		public static ulong ReadULong(Stream stream)
		{
			return LittleEndian.GetULong(LittleEndian.ReadFromStream(stream, 8));
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x00017AC0 File Offset: 0x00015CC0
		public static short ReadShort(Stream stream)
		{
			return LittleEndian.GetShort(LittleEndian.ReadFromStream(stream, 2));
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x00017ACE File Offset: 0x00015CCE
		public static int UByteToInt(byte b)
		{
			if ((b & 128) == 0)
			{
				return (int)b;
			}
			return (int)((b & 127) + 128);
		}
	}
}
