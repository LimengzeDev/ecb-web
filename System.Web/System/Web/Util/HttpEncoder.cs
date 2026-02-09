using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Web.Configuration;

namespace System.Web.Util
{
	// Token: 0x02000204 RID: 516
	public class HttpEncoder
	{
		// Token: 0x06001957 RID: 6487 RVA: 0x0004E7D8 File Offset: 0x0004C9D8
		public HttpEncoder()
		{
			this._isDefaultEncoder = (base.GetType() == typeof(HttpEncoder));
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06001958 RID: 6488 RVA: 0x0004E7FC File Offset: 0x0004C9FC
		// (set) Token: 0x06001959 RID: 6489 RVA: 0x0004E83B File Offset: 0x0004CA3B
		public static HttpEncoder Current
		{
			get
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null && httpContext.DisableCustomHttpEncoder)
				{
					return HttpEncoder._defaultEncoder;
				}
				if (HttpEncoder._customEncoder == null)
				{
					HttpEncoder._customEncoder = HttpEncoder._customEncoderResolver.Value;
				}
				return HttpEncoder._customEncoder;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				HttpEncoder._customEncoder = value;
			}
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x0600195A RID: 6490 RVA: 0x0004E851 File Offset: 0x0004CA51
		public static HttpEncoder Default
		{
			get
			{
				return HttpEncoder._defaultEncoder;
			}
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x0600195B RID: 6491 RVA: 0x0004E858 File Offset: 0x0004CA58
		internal virtual bool JavaScriptEncodeAmpersand
		{
			get
			{
				return !AppSettings.JavaScriptDoNotEncodeAmpersand;
			}
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x0004E864 File Offset: 0x0004CA64
		private static void AppendCharAsUnicodeJavaScript(StringBuilder builder, char c)
		{
			builder.Append("\\u");
			int num = (int)c;
			builder.Append(num.ToString("x4", CultureInfo.InvariantCulture));
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x0004E898 File Offset: 0x0004CA98
		private bool CharRequiresJavaScriptEncoding(char c)
		{
			return c < ' ' || c == '"' || c == '\\' || c == '\'' || c == '<' || c == '>' || (c == '&' && this.JavaScriptEncodeAmpersand) || c == '\u0085' || c == '\u2028' || c == '\u2029';
		}

		// Token: 0x0600195E RID: 6494 RVA: 0x0004E8EC File Offset: 0x0004CAEC
		internal static string CollapsePercentUFromStringInternal(string s, Encoding e)
		{
			int length = s.Length;
			HttpEncoder.UrlDecoder urlDecoder = new HttpEncoder.UrlDecoder(length, e);
			int num = s.IndexOf("%u", StringComparison.Ordinal);
			if (num == -1)
			{
				return s;
			}
			int i = 0;
			while (i < length)
			{
				char c = s[i];
				if (c != '%' || i >= length - 5 || s[i + 1] != 'u')
				{
					goto IL_C8;
				}
				int num2 = HttpEncoderUtility.HexToInt(s[i + 2]);
				int num3 = HttpEncoderUtility.HexToInt(s[i + 3]);
				int num4 = HttpEncoderUtility.HexToInt(s[i + 4]);
				int num5 = HttpEncoderUtility.HexToInt(s[i + 5]);
				if (num2 < 0 || num3 < 0 || num4 < 0 || num5 < 0)
				{
					goto IL_C8;
				}
				c = (char)(num2 << 12 | num3 << 8 | num4 << 4 | num5);
				i += 5;
				urlDecoder.AddChar(c);
				IL_E5:
				i++;
				continue;
				IL_C8:
				if ((c & 'ﾀ') == '\0')
				{
					urlDecoder.AddByte((byte)c);
					goto IL_E5;
				}
				urlDecoder.AddChar(c);
				goto IL_E5;
			}
			return Utf16StringValidator.ValidateString(urlDecoder.GetString());
		}

		// Token: 0x0600195F RID: 6495 RVA: 0x0004E9F4 File Offset: 0x0004CBF4
		private static HttpEncoder GetCustomEncoderFromConfig()
		{
			RuntimeConfig appConfig = RuntimeConfig.GetAppConfig();
			HttpRuntimeSection httpRuntime = appConfig.HttpRuntime;
			string encoderType = httpRuntime.EncoderType;
			Type type = ConfigUtil.GetType(encoderType, "encoderType", httpRuntime);
			ConfigUtil.CheckBaseType(typeof(HttpEncoder), type, "encoderType", httpRuntime);
			return (HttpEncoder)HttpRuntime.CreatePublicInstanceByWebObjectActivator(type);
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x0004EA48 File Offset: 0x0004CC48
		private static string HeaderEncodeInternal(string value)
		{
			string result = value;
			if (HttpEncoder.HeaderValueNeedsEncoding(value))
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (char c in value)
				{
					if (c < ' ' && c != '\t')
					{
						stringBuilder.Append(HttpEncoder._headerEncodingTable[(int)c]);
					}
					else if (c == '\u007f')
					{
						stringBuilder.Append("%7f");
					}
					else
					{
						stringBuilder.Append(c);
					}
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x0004EAC3 File Offset: 0x0004CCC3
		protected internal virtual void HeaderNameValueEncode(string headerName, string headerValue, out string encodedHeaderName, out string encodedHeaderValue)
		{
			encodedHeaderName = (string.IsNullOrEmpty(headerName) ? headerName : HttpEncoder.HeaderEncodeInternal(headerName));
			encodedHeaderValue = (string.IsNullOrEmpty(headerValue) ? headerValue : HttpEncoder.HeaderEncodeInternal(headerValue));
		}

		// Token: 0x06001962 RID: 6498 RVA: 0x0004EAEC File Offset: 0x0004CCEC
		private static bool HeaderValueNeedsEncoding(string value)
		{
			foreach (char c in value)
			{
				if ((c < ' ' && c != '\t') || c == '\u007f')
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001963 RID: 6499 RVA: 0x0004EB28 File Offset: 0x0004CD28
		internal string HtmlAttributeEncode(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return value;
			}
			if (this._isDefaultEncoder)
			{
				int num = HttpEncoder.IndexOfHtmlAttributeEncodingChars(value, 0);
				if (num == -1)
				{
					return value;
				}
			}
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.HtmlAttributeEncode(value, stringWriter);
			return stringWriter.ToString();
		}

		// Token: 0x06001964 RID: 6500 RVA: 0x0004EB70 File Offset: 0x0004CD70
		protected internal virtual void HtmlAttributeEncode(string value, TextWriter output)
		{
			if (value == null)
			{
				return;
			}
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			HttpWriter httpWriter = output as HttpWriter;
			if (httpWriter != null)
			{
				HttpEncoder.HtmlAttributeEncodeInternal(value, httpWriter);
				return;
			}
			HttpEncoder.HtmlAttributeEncodeInternal(value, output);
		}

		// Token: 0x06001965 RID: 6501 RVA: 0x0004EBA8 File Offset: 0x0004CDA8
		private static void HtmlAttributeEncodeInternal(string value, HttpWriter writer)
		{
			int num = HttpEncoder.IndexOfHtmlAttributeEncodingChars(value, 0);
			if (num == -1)
			{
				writer.Write(value);
				return;
			}
			int length = value.Length;
			int num2 = 0;
			do
			{
				if (num > num2)
				{
					writer.WriteString(value, num2, num - num2);
				}
				char c = value[num];
				if (c <= '&')
				{
					if (c != '"')
					{
						if (c == '&')
						{
							writer.Write("&amp;");
						}
					}
					else
					{
						writer.Write("&quot;");
					}
				}
				else if (c != '\'')
				{
					if (c == '<')
					{
						writer.Write("&lt;");
					}
				}
				else
				{
					writer.Write("&#39;");
				}
				num2 = num + 1;
				if (num2 >= length)
				{
					return;
				}
				num = HttpEncoder.IndexOfHtmlAttributeEncodingChars(value, num2);
			}
			while (num != -1);
			writer.WriteString(value, num2, length - num2);
		}

		// Token: 0x06001966 RID: 6502 RVA: 0x0004EC58 File Offset: 0x0004CE58
		private unsafe static void HtmlAttributeEncodeInternal(string s, TextWriter output)
		{
			int num = HttpEncoder.IndexOfHtmlAttributeEncodingChars(s, 0);
			if (num == -1)
			{
				output.Write(s);
				return;
			}
			int num2 = s.Length - num;
			fixed (string text = s)
			{
				char* ptr = text;
				if (ptr != null)
				{
					ptr += RuntimeHelpers.OffsetToStringData / 2;
				}
				char* ptr2 = ptr;
				while (num-- > 0)
				{
					output.Write(*(ptr2++));
				}
				while (num2-- > 0)
				{
					char c = *(ptr2++);
					if (c <= '<')
					{
						if (c <= '&')
						{
							if (c == '"')
							{
								output.Write("&quot;");
								continue;
							}
							if (c == '&')
							{
								output.Write("&amp;");
								continue;
							}
						}
						else
						{
							if (c == '\'')
							{
								output.Write("&#39;");
								continue;
							}
							if (c == '<')
							{
								output.Write("&lt;");
								continue;
							}
						}
						output.Write(c);
					}
					else
					{
						output.Write(c);
					}
				}
			}
		}

		// Token: 0x06001967 RID: 6503 RVA: 0x0004ED30 File Offset: 0x0004CF30
		internal string HtmlDecode(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return value;
			}
			if (this._isDefaultEncoder)
			{
				return WebUtility.HtmlDecode(value);
			}
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.HtmlDecode(value, stringWriter);
			return stringWriter.ToString();
		}

		// Token: 0x06001968 RID: 6504 RVA: 0x0004ED6F File Offset: 0x0004CF6F
		protected internal virtual void HtmlDecode(string value, TextWriter output)
		{
			WebUtility.HtmlDecode(value, output);
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x0004ED78 File Offset: 0x0004CF78
		internal string HtmlEncode(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return value;
			}
			if (this._isDefaultEncoder)
			{
				return WebUtility.HtmlEncode(value);
			}
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.HtmlEncode(value, stringWriter);
			return stringWriter.ToString();
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x0004EDB7 File Offset: 0x0004CFB7
		protected internal virtual void HtmlEncode(string value, TextWriter output)
		{
			WebUtility.HtmlEncode(value, output);
		}

		// Token: 0x0600196B RID: 6507 RVA: 0x0004EDC0 File Offset: 0x0004CFC0
		private unsafe static int IndexOfHtmlAttributeEncodingChars(string s, int startPos)
		{
			int i = s.Length - startPos;
			fixed (string text = s)
			{
				char* ptr = text;
				if (ptr != null)
				{
					ptr += RuntimeHelpers.OffsetToStringData / 2;
				}
				char* ptr2 = ptr + startPos;
				while (i > 0)
				{
					char c = *ptr2;
					if (c <= '<')
					{
						if (c <= '&')
						{
							if (c != '"' && c != '&')
							{
								goto IL_56;
							}
						}
						else if (c != '\'' && c != '<')
						{
							goto IL_56;
						}
						return s.Length - i;
					}
					IL_56:
					ptr2++;
					i--;
				}
			}
			return -1;
		}

		// Token: 0x0600196C RID: 6508 RVA: 0x0004EE34 File Offset: 0x0004D034
		internal static void InitializeOnFirstRequest()
		{
			HttpEncoder value = HttpEncoder._customEncoderResolver.Value;
		}

		// Token: 0x0600196D RID: 6509 RVA: 0x0004EE4C File Offset: 0x0004D04C
		private static bool IsNonAsciiByte(byte b)
		{
			return b >= 127 || b < 32;
		}

		// Token: 0x0600196E RID: 6510 RVA: 0x0004EE5C File Offset: 0x0004D05C
		protected internal virtual string JavaScriptStringEncode(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = null;
			int startIndex = 0;
			int num = 0;
			int i = 0;
			while (i < value.Length)
			{
				char c = value[i];
				if (this.CharRequiresJavaScriptEncoding(c))
				{
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(value.Length + 5);
					}
					if (num > 0)
					{
						stringBuilder.Append(value, startIndex, num);
					}
					startIndex = i + 1;
					num = 0;
				}
				switch (c)
				{
				case '\b':
					stringBuilder.Append("\\b");
					break;
				case '\t':
					stringBuilder.Append("\\t");
					break;
				case '\n':
					stringBuilder.Append("\\n");
					break;
				case '\v':
					goto IL_E4;
				case '\f':
					stringBuilder.Append("\\f");
					break;
				case '\r':
					stringBuilder.Append("\\r");
					break;
				default:
					if (c != '"')
					{
						if (c != '\\')
						{
							goto IL_E4;
						}
						stringBuilder.Append("\\\\");
					}
					else
					{
						stringBuilder.Append("\\\"");
					}
					break;
				}
				IL_FC:
				i++;
				continue;
				IL_E4:
				if (this.CharRequiresJavaScriptEncoding(c))
				{
					HttpEncoder.AppendCharAsUnicodeJavaScript(stringBuilder, c);
					goto IL_FC;
				}
				num++;
				goto IL_FC;
			}
			if (stringBuilder == null)
			{
				return value;
			}
			if (num > 0)
			{
				stringBuilder.Append(value, startIndex, num);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600196F RID: 6511 RVA: 0x0004EF90 File Offset: 0x0004D190
		internal byte[] UrlDecode(byte[] bytes, int offset, int count)
		{
			if (!HttpEncoder.ValidateUrlEncodingParameters(bytes, offset, count))
			{
				return null;
			}
			int num = 0;
			byte[] array = new byte[count];
			for (int i = 0; i < count; i++)
			{
				int num2 = offset + i;
				byte b = bytes[num2];
				if (b == 43)
				{
					b = 32;
				}
				else if (b == 37 && i < count - 2)
				{
					int num3 = HttpEncoderUtility.HexToInt((char)bytes[num2 + 1]);
					int num4 = HttpEncoderUtility.HexToInt((char)bytes[num2 + 2]);
					if (num3 >= 0 && num4 >= 0)
					{
						b = (byte)(num3 << 4 | num4);
						i += 2;
					}
				}
				array[num++] = b;
			}
			if (num < array.Length)
			{
				byte[] array2 = new byte[num];
				Array.Copy(array, array2, num);
				array = array2;
			}
			return array;
		}

		// Token: 0x06001970 RID: 6512 RVA: 0x0004F034 File Offset: 0x0004D234
		internal string UrlDecode(byte[] bytes, int offset, int count, Encoding encoding)
		{
			if (!HttpEncoder.ValidateUrlEncodingParameters(bytes, offset, count))
			{
				return null;
			}
			HttpEncoder.UrlDecoder urlDecoder = new HttpEncoder.UrlDecoder(count, encoding);
			int i = 0;
			while (i < count)
			{
				int num = offset + i;
				byte b = bytes[num];
				if (b == 43)
				{
					b = 32;
					goto IL_E7;
				}
				if (b != 37 || i >= count - 2)
				{
					goto IL_E7;
				}
				if (bytes[num + 1] == 117 && i < count - 5)
				{
					int num2 = HttpEncoderUtility.HexToInt((char)bytes[num + 2]);
					int num3 = HttpEncoderUtility.HexToInt((char)bytes[num + 3]);
					int num4 = HttpEncoderUtility.HexToInt((char)bytes[num + 4]);
					int num5 = HttpEncoderUtility.HexToInt((char)bytes[num + 5]);
					if (num2 < 0 || num3 < 0 || num4 < 0 || num5 < 0)
					{
						goto IL_E7;
					}
					char ch = (char)(num2 << 12 | num3 << 8 | num4 << 4 | num5);
					i += 5;
					urlDecoder.AddChar(ch);
				}
				else
				{
					int num6 = HttpEncoderUtility.HexToInt((char)bytes[num + 1]);
					int num7 = HttpEncoderUtility.HexToInt((char)bytes[num + 2]);
					if (num6 >= 0 && num7 >= 0)
					{
						b = (byte)(num6 << 4 | num7);
						i += 2;
						goto IL_E7;
					}
					goto IL_E7;
				}
				IL_EE:
				i++;
				continue;
				IL_E7:
				urlDecoder.AddByte(b);
				goto IL_EE;
			}
			return Utf16StringValidator.ValidateString(urlDecoder.GetString());
		}

		// Token: 0x06001971 RID: 6513 RVA: 0x0004F148 File Offset: 0x0004D348
		internal string UrlDecode(string value, Encoding encoding)
		{
			if (value == null)
			{
				return null;
			}
			int length = value.Length;
			HttpEncoder.UrlDecoder urlDecoder = new HttpEncoder.UrlDecoder(length, encoding);
			int i = 0;
			while (i < length)
			{
				char c = value[i];
				if (c == '+')
				{
					c = ' ';
					goto IL_10B;
				}
				if (c != '%' || i >= length - 2)
				{
					goto IL_10B;
				}
				if (value[i + 1] == 'u' && i < length - 5)
				{
					int num = HttpEncoderUtility.HexToInt(value[i + 2]);
					int num2 = HttpEncoderUtility.HexToInt(value[i + 3]);
					int num3 = HttpEncoderUtility.HexToInt(value[i + 4]);
					int num4 = HttpEncoderUtility.HexToInt(value[i + 5]);
					if (num < 0 || num2 < 0 || num3 < 0 || num4 < 0)
					{
						goto IL_10B;
					}
					c = (char)(num << 12 | num2 << 8 | num3 << 4 | num4);
					i += 5;
					urlDecoder.AddChar(c);
				}
				else
				{
					int num5 = HttpEncoderUtility.HexToInt(value[i + 1]);
					int num6 = HttpEncoderUtility.HexToInt(value[i + 2]);
					if (num5 < 0 || num6 < 0)
					{
						goto IL_10B;
					}
					byte b = (byte)(num5 << 4 | num6);
					i += 2;
					urlDecoder.AddByte(b);
				}
				IL_125:
				i++;
				continue;
				IL_10B:
				if ((c & 'ﾀ') == '\0')
				{
					urlDecoder.AddByte((byte)c);
					goto IL_125;
				}
				urlDecoder.AddChar(c);
				goto IL_125;
			}
			return Utf16StringValidator.ValidateString(urlDecoder.GetString());
		}

		// Token: 0x06001972 RID: 6514 RVA: 0x0004F290 File Offset: 0x0004D490
		internal byte[] UrlEncode(byte[] bytes, int offset, int count, bool alwaysCreateNewReturnValue)
		{
			byte[] array = this.UrlEncode(bytes, offset, count);
			if (!alwaysCreateNewReturnValue || array == null || array != bytes)
			{
				return array;
			}
			return (byte[])array.Clone();
		}

		// Token: 0x06001973 RID: 6515 RVA: 0x0004F2C0 File Offset: 0x0004D4C0
		protected internal virtual byte[] UrlEncode(byte[] bytes, int offset, int count)
		{
			if (!HttpEncoder.ValidateUrlEncodingParameters(bytes, offset, count))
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
				else if (!HttpEncoderUtility.IsUrlSafeChar(c))
				{
					num2++;
				}
			}
			if (num != 0 || num2 != 0)
			{
				byte[] array = new byte[count + num2 * 2];
				int num3 = 0;
				for (int j = 0; j < count; j++)
				{
					byte b = bytes[offset + j];
					char c2 = (char)b;
					if (HttpEncoderUtility.IsUrlSafeChar(c2))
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
						array[num3++] = (byte)HttpEncoderUtility.IntToHex(b >> 4 & 15);
						array[num3++] = (byte)HttpEncoderUtility.IntToHex((int)(b & 15));
					}
				}
				return array;
			}
			if (offset == 0 && bytes.Length == count)
			{
				return bytes;
			}
			byte[] array2 = new byte[count];
			Buffer.BlockCopy(bytes, offset, array2, 0, count);
			return array2;
		}

		// Token: 0x06001974 RID: 6516 RVA: 0x0004F3B4 File Offset: 0x0004D5B4
		internal string UrlEncodeNonAscii(string str, Encoding e)
		{
			if (string.IsNullOrEmpty(str))
			{
				return str;
			}
			if (e == null)
			{
				e = Encoding.UTF8;
			}
			byte[] bytes = e.GetBytes(str);
			byte[] bytes2 = this.UrlEncodeNonAscii(bytes, 0, bytes.Length, false);
			return Encoding.ASCII.GetString(bytes2);
		}

		// Token: 0x06001975 RID: 6517 RVA: 0x0004F3F8 File Offset: 0x0004D5F8
		internal byte[] UrlEncodeNonAscii(byte[] bytes, int offset, int count, bool alwaysCreateNewReturnValue)
		{
			if (!HttpEncoder.ValidateUrlEncodingParameters(bytes, offset, count))
			{
				return null;
			}
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				if (HttpEncoder.IsNonAsciiByte(bytes[offset + i]))
				{
					num++;
				}
			}
			if (!alwaysCreateNewReturnValue && num == 0)
			{
				return bytes;
			}
			byte[] array = new byte[count + num * 2];
			int num2 = 0;
			for (int j = 0; j < count; j++)
			{
				byte b = bytes[offset + j];
				if (HttpEncoder.IsNonAsciiByte(b))
				{
					array[num2++] = 37;
					array[num2++] = (byte)HttpEncoderUtility.IntToHex(b >> 4 & 15);
					array[num2++] = (byte)HttpEncoderUtility.IntToHex((int)(b & 15));
				}
				else
				{
					array[num2++] = b;
				}
			}
			return array;
		}

		// Token: 0x06001976 RID: 6518 RVA: 0x0004F4A4 File Offset: 0x0004D6A4
		[Obsolete("This method produces non-standards-compliant output and has interoperability issues. The preferred alternative is UrlEncode(*).")]
		internal string UrlEncodeUnicode(string value, bool ignoreAscii)
		{
			if (value == null)
			{
				return null;
			}
			int length = value.Length;
			StringBuilder stringBuilder = new StringBuilder(length);
			for (int i = 0; i < length; i++)
			{
				char c = value[i];
				if ((c & 'ﾀ') == '\0')
				{
					if (ignoreAscii || HttpEncoderUtility.IsUrlSafeChar(c))
					{
						stringBuilder.Append(c);
					}
					else if (c == ' ')
					{
						stringBuilder.Append('+');
					}
					else
					{
						stringBuilder.Append('%');
						stringBuilder.Append(HttpEncoderUtility.IntToHex((int)(c >> 4 & '\u000f')));
						stringBuilder.Append(HttpEncoderUtility.IntToHex((int)(c & '\u000f')));
					}
				}
				else
				{
					stringBuilder.Append("%u");
					stringBuilder.Append(HttpEncoderUtility.IntToHex((int)(c >> 12 & '\u000f')));
					stringBuilder.Append(HttpEncoderUtility.IntToHex((int)(c >> 8 & '\u000f')));
					stringBuilder.Append(HttpEncoderUtility.IntToHex((int)(c >> 4 & '\u000f')));
					stringBuilder.Append(HttpEncoderUtility.IntToHex((int)(c & '\u000f')));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001977 RID: 6519 RVA: 0x0004F598 File Offset: 0x0004D798
		protected internal virtual string UrlPathEncode(string value)
		{
			if (!BinaryCompatibility.Current.TargetsAtLeastFramework46)
			{
				return this.UrlPathEncodeImpl(value);
			}
			if (string.IsNullOrEmpty(value))
			{
				return value;
			}
			string str;
			string value2;
			string str2;
			if (!UriUtil.TrySplitUriForPathEncode(value, out str, out value2, out str2, false))
			{
				str = null;
				value2 = value;
				str2 = null;
			}
			return str + this.UrlPathEncodeImpl(value2) + str2;
		}

		// Token: 0x06001978 RID: 6520 RVA: 0x0004F5E8 File Offset: 0x0004D7E8
		private string UrlPathEncodeImpl(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return value;
			}
			int num = value.IndexOf('?');
			if (num >= 0)
			{
				return this.UrlPathEncodeImpl(value.Substring(0, num)) + value.Substring(num);
			}
			return HttpEncoderUtility.UrlEncodeSpaces(this.UrlEncodeNonAscii(value, Encoding.UTF8));
		}

		// Token: 0x06001979 RID: 6521 RVA: 0x0004F638 File Offset: 0x0004D838
		internal byte[] UrlTokenDecode(string input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			int length = input.Length;
			if (length < 1)
			{
				return new byte[0];
			}
			int num = (int)(input[length - 1] - '0');
			if (num < 0 || num > 10)
			{
				return null;
			}
			char[] array = new char[length - 1 + num];
			for (int i = 0; i < length - 1; i++)
			{
				char c = input[i];
				if (c != '-')
				{
					if (c != '_')
					{
						array[i] = c;
					}
					else
					{
						array[i] = '/';
					}
				}
				else
				{
					array[i] = '+';
				}
			}
			for (int j = length - 1; j < array.Length; j++)
			{
				array[j] = '=';
			}
			return Convert.FromBase64CharArray(array, 0, array.Length);
		}

		// Token: 0x0600197A RID: 6522 RVA: 0x0004F6E4 File Offset: 0x0004D8E4
		internal string UrlTokenEncode(byte[] input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (input.Length < 1)
			{
				return string.Empty;
			}
			string text = Convert.ToBase64String(input);
			if (text == null)
			{
				return null;
			}
			int num = text.Length;
			while (num > 0 && text[num - 1] == '=')
			{
				num--;
			}
			char[] array = new char[num + 1];
			array[num] = (char)(48 + text.Length - num);
			for (int i = 0; i < num; i++)
			{
				char c = text[i];
				if (c != '+')
				{
					if (c != '/')
					{
						if (c != '=')
						{
							array[i] = c;
						}
						else
						{
							array[i] = c;
						}
					}
					else
					{
						array[i] = '_';
					}
				}
				else
				{
					array[i] = '-';
				}
			}
			return new string(array);
		}

		// Token: 0x0600197B RID: 6523 RVA: 0x0004F79C File Offset: 0x0004D99C
		internal static bool ValidateUrlEncodingParameters(byte[] bytes, int offset, int count)
		{
			if (bytes == null && count == 0)
			{
				return false;
			}
			if (bytes == null)
			{
				throw new ArgumentNullException("bytes");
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

		// Token: 0x040017C9 RID: 6089
		private static HttpEncoder _customEncoder;

		// Token: 0x040017CA RID: 6090
		private readonly bool _isDefaultEncoder;

		// Token: 0x040017CB RID: 6091
		private static readonly Lazy<HttpEncoder> _customEncoderResolver = new Lazy<HttpEncoder>(new Func<HttpEncoder>(HttpEncoder.GetCustomEncoderFromConfig));

		// Token: 0x040017CC RID: 6092
		private static readonly HttpEncoder _defaultEncoder = new HttpEncoder();

		// Token: 0x040017CD RID: 6093
		private static readonly string[] _headerEncodingTable = new string[]
		{
			"%00",
			"%01",
			"%02",
			"%03",
			"%04",
			"%05",
			"%06",
			"%07",
			"%08",
			"%09",
			"%0a",
			"%0b",
			"%0c",
			"%0d",
			"%0e",
			"%0f",
			"%10",
			"%11",
			"%12",
			"%13",
			"%14",
			"%15",
			"%16",
			"%17",
			"%18",
			"%19",
			"%1a",
			"%1b",
			"%1c",
			"%1d",
			"%1e",
			"%1f"
		};

		// Token: 0x0200094A RID: 2378
		private class UrlDecoder
		{
			// Token: 0x0600698A RID: 27018 RVA: 0x001774E4 File Offset: 0x001756E4
			private void FlushBytes()
			{
				if (this._numBytes > 0)
				{
					this._numChars += this._encoding.GetChars(this._byteBuffer, 0, this._numBytes, this._charBuffer, this._numChars);
					this._numBytes = 0;
				}
			}

			// Token: 0x0600698B RID: 27019 RVA: 0x00177532 File Offset: 0x00175732
			internal UrlDecoder(int bufferSize, Encoding encoding)
			{
				this._bufferSize = bufferSize;
				this._encoding = encoding;
				this._charBuffer = new char[bufferSize];
			}

			// Token: 0x0600698C RID: 27020 RVA: 0x00177554 File Offset: 0x00175754
			internal void AddChar(char ch)
			{
				if (this._numBytes > 0)
				{
					this.FlushBytes();
				}
				char[] charBuffer = this._charBuffer;
				int numChars = this._numChars;
				this._numChars = numChars + 1;
				charBuffer[numChars] = ch;
			}

			// Token: 0x0600698D RID: 27021 RVA: 0x0017758C File Offset: 0x0017578C
			internal void AddByte(byte b)
			{
				if (this._byteBuffer == null)
				{
					this._byteBuffer = new byte[this._bufferSize];
				}
				byte[] byteBuffer = this._byteBuffer;
				int numBytes = this._numBytes;
				this._numBytes = numBytes + 1;
				byteBuffer[numBytes] = b;
			}

			// Token: 0x0600698E RID: 27022 RVA: 0x001775CB File Offset: 0x001757CB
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

			// Token: 0x040037C9 RID: 14281
			private int _bufferSize;

			// Token: 0x040037CA RID: 14282
			private int _numChars;

			// Token: 0x040037CB RID: 14283
			private char[] _charBuffer;

			// Token: 0x040037CC RID: 14284
			private int _numBytes;

			// Token: 0x040037CD RID: 14285
			private byte[] _byteBuffer;

			// Token: 0x040037CE RID: 14286
			private Encoding _encoding;
		}
	}
}
