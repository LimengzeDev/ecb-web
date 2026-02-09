using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200008B RID: 139
	internal static class StringUtils
	{
		// Token: 0x0600069C RID: 1692 RVA: 0x0001AF80 File Offset: 0x00019180
		public static string FormatWith(this string format, IFormatProvider provider, params object[] args)
		{
			ValidationUtils.ArgumentNotNull(format, "format");
			return string.Format(provider, format, args);
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x0001AF98 File Offset: 0x00019198
		public static bool ContainsWhiteSpace(string s)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			for (int i = 0; i < s.Length; i++)
			{
				if (char.IsWhiteSpace(s[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0001AFE4 File Offset: 0x000191E4
		public static bool IsWhiteSpace(string s)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			if (s.Length == 0)
			{
				return false;
			}
			for (int i = 0; i < s.Length; i++)
			{
				if (!char.IsWhiteSpace(s[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0001B03C File Offset: 0x0001923C
		public static string EnsureEndsWith(string target, string value)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (target.Length >= value.Length)
			{
				if (string.Compare(target, target.Length - value.Length, value, 0, value.Length, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return target;
				}
				string text = target.TrimEnd(null);
				if (string.Compare(text, text.Length - value.Length, value, 0, value.Length, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return target;
				}
			}
			return target + value;
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0001B0D8 File Offset: 0x000192D8
		public static bool IsNullOrEmptyOrWhiteSpace(string s)
		{
			return string.IsNullOrEmpty(s) || StringUtils.IsWhiteSpace(s);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x0001B0F8 File Offset: 0x000192F8
		public static void IfNotNullOrEmpty(string value, Action<string> action)
		{
			StringUtils.IfNotNullOrEmpty(value, action, null);
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0001B104 File Offset: 0x00019304
		private static void IfNotNullOrEmpty(string value, Action<string> trueAction, Action<string> falseAction)
		{
			if (!string.IsNullOrEmpty(value))
			{
				if (trueAction != null)
				{
					trueAction(value);
					return;
				}
			}
			else if (falseAction != null)
			{
				falseAction(value);
			}
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x0001B12C File Offset: 0x0001932C
		public static string Indent(string s, int indentation)
		{
			return StringUtils.Indent(s, indentation, ' ');
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0001B138 File Offset: 0x00019338
		public static string Indent(string s, int indentation, char indentChar)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			if (indentation <= 0)
			{
				throw new ArgumentException("Must be greater than zero.", "indentation");
			}
			StringReader textReader = new StringReader(s);
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			StringUtils.ActionTextReaderLine(textReader, stringWriter, delegate(TextWriter tw, string line)
			{
				tw.Write(new string(indentChar, indentation));
				tw.Write(line);
			});
			return stringWriter.ToString();
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x0001B1B8 File Offset: 0x000193B8
		private static void ActionTextReaderLine(TextReader textReader, TextWriter textWriter, StringUtils.ActionLine lineAction)
		{
			bool flag = true;
			string line;
			while ((line = textReader.ReadLine()) != null)
			{
				if (!flag)
				{
					textWriter.WriteLine();
				}
				else
				{
					flag = false;
				}
				lineAction(textWriter, line);
			}
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x0001B1F8 File Offset: 0x000193F8
		public static string NumberLines(string s)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			StringReader textReader = new StringReader(s);
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			int lineNumber = 1;
			StringUtils.ActionTextReaderLine(textReader, stringWriter, delegate(TextWriter tw, string line)
			{
				tw.Write(lineNumber.ToString(CultureInfo.InvariantCulture).PadLeft(4));
				tw.Write(". ");
				tw.Write(line);
				lineNumber++;
			});
			return stringWriter.ToString();
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0001B254 File Offset: 0x00019454
		public static string NullEmptyString(string s)
		{
			if (!string.IsNullOrEmpty(s))
			{
				return s;
			}
			return null;
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0001B264 File Offset: 0x00019464
		public static string ReplaceNewLines(string s, string replacement)
		{
			StringReader stringReader = new StringReader(s);
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			string value;
			while ((value = stringReader.ReadLine()) != null)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append(replacement);
				}
				stringBuilder.Append(value);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0001B2B8 File Offset: 0x000194B8
		public static string Truncate(string s, int maximumLength)
		{
			return StringUtils.Truncate(s, maximumLength, "...");
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0001B2C8 File Offset: 0x000194C8
		public static string Truncate(string s, int maximumLength, string suffix)
		{
			if (suffix == null)
			{
				throw new ArgumentNullException("suffix");
			}
			if (maximumLength <= 0)
			{
				throw new ArgumentException("Maximum length must be greater than zero.", "maximumLength");
			}
			int num = maximumLength - suffix.Length;
			if (num <= 0)
			{
				throw new ArgumentException("Length of suffix string is greater or equal to maximumLength");
			}
			if (s != null && s.Length > maximumLength)
			{
				string text = s.Substring(0, num);
				text = text.Trim();
				return text + suffix;
			}
			return s;
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x0001B34C File Offset: 0x0001954C
		public static StringWriter CreateStringWriter(int capacity)
		{
			StringBuilder sb = new StringBuilder(capacity);
			return new StringWriter(sb, CultureInfo.InvariantCulture);
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x0001B374 File Offset: 0x00019574
		public static int? GetLength(string value)
		{
			if (value == null)
			{
				return null;
			}
			return new int?(value.Length);
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x0001B3A0 File Offset: 0x000195A0
		public static string ToCharAsUnicode(char c)
		{
			char c2 = MathUtils.IntToHex((int)(c >> 12 & '\u000f'));
			char c3 = MathUtils.IntToHex((int)(c >> 8 & '\u000f'));
			char c4 = MathUtils.IntToHex((int)(c >> 4 & '\u000f'));
			char c5 = MathUtils.IntToHex((int)(c & '\u000f'));
			return new string(new char[]
			{
				'\\',
				'u',
				c2,
				c3,
				c4,
				c5
			});
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x0001B410 File Offset: 0x00019610
		public static void WriteCharAsUnicode(TextWriter writer, char c)
		{
			ValidationUtils.ArgumentNotNull(writer, "writer");
			char value = MathUtils.IntToHex((int)(c >> 12 & '\u000f'));
			char value2 = MathUtils.IntToHex((int)(c >> 8 & '\u000f'));
			char value3 = MathUtils.IntToHex((int)(c >> 4 & '\u000f'));
			char value4 = MathUtils.IntToHex((int)(c & '\u000f'));
			writer.Write('\\');
			writer.Write('u');
			writer.Write(value);
			writer.Write(value2);
			writer.Write(value3);
			writer.Write(value4);
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x0001B488 File Offset: 0x00019688
		public static TSource ForgivingCaseSensitiveFind<TSource>(this IEnumerable<TSource> source, System.Func<TSource, string> valueSelector, string testValue)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (valueSelector == null)
			{
				throw new ArgumentNullException("valueSelector");
			}
			IEnumerable<TSource> source2 = from s in source
			where string.Compare(valueSelector(s), testValue, StringComparison.OrdinalIgnoreCase) == 0
			select s;
			if (source2.Count<TSource>() <= 1)
			{
				return source2.SingleOrDefault<TSource>();
			}
			IEnumerable<TSource> source3 = from s in source
			where string.Compare(valueSelector(s), testValue, StringComparison.Ordinal) == 0
			select s;
			return source3.SingleOrDefault<TSource>();
		}

		// Token: 0x04000201 RID: 513
		public const string CarriageReturnLineFeed = "\r\n";

		// Token: 0x04000202 RID: 514
		public const string Empty = "";

		// Token: 0x04000203 RID: 515
		public const char CarriageReturn = '\r';

		// Token: 0x04000204 RID: 516
		public const char LineFeed = '\n';

		// Token: 0x04000205 RID: 517
		public const char Tab = '\t';

		// Token: 0x020000C5 RID: 197
		// (Invoke) Token: 0x06000833 RID: 2099
		private delegate void ActionLine(TextWriter textWriter, string line);
	}
}
