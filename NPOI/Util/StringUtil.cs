using System;
using System.Collections.Generic;
using System.Text;

namespace NPOI.Util
{
	// Token: 0x02000599 RID: 1433
	public class StringUtil
	{
		// Token: 0x060030F4 RID: 12532 RVA: 0x0009EC5D File Offset: 0x0009CE5D
		private StringUtil()
		{
		}

		// Token: 0x060030F5 RID: 12533 RVA: 0x0009EC65 File Offset: 0x0009CE65
		public static string GetFromUnicodeLE(byte[] str, int offset, int len)
		{
			if (offset < 0 || offset >= str.Length)
			{
				throw new IndexOutOfRangeException("Illegal offset");
			}
			if (len < 0 || (str.Length - offset) / 2 < len)
			{
				throw new ArgumentException("Illegal Length");
			}
			return StringUtil.UTF16LE.GetString(str, offset, len * 2);
		}

		// Token: 0x060030F6 RID: 12534 RVA: 0x0009ECA4 File Offset: 0x0009CEA4
		public static string GetFromUnicodeLE(byte[] str)
		{
			if (str.Length == 0)
			{
				return "";
			}
			return StringUtil.GetFromUnicodeLE(str, 0, str.Length / 2);
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x0009ECBD File Offset: 0x0009CEBD
		public static byte[] GetToUnicodeLE(string string1)
		{
			return StringUtil.UTF16LE.GetBytes(string1);
		}

		// Token: 0x060030F8 RID: 12536 RVA: 0x0009ECCC File Offset: 0x0009CECC
		public static string GetFromUnicodeBE(byte[] str, int offset, int len)
		{
			if (offset < 0 || offset >= str.Length)
			{
				throw new IndexOutOfRangeException("Illegal offset");
			}
			if (len < 0 || (str.Length - offset) / 2 < len)
			{
				throw new ArgumentException("Illegal Length");
			}
			string @string;
			try
			{
				@string = Encoding.GetEncoding("UTF-16BE").GetString(str, offset, len * 2);
			}
			catch
			{
				throw new InvalidOperationException();
			}
			return @string;
		}

		// Token: 0x060030F9 RID: 12537 RVA: 0x0009ED38 File Offset: 0x0009CF38
		public static string GetFromUnicodeBE(byte[] str)
		{
			if (str.Length == 0)
			{
				return "";
			}
			return StringUtil.GetFromUnicodeBE(str, 0, str.Length / 2);
		}

		// Token: 0x060030FA RID: 12538 RVA: 0x0009ED54 File Offset: 0x0009CF54
		public static string GetFromCompressedUnicode(byte[] str, int offset, int len)
		{
			int count = Math.Min(len, str.Length - offset);
			return StringUtil.ISO_8859_1.GetString(str, offset, count);
		}

		// Token: 0x060030FB RID: 12539 RVA: 0x0009ED7C File Offset: 0x0009CF7C
		public static void PutCompressedUnicode(string input, byte[] output, int offset)
		{
			byte[] bytes = StringUtil.ISO_8859_1.GetBytes(input);
			Array.Copy(bytes, 0, output, offset, bytes.Length);
		}

		// Token: 0x060030FC RID: 12540 RVA: 0x0009EDA4 File Offset: 0x0009CFA4
		public static void PutCompressedUnicode(string input, ILittleEndianOutput out1)
		{
			byte[] bytes = StringUtil.ISO_8859_1.GetBytes(input);
			out1.Write(bytes);
		}

		// Token: 0x060030FD RID: 12541 RVA: 0x0009EDC4 File Offset: 0x0009CFC4
		public static void PutUnicodeLE(string input, byte[] output, int offset)
		{
			byte[] bytes = StringUtil.UTF16LE.GetBytes(input);
			Array.Copy(bytes, 0, output, offset, bytes.Length);
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x0009EDEC File Offset: 0x0009CFEC
		public static void PutUnicodeLE(string input, ILittleEndianOutput out1)
		{
			byte[] bytes = StringUtil.UTF16LE.GetBytes(input);
			out1.Write(bytes);
		}

		// Token: 0x060030FF RID: 12543 RVA: 0x0009EE0C File Offset: 0x0009D00C
		public static void PutUnicodeBE(string input, byte[] output, int offset)
		{
			try
			{
				byte[] bytes = Encoding.GetEncoding("UTF-16BE").GetBytes(input);
				Array.Copy(bytes, 0, output, offset, bytes.Length);
			}
			catch
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06003100 RID: 12544 RVA: 0x0009EE50 File Offset: 0x0009D050
		public static string GetPreferredEncoding()
		{
			return StringUtil.ISO_8859_1.WebName;
		}

		// Token: 0x06003101 RID: 12545 RVA: 0x0009EE5C File Offset: 0x0009D05C
		public static bool HasMultibyte(string value)
		{
			if (value == null)
			{
				return false;
			}
			foreach (char c in value)
			{
				if (c > 'ÿ')
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003102 RID: 12546 RVA: 0x0009EE94 File Offset: 0x0009D094
		public static string ReadCompressedUnicode(ILittleEndianInput in1, int nChars)
		{
			byte[] array = new byte[nChars];
			in1.ReadFully(array);
			return StringUtil.ISO_8859_1.GetString(array);
		}

		// Token: 0x06003103 RID: 12547 RVA: 0x0009EEBC File Offset: 0x0009D0BC
		public static string ReadUnicodeLE(ILittleEndianInput in1, int nChars)
		{
			byte[] array = new byte[nChars * 2];
			in1.ReadFully(array);
			return StringUtil.UTF16LE.GetString(array);
		}

		// Token: 0x06003104 RID: 12548 RVA: 0x0009EEE4 File Offset: 0x0009D0E4
		public static string ReadUnicodeString(ILittleEndianInput in1)
		{
			int nChars = in1.ReadUShort();
			byte b = (byte)in1.ReadByte();
			if ((b & 1) == 0)
			{
				return StringUtil.ReadCompressedUnicode(in1, nChars);
			}
			return StringUtil.ReadUnicodeLE(in1, nChars);
		}

		// Token: 0x06003105 RID: 12549 RVA: 0x0009EF14 File Offset: 0x0009D114
		public static string ReadUnicodeString(ILittleEndianInput in1, int nChars)
		{
			byte b = (byte)in1.ReadByte();
			if ((b & 1) == 0)
			{
				return StringUtil.ReadCompressedUnicode(in1, nChars);
			}
			return StringUtil.ReadUnicodeLE(in1, nChars);
		}

		// Token: 0x06003106 RID: 12550 RVA: 0x0009EF40 File Offset: 0x0009D140
		public static void WriteUnicodeString(ILittleEndianOutput out1, string value)
		{
			int length = value.Length;
			out1.WriteShort(length);
			bool flag = StringUtil.HasMultibyte(value);
			out1.WriteByte(flag ? 1 : 0);
			if (flag)
			{
				StringUtil.PutUnicodeLE(value, out1);
				return;
			}
			StringUtil.PutCompressedUnicode(value, out1);
		}

		// Token: 0x06003107 RID: 12551 RVA: 0x0009EF84 File Offset: 0x0009D184
		public static void WriteUnicodeStringFlagAndData(ILittleEndianOutput out1, string value)
		{
			bool flag = StringUtil.HasMultibyte(value);
			out1.WriteByte(flag ? 1 : 0);
			if (flag)
			{
				StringUtil.PutUnicodeLE(value, out1);
				return;
			}
			StringUtil.PutCompressedUnicode(value, out1);
		}

		// Token: 0x06003108 RID: 12552 RVA: 0x0009EFB8 File Offset: 0x0009D1B8
		public static int GetEncodedSize(string value)
		{
			int num = 3;
			return num + value.Length * (StringUtil.HasMultibyte(value) ? 2 : 1);
		}

		// Token: 0x06003109 RID: 12553 RVA: 0x0009EFDE File Offset: 0x0009D1DE
		public static bool IsUnicodeString(string value)
		{
			return !value.Equals(StringUtil.ISO_8859_1.GetString(StringUtil.ISO_8859_1.GetBytes(value)));
		}

		// Token: 0x0600310A RID: 12554 RVA: 0x0009F000 File Offset: 0x0009D200
		public static string ToHexString(string s)
		{
			char[] array = s.ToCharArray();
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				bool flag = StringUtil.NeedToEncode(array[i]);
				if (flag)
				{
					string value = StringUtil.ToHexString(array[i]);
					stringBuilder.Append(value);
				}
				else
				{
					stringBuilder.Append(array[i]);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600310B RID: 12555 RVA: 0x0009F059 File Offset: 0x0009D259
		public static string ToHexString(char chr)
		{
			return Convert.ToString((int)chr, 16);
		}

		// Token: 0x0600310C RID: 12556 RVA: 0x0009F063 File Offset: 0x0009D263
		public static string ToHexString(short chr)
		{
			return StringUtil.ToHexString((char)chr);
		}

		// Token: 0x0600310D RID: 12557 RVA: 0x0009F06C File Offset: 0x0009D26C
		public static string ToHexString(int chr)
		{
			return StringUtil.ToHexString((char)chr);
		}

		// Token: 0x0600310E RID: 12558 RVA: 0x0009F075 File Offset: 0x0009D275
		public static string ToHexString(long chr)
		{
			return StringUtil.ToHexString((char)chr);
		}

		// Token: 0x0600310F RID: 12559 RVA: 0x0009F080 File Offset: 0x0009D280
		private static bool NeedToEncode(char chr)
		{
			string text = "$-_.+!*'(),@=&";
			return chr > '\u007f' || (!char.IsLetterOrDigit(chr) && text.IndexOf(chr) < 0);
		}

		// Token: 0x06003110 RID: 12560 RVA: 0x0009F0B0 File Offset: 0x0009D2B0
		public static string mapMsCodepointString(string string1)
		{
			if (string1 == null || "".Equals(string1))
			{
				return string1;
			}
			StringUtil.InitMsCodepointMap();
			StringBuilder stringBuilder = new StringBuilder();
			int length = string1.Length;
			int num;
			for (int i = 0; i < length; i += StringUtil.CharCount(num))
			{
				num = char.ConvertToUtf32(string1, i);
				int utf = StringUtil.msCodepointToUnicode[num];
				stringBuilder.Append(char.ConvertFromUtf32(utf));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003111 RID: 12561 RVA: 0x0009F11B File Offset: 0x0009D31B
		public static int toCodePoint(char high, char low)
		{
			return (int)(((int)high << 10) + low) + (65536 - (int)((int)StringUtil.MIN_HIGH_SURROGATE << 10) - (int)StringUtil.MIN_LOW_SURROGATE);
		}

		// Token: 0x06003112 RID: 12562 RVA: 0x0009F138 File Offset: 0x0009D338
		private static int codePointAt(char[] a, int index, int limit)
		{
			char c = a[index];
			if (char.IsHighSurrogate(c) && ++index < limit)
			{
				char c2 = a[index];
				if (char.IsLowSurrogate(c2))
				{
					return StringUtil.toCodePoint(c, c2);
				}
			}
			return (int)c;
		}

		// Token: 0x06003113 RID: 12563 RVA: 0x0009F16F File Offset: 0x0009D36F
		public static int CharCount(int codePoint)
		{
			if (codePoint < 65536)
			{
				return 1;
			}
			return 2;
		}

		// Token: 0x06003114 RID: 12564 RVA: 0x0009F17C File Offset: 0x0009D37C
		public static void mapMsCodepoint(int msCodepoint, int unicodeCodepoint)
		{
			StringUtil.InitMsCodepointMap();
			StringUtil.msCodepointToUnicode.Add(msCodepoint, unicodeCodepoint);
		}

		// Token: 0x06003115 RID: 12565 RVA: 0x0009F190 File Offset: 0x0009D390
		private static void InitMsCodepointMap()
		{
			if (StringUtil.msCodepointToUnicode != null)
			{
				return;
			}
			StringUtil.msCodepointToUnicode = new Dictionary<int, int>();
			int num = 61472;
			foreach (int value in StringUtil.symbolMap_f020)
			{
				StringUtil.msCodepointToUnicode.Add(num++, value);
			}
			num = 61600;
			foreach (int value2 in StringUtil.symbolMap_f0a0)
			{
				StringUtil.msCodepointToUnicode.Add(num++, value2);
			}
		}

		// Token: 0x0400180E RID: 6158
		public const int MIN_SUPPLEMENTARY_CODE_POINT = 65536;

		// Token: 0x0400180F RID: 6159
		private static Encoding ISO_8859_1 = Encoding.GetEncoding("ISO-8859-1");

		// Token: 0x04001810 RID: 6160
		private static Encoding UTF16LE = Encoding.Unicode;

		// Token: 0x04001811 RID: 6161
		private static Dictionary<int, int> msCodepointToUnicode;

		// Token: 0x04001812 RID: 6162
		public static char MIN_HIGH_SURROGATE = '\ud800';

		// Token: 0x04001813 RID: 6163
		public static char MAX_HIGH_SURROGATE = '\udbff';

		// Token: 0x04001814 RID: 6164
		public static char MIN_LOW_SURROGATE = '\udc00';

		// Token: 0x04001815 RID: 6165
		public static char MAX_LOW_SURROGATE = '\udfff';

		// Token: 0x04001816 RID: 6166
		private static int[] symbolMap_f020 = new int[]
		{
			32,
			33,
			8704,
			35,
			8707,
			37,
			38,
			8717,
			40,
			41,
			8727,
			43,
			44,
			8722,
			46,
			47,
			48,
			49,
			50,
			51,
			52,
			53,
			54,
			55,
			56,
			57,
			58,
			59,
			60,
			61,
			62,
			63,
			8773,
			913,
			914,
			935,
			916,
			917,
			934,
			915,
			919,
			921,
			977,
			922,
			923,
			924,
			925,
			927,
			928,
			920,
			929,
			931,
			932,
			933,
			962,
			937,
			926,
			936,
			918,
			91,
			8765,
			93,
			8869,
			95,
			32,
			945,
			946,
			967,
			948,
			949,
			966,
			947,
			951,
			953,
			981,
			954,
			955,
			956,
			957,
			959,
			960,
			952,
			961,
			963,
			964,
			965,
			982,
			969,
			958,
			968,
			950,
			123,
			124,
			125,
			8764,
			32
		};

		// Token: 0x04001817 RID: 6167
		private static int[] symbolMap_f0a0 = new int[]
		{
			8364,
			978,
			8242,
			8804,
			8260,
			8734,
			402,
			9827,
			9830,
			9829,
			9824,
			8596,
			8591,
			8593,
			8594,
			8595,
			176,
			177,
			8243,
			8805,
			215,
			181,
			8706,
			8729,
			247,
			8800,
			8801,
			8776,
			8230,
			9168,
			9135,
			8629,
			8501,
			8475,
			8476,
			8472,
			8855,
			8853,
			8709,
			8745,
			8746,
			8835,
			8839,
			8836,
			8834,
			8838,
			8712,
			8713,
			8736,
			8711,
			174,
			169,
			8482,
			8719,
			8730,
			8901,
			172,
			8743,
			8744,
			8660,
			8656,
			8657,
			8658,
			8659,
			9674,
			9001,
			174,
			169,
			8482,
			8721,
			9115,
			9116,
			9117,
			9121,
			9122,
			9123,
			9127,
			9128,
			9129,
			9130,
			32,
			9002,
			8747,
			8992,
			9134,
			8993,
			9118,
			9119,
			9120,
			9124,
			9125,
			9126,
			9131,
			9132,
			9133,
			32
		};
	}
}
