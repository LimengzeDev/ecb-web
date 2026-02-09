using System;
using System.Text;
using NPOI.Util.IO;

namespace NPOI.Util
{
	// Token: 0x020003B4 RID: 948
	public class StringUtil
	{
		// Token: 0x06002274 RID: 8820 RVA: 0x00064F4B File Offset: 0x0006314B
		private StringUtil()
		{
		}

		// Token: 0x06002275 RID: 8821 RVA: 0x00064F54 File Offset: 0x00063154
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
			return Encoding.GetEncoding("UTF-16LE").GetString(str, offset, len * 2);
		}

		// Token: 0x06002276 RID: 8822 RVA: 0x00064FA3 File Offset: 0x000631A3
		public static string GetFromUnicodeLE(byte[] str)
		{
			if (str.Length == 0)
			{
				return "";
			}
			return StringUtil.GetFromUnicodeLE(str, 0, str.Length / 2);
		}

		// Token: 0x06002277 RID: 8823 RVA: 0x00064FBC File Offset: 0x000631BC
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

		// Token: 0x06002278 RID: 8824 RVA: 0x00065028 File Offset: 0x00063228
		public static string GetFromUnicodeBE(byte[] str)
		{
			if (str.Length == 0)
			{
				return "";
			}
			return StringUtil.GetFromUnicodeBE(str, 0, str.Length / 2);
		}

		// Token: 0x06002279 RID: 8825 RVA: 0x00065044 File Offset: 0x00063244
		public static string GetFromCompressedUnicode(byte[] str, int offset, int len)
		{
			string @string;
			try
			{
				int count = Math.Min(len, str.Length - offset);
				@string = Encoding.GetEncoding("ISO-8859-1").GetString(str, offset, count);
			}
			catch
			{
				throw new InvalidOperationException();
			}
			return @string;
		}

		// Token: 0x0600227A RID: 8826 RVA: 0x0006508C File Offset: 0x0006328C
		public static void PutCompressedUnicode(string input, byte[] output, int offset)
		{
			try
			{
				byte[] bytes = Encoding.GetEncoding("ISO-8859-1").GetBytes(input);
				Array.Copy(bytes, 0, output, offset, bytes.Length);
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x0600227B RID: 8827 RVA: 0x000650CC File Offset: 0x000632CC
		public static void PutCompressedUnicode(string input, LittleEndianOutput out1)
		{
			byte[] bytes;
			try
			{
				bytes = Encoding.GetEncoding("ISO-8859-1").GetBytes(input);
			}
			catch (EncoderFallbackException)
			{
				throw;
			}
			out1.Write(bytes);
		}

		// Token: 0x0600227C RID: 8828 RVA: 0x00065108 File Offset: 0x00063308
		public static void PutUnicodeLE(string input, byte[] output, int offset)
		{
			byte[] bytes = Encoding.GetEncoding("UTF-16LE").GetBytes(input);
			Array.Copy(bytes, 0, output, offset, bytes.Length);
		}

		// Token: 0x0600227D RID: 8829 RVA: 0x00065134 File Offset: 0x00063334
		public static void PutUnicodeLE(string input, LittleEndianOutput out1)
		{
			byte[] bytes;
			try
			{
				bytes = Encoding.GetEncoding("UTF-16LE").GetBytes(input);
			}
			catch (EncoderFallbackException)
			{
				throw;
			}
			out1.Write(bytes);
		}

		// Token: 0x0600227E RID: 8830 RVA: 0x00065170 File Offset: 0x00063370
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

		// Token: 0x0600227F RID: 8831 RVA: 0x000651B4 File Offset: 0x000633B4
		public static string GetPreferredEncoding()
		{
			return "ISO-8859-1";
		}

		// Token: 0x06002280 RID: 8832 RVA: 0x000651BC File Offset: 0x000633BC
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

		// Token: 0x06002281 RID: 8833 RVA: 0x000651F4 File Offset: 0x000633F4
		public static string ReadCompressedUnicode(LittleEndianInput in1, int nChars)
		{
			char[] array = new char[nChars];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (char)in1.ReadUByte();
			}
			return new string(array);
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x00065228 File Offset: 0x00063428
		public static string ReadUnicodeLE(LittleEndianInput in1, int nChars)
		{
			char[] array = new char[nChars];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (char)in1.ReadUShort();
			}
			return new string(array);
		}

		// Token: 0x06002283 RID: 8835 RVA: 0x0006525C File Offset: 0x0006345C
		public static string ReadUnicodeString(LittleEndianInput in1)
		{
			int nChars = in1.ReadUShort();
			byte b = (byte)in1.ReadByte();
			if ((b & 1) == 0)
			{
				return StringUtil.ReadCompressedUnicode(in1, nChars);
			}
			return StringUtil.ReadUnicodeLE(in1, nChars);
		}

		// Token: 0x06002284 RID: 8836 RVA: 0x0006528C File Offset: 0x0006348C
		public static string ReadUnicodeString(LittleEndianInput in1, int nChars)
		{
			byte b = (byte)in1.ReadByte();
			if ((b & 1) == 0)
			{
				return StringUtil.ReadCompressedUnicode(in1, nChars);
			}
			return StringUtil.ReadUnicodeLE(in1, nChars);
		}

		// Token: 0x06002285 RID: 8837 RVA: 0x000652B8 File Offset: 0x000634B8
		public static void WriteUnicodeString(LittleEndianOutput out1, string value)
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

		// Token: 0x06002286 RID: 8838 RVA: 0x000652FC File Offset: 0x000634FC
		public static void WriteUnicodeStringFlagAndData(LittleEndianOutput out1, string value)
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

		// Token: 0x06002287 RID: 8839 RVA: 0x00065330 File Offset: 0x00063530
		public static int GetEncodedSize(string value)
		{
			int num = 3;
			return num + value.Length * (StringUtil.HasMultibyte(value) ? 2 : 1);
		}

		// Token: 0x06002288 RID: 8840 RVA: 0x00065358 File Offset: 0x00063558
		public static bool IsUnicodeString(string value)
		{
			bool result;
			try
			{
				result = !value.Equals(Encoding.GetEncoding("ISO-8859-1").GetString(Encoding.GetEncoding("ISO-8859-1").GetBytes(value)));
			}
			catch
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06002289 RID: 8841 RVA: 0x000653A8 File Offset: 0x000635A8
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

		// Token: 0x0600228A RID: 8842 RVA: 0x00065401 File Offset: 0x00063601
		public static string ToHexString(char chr)
		{
			return Convert.ToString((int)chr, 16);
		}

		// Token: 0x0600228B RID: 8843 RVA: 0x0006540B File Offset: 0x0006360B
		public static string ToHexString(short chr)
		{
			return StringUtil.ToHexString((char)chr);
		}

		// Token: 0x0600228C RID: 8844 RVA: 0x00065414 File Offset: 0x00063614
		public static string ToHexString(int chr)
		{
			return StringUtil.ToHexString((char)chr);
		}

		// Token: 0x0600228D RID: 8845 RVA: 0x00065420 File Offset: 0x00063620
		private static bool NeedToEncode(char chr)
		{
			string text = "$-_.+!*'(),@=&";
			return chr > '\u007f' || (!char.IsLetterOrDigit(chr) && text.IndexOf(chr) < 0);
		}

		// Token: 0x04001047 RID: 4167
		private const string ENCODING = "ISO-8859-1";
	}
}
