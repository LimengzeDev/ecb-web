using System;
using System.IO;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200007E RID: 126
	internal static class JavaScriptUtils
	{
		// Token: 0x06000600 RID: 1536 RVA: 0x0001863C File Offset: 0x0001683C
		public static void WriteEscapedJavaScriptString(TextWriter writer, string value, char delimiter, bool appendDelimiters)
		{
			if (appendDelimiters)
			{
				writer.Write(delimiter);
			}
			if (value != null)
			{
				int num = 0;
				int num2 = 0;
				char[] array = null;
				int i = 0;
				while (i < value.Length)
				{
					char c = value[i];
					char c2 = c;
					string text;
					if (c2 <= '\'')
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
							goto IL_13D;
						case '\f':
							text = "\\f";
							break;
						case '\r':
							text = "\\r";
							break;
						default:
							if (c2 != '"')
							{
								if (c2 != '\'')
								{
									goto IL_13D;
								}
								text = ((delimiter == '\'') ? "\\'" : null);
							}
							else
							{
								text = ((delimiter == '"') ? "\\\"" : null);
							}
							break;
						}
					}
					else if (c2 != '\\')
					{
						if (c2 != '\u0085')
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
								goto IL_13D;
							}
						}
						else
						{
							text = "\\u0085";
						}
					}
					else
					{
						text = "\\\\";
					}
					IL_155:
					if (text != null)
					{
						if (array == null)
						{
							array = value.ToCharArray();
						}
						if (num2 > 0)
						{
							writer.Write(array, num, num2);
							num2 = 0;
						}
						writer.Write(text);
						num = i + 1;
					}
					else
					{
						num2++;
					}
					i++;
					continue;
					IL_13D:
					text = ((c <= '\u001f') ? StringUtils.ToCharAsUnicode(c) : null);
					goto IL_155;
				}
				if (num2 > 0)
				{
					if (num == 0)
					{
						writer.Write(value);
					}
					else
					{
						writer.Write(array, num, num2);
					}
				}
			}
			if (appendDelimiters)
			{
				writer.Write(delimiter);
			}
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0001881C File Offset: 0x00016A1C
		public static string ToEscapedJavaScriptString(string value)
		{
			return JavaScriptUtils.ToEscapedJavaScriptString(value, '"', true);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x00018828 File Offset: 0x00016A28
		public static string ToEscapedJavaScriptString(string value, char delimiter, bool appendDelimiters)
		{
			string result;
			using (StringWriter stringWriter = StringUtils.CreateStringWriter(StringUtils.GetLength(value) ?? 16))
			{
				JavaScriptUtils.WriteEscapedJavaScriptString(stringWriter, value, delimiter, appendDelimiters);
				result = stringWriter.ToString();
			}
			return result;
		}
	}
}
