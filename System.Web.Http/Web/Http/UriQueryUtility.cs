using System;
using System.Text;

namespace System.Web.Http
{
	// Token: 0x02000011 RID: 17
	internal static class UriQueryUtility
	{
		// Token: 0x0600006D RID: 109 RVA: 0x00004100 File Offset: 0x00002300
		private static byte[] UrlEncode(byte[] bytes, int offset, int count, bool alwaysCreateNewReturnValue)
		{
			byte[] array = UriQueryUtility.UrlEncode(bytes, offset, count);
			if (!alwaysCreateNewReturnValue || array == null || array != bytes)
			{
				return array;
			}
			return (byte[])array.Clone();
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00004130 File Offset: 0x00002330
		private static byte[] UrlEncode(byte[] bytes, int offset, int count)
		{
			if (!UriQueryUtility.ValidateUrlEncodingParameters(bytes, offset, count))
			{
				return null;
			}
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < count; i++)
			{
				char c = (char)bytes[offset + i];
				if (c == ' ')
				{
					num++;
				}
				else if (!UriQueryUtility.IsUrlSafeChar(c))
				{
					num2++;
				}
			}
			if (num == 0 && num2 == 0)
			{
				return bytes;
			}
			byte[] array = new byte[count + num2 * 2];
			int num3 = 0;
			for (int j = 0; j < count; j++)
			{
				byte b = bytes[offset + j];
				char c2 = (char)b;
				if (UriQueryUtility.IsUrlSafeChar(c2))
				{
					array[num3++] = b;
				}
				else if (c2 == ' ')
				{
					array[num3++] = 43;
				}
				else
				{
					array[num3++] = 37;
					array[num3++] = (byte)UriQueryUtility.IntToHex(b >> 4 & 15);
					array[num3++] = (byte)UriQueryUtility.IntToHex((int)(b & 15));
				}
			}
			return array;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00004210 File Offset: 0x00002410
		public static string UrlEncode(string str)
		{
			if (str == null)
			{
				return null;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(str);
			return Encoding.ASCII.GetString(UriQueryUtility.UrlEncode(bytes, 0, bytes.Length, false));
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004244 File Offset: 0x00002444
		private static string UrlDecodeInternal(string value, Encoding encoding)
		{
			if (value == null)
			{
				return null;
			}
			int length = value.Length;
			UriQueryUtility.UrlDecoder urlDecoder = new UriQueryUtility.UrlDecoder(length, encoding);
			int i = 0;
			while (i < length)
			{
				char c = value[i];
				if (c == '+')
				{
					c = ' ';
					goto IL_77;
				}
				if (c != '%' || i >= length - 2)
				{
					goto IL_77;
				}
				int num = UriQueryUtility.HexToInt(value[i + 1]);
				int num2 = UriQueryUtility.HexToInt(value[i + 2]);
				if (num < 0 || num2 < 0)
				{
					goto IL_77;
				}
				byte b = (byte)(num << 4 | num2);
				i += 2;
				urlDecoder.AddByte(b);
				IL_91:
				i++;
				continue;
				IL_77:
				if ((c & 'ﾀ') == '\0')
				{
					urlDecoder.AddByte((byte)c);
					goto IL_91;
				}
				urlDecoder.AddChar(c);
				goto IL_91;
			}
			return urlDecoder.GetString();
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000042F3 File Offset: 0x000024F3
		public static string UrlDecode(string str)
		{
			if (str == null)
			{
				return null;
			}
			return UriQueryUtility.UrlDecodeInternal(str, Encoding.UTF8);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004305 File Offset: 0x00002505
		private static int HexToInt(char h)
		{
			if (h >= '0' && h <= '9')
			{
				return (int)(h - '0');
			}
			if (h >= 'a' && h <= 'f')
			{
				return (int)(h - 'a' + '\n');
			}
			if (h < 'A' || h > 'F')
			{
				return -1;
			}
			return (int)(h - 'A' + '\n');
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000433B File Offset: 0x0000253B
		private static char IntToHex(int n)
		{
			if (n <= 9)
			{
				return (char)(n + 48);
			}
			return (char)(n - 10 + 97);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004350 File Offset: 0x00002550
		private static bool IsUrlSafeChar(char ch)
		{
			if ((ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z') || (ch >= '0' && ch <= '9'))
			{
				return true;
			}
			if (ch != '!')
			{
				switch (ch)
				{
				case '(':
				case ')':
				case '*':
				case '-':
				case '.':
					return true;
				case '+':
				case ',':
					break;
				default:
					if (ch == '_')
					{
						return true;
					}
					break;
				}
				return false;
			}
			return true;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000043B4 File Offset: 0x000025B4
		private static bool ValidateUrlEncodingParameters(byte[] bytes, int offset, int count)
		{
			if (bytes == null && count == 0)
			{
				return false;
			}
			if (bytes == null)
			{
				throw Error.ArgumentNull("bytes");
			}
			if (offset < 0 || offset > bytes.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0 || offset + count > bytes.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			return true;
		}

		// Token: 0x02000012 RID: 18
		private class UrlDecoder
		{
			// Token: 0x06000076 RID: 118 RVA: 0x00004404 File Offset: 0x00002604
			private void FlushBytes()
			{
				if (this._numBytes > 0)
				{
					this._numChars += this._encoding.GetChars(this._byteBuffer, 0, this._numBytes, this._charBuffer, this._numChars);
					this._numBytes = 0;
				}
			}

			// Token: 0x06000077 RID: 119 RVA: 0x00004452 File Offset: 0x00002652
			internal UrlDecoder(int bufferSize, Encoding encoding)
			{
				this._bufferSize = bufferSize;
				this._encoding = encoding;
				this._charBuffer = new char[bufferSize];
			}

			// Token: 0x06000078 RID: 120 RVA: 0x00004474 File Offset: 0x00002674
			internal void AddChar(char ch)
			{
				if (this._numBytes > 0)
				{
					this.FlushBytes();
				}
				this._charBuffer[this._numChars++] = ch;
			}

			// Token: 0x06000079 RID: 121 RVA: 0x000044AC File Offset: 0x000026AC
			internal void AddByte(byte b)
			{
				if (this._byteBuffer == null)
				{
					this._byteBuffer = new byte[this._bufferSize];
				}
				this._byteBuffer[this._numBytes++] = b;
			}

			// Token: 0x0600007A RID: 122 RVA: 0x000044EB File Offset: 0x000026EB
			internal string GetString()
			{
				if (this._numBytes > 0)
				{
					this.FlushBytes();
				}
				if (this._numChars > 0)
				{
					return new string(this._charBuffer, 0, this._numChars);
				}
				return string.Empty;
			}

			// Token: 0x0400000F RID: 15
			private int _bufferSize;

			// Token: 0x04000010 RID: 16
			private int _numChars;

			// Token: 0x04000011 RID: 17
			private char[] _charBuffer;

			// Token: 0x04000012 RID: 18
			private int _numBytes;

			// Token: 0x04000013 RID: 19
			private byte[] _byteBuffer;

			// Token: 0x04000014 RID: 20
			private Encoding _encoding;
		}
	}
}
