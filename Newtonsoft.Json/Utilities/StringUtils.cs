using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000DA RID: 218
	internal static class StringUtils
	{
		// Token: 0x06000A2C RID: 2604 RVA: 0x00025AC0 File Offset: 0x00023CC0
		public static string FormatWith(this string format, IFormatProvider provider, object arg0)
		{
			return format.FormatWith(provider, new object[]
			{
				arg0
			});
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00025AE0 File Offset: 0x00023CE0
		public static string FormatWith(this string format, IFormatProvider provider, object arg0, object arg1)
		{
			return format.FormatWith(provider, new object[]
			{
				arg0,
				arg1
			});
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00025B04 File Offset: 0x00023D04
		public static string FormatWith(this string format, IFormatProvider provider, object arg0, object arg1, object arg2)
		{
			return format.FormatWith(provider, new object[]
			{
				arg0,
				arg1,
				arg2
			});
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00025B2D File Offset: 0x00023D2D
		public static string FormatWith(this string format, IFormatProvider provider, params object[] args)
		{
			ValidationUtils.ArgumentNotNull(format, "format");
			return string.Format(provider, format, args);
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00025B44 File Offset: 0x00023D44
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

		// Token: 0x06000A31 RID: 2609 RVA: 0x00025B8B File Offset: 0x00023D8B
		public static string NullEmptyString(string s)
		{
			if (!string.IsNullOrEmpty(s))
			{
				return s;
			}
			return null;
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x00025B98 File Offset: 0x00023D98
		public static StringWriter CreateStringWriter(int capacity)
		{
			StringBuilder sb = new StringBuilder(capacity);
			return new StringWriter(sb, CultureInfo.InvariantCulture);
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x00025BBC File Offset: 0x00023DBC
		public static int? GetLength(string value)
		{
			if (value == null)
			{
				return null;
			}
			return new int?(value.Length);
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x00025BE4 File Offset: 0x00023DE4
		public static void ToCharAsUnicode(char c, char[] buffer)
		{
			buffer[0] = '\\';
			buffer[1] = 'u';
			buffer[2] = MathUtils.IntToHex((int)(c >> 12 & '\u000f'));
			buffer[3] = MathUtils.IntToHex((int)(c >> 8 & '\u000f'));
			buffer[4] = MathUtils.IntToHex((int)(c >> 4 & '\u000f'));
			buffer[5] = MathUtils.IntToHex((int)(c & '\u000f'));
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x00025C70 File Offset: 0x00023E70
		public static TSource ForgivingCaseSensitiveFind<TSource>(this IEnumerable<TSource> source, Func<TSource, string> valueSelector, string testValue)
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
			where string.Equals(valueSelector(s), testValue, StringComparison.OrdinalIgnoreCase)
			select s;
			if (source2.Count<TSource>() <= 1)
			{
				return source2.SingleOrDefault<TSource>();
			}
			IEnumerable<TSource> source3 = from s in source
			where string.Equals(valueSelector(s), testValue, StringComparison.Ordinal)
			select s;
			return source3.SingleOrDefault<TSource>();
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x00025CF8 File Offset: 0x00023EF8
		public static string ToCamelCase(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return s;
			}
			if (!char.IsUpper(s[0]))
			{
				return s;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < s.Length; i++)
			{
				bool flag = i + 1 < s.Length;
				if (i != 0 && flag && !char.IsUpper(s[i + 1]))
				{
					stringBuilder.Append(s.Substring(i));
					break;
				}
				char value = char.ToLower(s[i], CultureInfo.InvariantCulture);
				stringBuilder.Append(value);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x00025D8A File Offset: 0x00023F8A
		public static bool IsHighSurrogate(char c)
		{
			return char.IsHighSurrogate(c);
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x00025D92 File Offset: 0x00023F92
		public static bool IsLowSurrogate(char c)
		{
			return char.IsLowSurrogate(c);
		}

		// Token: 0x04000332 RID: 818
		public const string CarriageReturnLineFeed = "\r\n";

		// Token: 0x04000333 RID: 819
		public const string Empty = "";

		// Token: 0x04000334 RID: 820
		public const char CarriageReturn = '\r';

		// Token: 0x04000335 RID: 821
		public const char LineFeed = '\n';

		// Token: 0x04000336 RID: 822
		public const char Tab = '\t';
	}
}
