using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace NPOI.Util
{
	// Token: 0x02000580 RID: 1408
	public class HexDump
	{
		// Token: 0x06002FAA RID: 12202 RVA: 0x0009B15C File Offset: 0x0009935C
		private HexDump()
		{
		}

		// Token: 0x06002FAB RID: 12203 RVA: 0x0009B164 File Offset: 0x00099364
		private static string Dump(byte value)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Length = 0;
			for (int i = 0; i < 2; i++)
			{
				stringBuilder.Append(HexDump._hexcodes[value >> HexDump._shifts[i + 6] & 15]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002FAC RID: 12204 RVA: 0x0009B1B0 File Offset: 0x000993B0
		private static string Dump(long value)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Length = 0;
			for (int i = 0; i < 8; i++)
			{
				stringBuilder.Append(HexDump._hexcodes[(int)(value >> HexDump._shifts[i + HexDump._shifts.Length - 8]) & 15]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002FAD RID: 12205 RVA: 0x0009B204 File Offset: 0x00099404
		public static string Dump(byte[] data, long offset, int index)
		{
			if (index < 0 || index >= data.Length)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "illegal index: {0} into array of length {1}", new object[]
				{
					index,
					data.Length
				});
				throw new IndexOutOfRangeException(message);
			}
			long num = offset + (long)index;
			StringBuilder stringBuilder = new StringBuilder(74);
			for (int i = index; i < data.Length; i += 16)
			{
				int num2 = data.Length - i;
				if (num2 > 16)
				{
					num2 = 16;
				}
				stringBuilder.Append(HexDump.Dump(num)).Append(' ');
				for (int j = 0; j < 16; j++)
				{
					if (j < num2)
					{
						stringBuilder.Append(HexDump.Dump(data[j + i]));
					}
					else
					{
						stringBuilder.Append("  ");
					}
					stringBuilder.Append(' ');
				}
				for (int k = 0; k < num2; k++)
				{
					if (data[k + i] >= 32 && data[k + i] < 127)
					{
						stringBuilder.Append((char)data[k + i]);
					}
					else
					{
						stringBuilder.Append('.');
					}
				}
				stringBuilder.Append(HexDump.EOL);
				num += (long)num2;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002FAE RID: 12206 RVA: 0x0009B32E File Offset: 0x0009952E
		public static void Dump(byte[] data, long offset, Stream stream, int index)
		{
			HexDump.Dump(data, offset, stream, index, data.Length - index);
		}

		// Token: 0x06002FAF RID: 12207 RVA: 0x0009B340 File Offset: 0x00099540
		public static void Dump(Stream inStream, int start, int bytesToDump)
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				if (bytesToDump == -1)
				{
					for (int num = inStream.ReadByte(); num != -1; num = inStream.ReadByte())
					{
						memoryStream.WriteByte((byte)num);
					}
				}
				else
				{
					int num2 = bytesToDump;
					while (num2-- > 0)
					{
						int num3 = inStream.ReadByte();
						if (num3 == -1)
						{
							break;
						}
						memoryStream.WriteByte((byte)num3);
					}
				}
				byte[] array = memoryStream.ToArray();
				HexDump.Dump(array, 0L, null, start, array.Length);
			}
		}

		// Token: 0x06002FB0 RID: 12208 RVA: 0x0009B3C8 File Offset: 0x000995C8
		public static void Dump(byte[] data, long offset, Stream stream, int index, int length)
		{
			if (data.Length == 0)
			{
				byte[] bytes = Encoding.UTF8.GetBytes(string.Format(CultureInfo.InvariantCulture, "No Data{0}", new object[]
				{
					HexDump.EOL
				}));
				if (stream != null)
				{
					stream.Write(bytes, 0, bytes.Length);
					stream.Flush();
				}
				return;
			}
			if (index < 0 || index >= data.Length)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "illegal index: {0} into array of length {1}", new object[]
				{
					index,
					data.Length
				});
				throw new IndexOutOfRangeException(message);
			}
			if (data.Length != 0)
			{
				long num = offset + (long)index;
				StringBuilder stringBuilder = new StringBuilder(74);
				int num2 = Math.Min(data.Length, index + length);
				for (int i = index; i < num2; i += 16)
				{
					int num3 = num2 - i;
					if (num3 > 16)
					{
						num3 = 16;
					}
					stringBuilder.Append(HexDump.Dump(num)).Append(' ');
					for (int j = 0; j < 16; j++)
					{
						if (j < num3)
						{
							stringBuilder.Append(HexDump.Dump(data[j + i]));
						}
						else
						{
							stringBuilder.Append("  ");
						}
						stringBuilder.Append(' ');
					}
					for (int k = 0; k < num3; k++)
					{
						if (data[k + i] >= 32 && data[k + i] < 127)
						{
							stringBuilder.Append((char)data[k + i]);
						}
						else
						{
							stringBuilder.Append('.');
						}
					}
					stringBuilder.Append(HexDump.EOL);
					byte[] bytes2 = Encoding.UTF8.GetBytes(stringBuilder.ToString());
					if (stream != null)
					{
						stream.Write(bytes2, 0, bytes2.Length);
						stream.Flush();
					}
					stringBuilder.Length = 0;
					num += (long)num3;
				}
			}
		}

		// Token: 0x06002FB1 RID: 12209 RVA: 0x0009B580 File Offset: 0x00099780
		public static void Dump(Stream in1, Stream out1, int start, int bytesToDump)
		{
			MemoryStream memoryStream = new MemoryStream();
			if (bytesToDump == -1)
			{
				for (int num = in1.ReadByte(); num != -1; num = in1.ReadByte())
				{
					memoryStream.WriteByte((byte)num);
				}
			}
			else
			{
				int num2 = bytesToDump;
				while (num2-- > 0)
				{
					int num3 = in1.ReadByte();
					if (num3 == -1)
					{
						break;
					}
					memoryStream.WriteByte((byte)num3);
				}
			}
			byte[] array = memoryStream.ToArray();
			HexDump.Dump(array, 0L, out1, start, array.Length);
		}

		// Token: 0x06002FB2 RID: 12210 RVA: 0x0009B5EB File Offset: 0x000997EB
		public static char[] ShortToHex(int value)
		{
			return HexDump.ToHexChars((long)value, 2);
		}

		// Token: 0x06002FB3 RID: 12211 RVA: 0x0009B5F5 File Offset: 0x000997F5
		public static char[] ByteToHex(int value)
		{
			return HexDump.ToHexChars((long)value, 1);
		}

		// Token: 0x06002FB4 RID: 12212 RVA: 0x0009B5FF File Offset: 0x000997FF
		public static char[] IntToHex(int value)
		{
			return HexDump.ToHexChars((long)value, 4);
		}

		// Token: 0x06002FB5 RID: 12213 RVA: 0x0009B609 File Offset: 0x00099809
		public static char[] LongToHex(long value)
		{
			return HexDump.ToHexChars(value, 8);
		}

		// Token: 0x06002FB6 RID: 12214 RVA: 0x0009B614 File Offset: 0x00099814
		private static char[] ToHexChars(long pValue, int nBytes)
		{
			int num = 2 + nBytes * 2;
			char[] array = new char[num];
			long num2 = pValue;
			do
			{
				array[--num] = HexDump._hexcodes[(int)(num2 & 15L)];
				num2 >>= 4;
			}
			while (num > 1);
			array[0] = '0';
			array[1] = 'x';
			return array;
		}

		// Token: 0x06002FB7 RID: 12215 RVA: 0x0009B656 File Offset: 0x00099856
		public static string ToHex(byte value)
		{
			return HexDump.ToHex((long)((ulong)value), 2);
		}

		// Token: 0x06002FB8 RID: 12216 RVA: 0x0009B660 File Offset: 0x00099860
		public static string ToHex(short value)
		{
			return HexDump.ToHex((long)value, 4);
		}

		// Token: 0x06002FB9 RID: 12217 RVA: 0x0009B66A File Offset: 0x0009986A
		public static string ToHex(int value)
		{
			return HexDump.ToHex((long)value, 8);
		}

		// Token: 0x06002FBA RID: 12218 RVA: 0x0009B674 File Offset: 0x00099874
		public static string ToHex(long value)
		{
			return HexDump.ToHex(value, 16);
		}

		// Token: 0x06002FBB RID: 12219 RVA: 0x0009B680 File Offset: 0x00099880
		public static string ToHex(byte[] value)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('[');
			for (int i = 0; i < value.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(HexDump.ToHex(value[i]));
			}
			stringBuilder.Append(']');
			return stringBuilder.ToString();
		}

		// Token: 0x06002FBC RID: 12220 RVA: 0x0009B6D8 File Offset: 0x000998D8
		public static string ToHex(short[] value)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('[');
			for (int i = 0; i < value.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(HexDump.ToHex(value[i]));
			}
			stringBuilder.Append(']');
			return stringBuilder.ToString();
		}

		// Token: 0x06002FBD RID: 12221 RVA: 0x0009B730 File Offset: 0x00099930
		private static string ToHex(long value, int digits)
		{
			StringBuilder stringBuilder = new StringBuilder(digits);
			for (int i = 0; i < digits; i++)
			{
				stringBuilder.Append(HexDump._hexcodes[(int)(value >> HexDump._shifts[i + (16 - digits)] & 15L)]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002FBE RID: 12222 RVA: 0x0009B77C File Offset: 0x0009997C
		public static string ToHex(byte[] value, int bytesPerLine)
		{
			int num = (value.Length == 0) ? 0 : ((int)Math.Round(Math.Log((double)value.Length) / Math.Log(10.0) + 0.50000001));
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < num; i++)
			{
				stringBuilder.Append('0');
			}
			stringBuilder.Append(": ");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(0.0.ToString(stringBuilder.ToString(), CultureInfo.InvariantCulture));
			if (value.Length == 0)
			{
				stringBuilder2.Append("0");
			}
			int num2 = -1;
			for (int j = 0; j < value.Length; j++)
			{
				if (++num2 == bytesPerLine)
				{
					stringBuilder2.Append('\n');
					stringBuilder2.Append(((double)j).ToString(stringBuilder.ToString(), CultureInfo.InvariantCulture));
					num2 = 0;
				}
				else if (j > 0)
				{
					stringBuilder2.Append(", ");
				}
				stringBuilder2.Append(HexDump.ToHex(value[j]));
			}
			return stringBuilder2.ToString();
		}

		// Token: 0x040017D9 RID: 6105
		private static readonly char[] _hexcodes = new char[]
		{
			'0',
			'1',
			'2',
			'3',
			'4',
			'5',
			'6',
			'7',
			'8',
			'9',
			'A',
			'B',
			'C',
			'D',
			'E',
			'F',
			'\0',
			'\0'
		};

		// Token: 0x040017DA RID: 6106
		private static readonly int[] _shifts = new int[]
		{
			60,
			56,
			52,
			48,
			44,
			40,
			36,
			32,
			28,
			24,
			20,
			16,
			12,
			8,
			4,
			0
		};

		// Token: 0x040017DB RID: 6107
		public static readonly string EOL = Environment.NewLine;
	}
}
