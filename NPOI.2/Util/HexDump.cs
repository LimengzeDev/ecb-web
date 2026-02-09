using System;
using System.IO;
using System.Text;

namespace NPOI.Util
{
	// Token: 0x0200015A RID: 346
	public class HexDump
	{
		// Token: 0x06000CFA RID: 3322 RVA: 0x000208C4 File Offset: 0x0001EAC4
		private HexDump()
		{
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x000208CC File Offset: 0x0001EACC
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

		// Token: 0x06000CFC RID: 3324 RVA: 0x00020918 File Offset: 0x0001EB18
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

		// Token: 0x06000CFD RID: 3325 RVA: 0x0002096C File Offset: 0x0001EB6C
		public static string Dump(byte[] data, long offset, int index)
		{
			if (index < 0 || index >= data.Length)
			{
				string message = string.Format("illegal index: {0} into array of length {1}", index, data.Length);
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

		// Token: 0x06000CFE RID: 3326 RVA: 0x00020A80 File Offset: 0x0001EC80
		public static void Dump(byte[] data, long offset, Stream stream, int index)
		{
			lock (typeof(HexDump))
			{
				HexDump.Dump(data, offset, stream, index, data.Length - index);
			}
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x00020AC8 File Offset: 0x0001ECC8
		public static void Dump(Stream inStream, int start, int bytesToDump)
		{
			MemoryStream memoryStream = new MemoryStream();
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

		// Token: 0x06000D00 RID: 3328 RVA: 0x00020B34 File Offset: 0x0001ED34
		public static void Dump(byte[] data, long offset, Stream stream, int index, int length)
		{
			lock (typeof(HexDump))
			{
				if (data.Length == 0)
				{
					byte[] bytes = Encoding.UTF8.GetBytes(string.Format("No Data{0}", Environment.NewLine));
					if (stream != null)
					{
						stream.Write(bytes, 0, bytes.Length);
						stream.Flush();
					}
				}
				else
				{
					if (index < 0 || index >= data.Length)
					{
						string message = string.Format("illegal index: {0} into array of length {1}", index, data.Length);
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
			}
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x00020D00 File Offset: 0x0001EF00
		public static char[] ShortToHex(int value)
		{
			return HexDump.ToHexChars((long)value, 2);
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x00020D0A File Offset: 0x0001EF0A
		public static char[] ByteToHex(int value)
		{
			return HexDump.ToHexChars((long)value, 1);
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x00020D14 File Offset: 0x0001EF14
		public static char[] IntToHex(int value)
		{
			return HexDump.ToHexChars((long)value, 4);
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x00020D1E File Offset: 0x0001EF1E
		public static char[] LongToHex(long value)
		{
			return HexDump.ToHexChars(value, 8);
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x00020D28 File Offset: 0x0001EF28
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

		// Token: 0x06000D06 RID: 3334 RVA: 0x00020D6A File Offset: 0x0001EF6A
		public static string ToHex(byte value)
		{
			return HexDump.ToHex((long)((ulong)value), 2);
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x00020D74 File Offset: 0x0001EF74
		public static string ToHex(short value)
		{
			return HexDump.ToHex((long)value, 4);
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x00020D7E File Offset: 0x0001EF7E
		public static string ToHex(int value)
		{
			return HexDump.ToHex((long)value, 8);
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x00020D88 File Offset: 0x0001EF88
		public static string ToHex(long value)
		{
			return HexDump.ToHex(value, 16);
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x00020D94 File Offset: 0x0001EF94
		public static string ToHex(byte[] value)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('[');
			for (int i = 0; i < value.Length; i++)
			{
				stringBuilder.Append(HexDump.ToHex(value[i]));
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(']');
			return stringBuilder.ToString();
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x00020DE8 File Offset: 0x0001EFE8
		public static string ToHex(short[] value)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('[');
			for (int i = 0; i < value.Length; i++)
			{
				stringBuilder.Append(HexDump.ToHex(value[i]));
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(']');
			return stringBuilder.ToString();
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x00020E3C File Offset: 0x0001F03C
		private static string ToHex(long value, int digits)
		{
			StringBuilder stringBuilder = new StringBuilder(digits);
			for (int i = 0; i < digits; i++)
			{
				stringBuilder.Append(HexDump._hexcodes[(int)(value >> HexDump._shifts[i + (16 - digits)] & 15L)]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x00020E88 File Offset: 0x0001F088
		public static string ToHex(byte[] value, int bytesPerLine)
		{
			int num = (int)Math.Round(Math.Log((double)value.Length) / Math.Log(10.0) + 0.5);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < num; i++)
			{
				stringBuilder.Append('0');
			}
			stringBuilder.Append(": ");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(0.0.ToString(stringBuilder.ToString()));
			int num2 = -1;
			for (int j = 0; j < value.Length; j++)
			{
				if (++num2 == bytesPerLine)
				{
					stringBuilder2.Append('\n');
					stringBuilder2.Append(((double)j).ToString(stringBuilder.ToString()));
					num2 = 0;
				}
				stringBuilder2.Append(HexDump.ToHex(value[j]));
				stringBuilder2.Append(", ");
			}
			return stringBuilder2.ToString();
		}

		// Token: 0x040004D6 RID: 1238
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

		// Token: 0x040004D7 RID: 1239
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

		// Token: 0x040004D8 RID: 1240
		public static readonly string EOL = Environment.NewLine;
	}
}
