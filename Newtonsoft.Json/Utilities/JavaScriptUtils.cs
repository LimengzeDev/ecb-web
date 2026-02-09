using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000D0 RID: 208
	internal static class JavaScriptUtils
	{
		// Token: 0x060009A8 RID: 2472 RVA: 0x0002370C File Offset: 0x0002190C
		static JavaScriptUtils()
		{
			IList<char> list = new List<char>
			{
				'\n',
				'\r',
				'\t',
				'\\',
				'\f',
				'\b'
			};
			for (int i = 0; i < 32; i++)
			{
				list.Add((char)i);
			}
			foreach (char c in list.Union(new char[]
			{
				'\''
			}))
			{
				JavaScriptUtils.SingleQuoteCharEscapeFlags[(int)c] = true;
			}
			foreach (char c2 in list.Union(new char[]
			{
				'"'
			}))
			{
				JavaScriptUtils.DoubleQuoteCharEscapeFlags[(int)c2] = true;
			}
			foreach (char c3 in list.Union(new char[]
			{
				'"',
				'\'',
				'<',
				'>',
				'&'
			}))
			{
				JavaScriptUtils.HtmlCharEscapeFlags[(int)c3] = true;
			}
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x00023898 File Offset: 0x00021A98
		public static void WriteEscapedJavaScriptString(TextWriter writer, string s, char delimiter, bool appendDelimiters, bool[] charEscapeFlags, StringEscapeHandling stringEscapeHandling)
		{
			if (appendDelimiters)
			{
				writer.Write(delimiter);
			}
			if (s != null)
			{
				char[] array = null;
				char[] array2 = null;
				int num = 0;
				for (int i = 0; i < s.Length; i++)
				{
					char c = s[i];
					if ((int)c >= charEscapeFlags.Length || charEscapeFlags[(int)c])
					{
						char c2 = c;
						string text;
						if (c2 <= '\\')
						{
							switch (c2)
							{
							case '\b':
								text = "\\b";
								break;
							case '\t':
								text = "\\t";
								break;
							case '\n':
								text = "\\n";
								break;
							case '\v':
								goto IL_E8;
							case '\f':
								text = "\\f";
								break;
							case '\r':
								text = "\\r";
								break;
							default:
								if (c2 != '\\')
								{
									goto IL_E8;
								}
								text = "\\\\";
								break;
							}
						}
						else if (c2 != '\u0085')
						{
							switch (c2)
							{
							case '\u2028':
								text = "\\u2028";
								break;
							case '\u2029':
								text = "\\u2029";
								break;
							default:
								goto IL_E8;
							}
						}
						else
						{
							text = "\\u0085";
						}
						IL_13B:
						if (text == null)
						{
							goto IL_17B;
						}
						if (i > num)
						{
							if (array == null)
							{
								array = s.ToCharArray();
							}
							writer.Write(array, num, i - num);
						}
						num = i + 1;
						if (!string.Equals(text, "!"))
						{
							writer.Write(text);
							goto IL_17B;
						}
						writer.Write(array2);
						goto IL_17B;
						IL_E8:
						if ((int)c >= charEscapeFlags.Length && stringEscapeHandling != StringEscapeHandling.EscapeNonAscii)
						{
							text = null;
							goto IL_13B;
						}
						if (c == '\'' && stringEscapeHandling != StringEscapeHandling.EscapeHtml)
						{
							text = "\\'";
							goto IL_13B;
						}
						if (c == '"' && stringEscapeHandling != StringEscapeHandling.EscapeHtml)
						{
							text = "\\\"";
							goto IL_13B;
						}
						if (array2 == null)
						{
							array2 = new char[6];
						}
						StringUtils.ToCharAsUnicode(c, array2);
						text = "!";
						goto IL_13B;
					}
					IL_17B:;
				}
				if (num == 0)
				{
					writer.Write(s);
				}
				else
				{
					if (array == null)
					{
						array = s.ToCharArray();
					}
					writer.Write(array, num, s.Length - num);
				}
			}
			if (appendDelimiters)
			{
				writer.Write(delimiter);
			}
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x00023A60 File Offset: 0x00021C60
		public static string ToEscapedJavaScriptString(string value)
		{
			return JavaScriptUtils.ToEscapedJavaScriptString(value, '"', true);
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x00023A6C File Offset: 0x00021C6C
		public static string ToEscapedJavaScriptString(string value, char delimiter, bool appendDelimiters)
		{
			string result;
			using (StringWriter stringWriter = StringUtils.CreateStringWriter(StringUtils.GetLength(value) ?? 16))
			{
				JavaScriptUtils.WriteEscapedJavaScriptString(stringWriter, value, delimiter, appendDelimiters, (delimiter == '"') ? JavaScriptUtils.DoubleQuoteCharEscapeFlags : JavaScriptUtils.SingleQuoteCharEscapeFlags, StringEscapeHandling.Default);
				result = stringWriter.ToString();
			}
			return result;
		}

		// Token: 0x04000311 RID: 785
		private const string EscapedUnicodeText = "!";

		// Token: 0x04000312 RID: 786
		internal static readonly bool[] SingleQuoteCharEscapeFlags = new bool[128];

		// Token: 0x04000313 RID: 787
		internal static readonly bool[] DoubleQuoteCharEscapeFlags = new bool[128];

		// Token: 0x04000314 RID: 788
		internal static readonly bool[] HtmlCharEscapeFlags = new bool[128];
	}
}
