using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Runtime.Serialization;
using System.Xml;
using Newtonsoft.Json.Linq;

namespace System.Net.Http
{
	// Token: 0x02000030 RID: 48
	internal static class FormattingUtilities
	{
		// Token: 0x06000185 RID: 389 RVA: 0x00006FEA File Offset: 0x000051EA
		public static bool IsJTokenType(Type type)
		{
			return typeof(JToken).IsAssignableFrom(type);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00006FFC File Offset: 0x000051FC
		public static HttpContentHeaders CreateEmptyContentHeaders()
		{
			HttpContent httpContent = null;
			HttpContentHeaders httpContentHeaders = null;
			try
			{
				httpContent = new StringContent(string.Empty);
				httpContentHeaders = httpContent.Headers;
				httpContentHeaders.Clear();
			}
			finally
			{
				if (httpContent != null)
				{
					httpContent.Dispose();
				}
			}
			return httpContentHeaders;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00007044 File Offset: 0x00005244
		public static XmlDictionaryReaderQuotas CreateDefaultReaderQuotas()
		{
			return new XmlDictionaryReaderQuotas
			{
				MaxArrayLength = int.MaxValue,
				MaxBytesPerRead = int.MaxValue,
				MaxDepth = 256,
				MaxNameTableCharCount = int.MaxValue,
				MaxStringContentLength = int.MaxValue
			};
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00007090 File Offset: 0x00005290
		public static string UnquoteToken(string token)
		{
			if (string.IsNullOrWhiteSpace(token))
			{
				return token;
			}
			if (token.StartsWith("\"", StringComparison.Ordinal) && token.EndsWith("\"", StringComparison.Ordinal) && token.Length > 1)
			{
				return token.Substring(1, token.Length - 2);
			}
			return token;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x000070FC File Offset: 0x000052FC
		public static bool ValidateHeaderToken(string token)
		{
			if (token != null)
			{
				return !token.Any((char c) => c < '!' || c > '~' || "()<>@,;:\\\"/[]?={}".IndexOf(c) != -1);
			}
			return false;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000712C File Offset: 0x0000532C
		public static string DateToString(DateTimeOffset dateTime)
		{
			return dateTime.ToUniversalTime().ToString("r", CultureInfo.InvariantCulture);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00007152 File Offset: 0x00005352
		public static bool TryParseDate(string input, out DateTimeOffset result)
		{
			return DateTimeOffset.TryParseExact(input, FormattingUtilities.dateFormats, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.AssumeUniversal, out result);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00007167 File Offset: 0x00005367
		public static bool TryParseInt32(string value, out int result)
		{
			return int.TryParse(value, NumberStyles.None, NumberFormatInfo.InvariantInfo, out result);
		}

		// Token: 0x0400005B RID: 91
		private const string NonTokenChars = "()<>@,;:\\\"/[]?={}";

		// Token: 0x0400005C RID: 92
		public const double Match = 1.0;

		// Token: 0x0400005D RID: 93
		public const double NoMatch = 0.0;

		// Token: 0x0400005E RID: 94
		public const int DefaultMaxDepth = 256;

		// Token: 0x0400005F RID: 95
		public const int DefaultMinDepth = 1;

		// Token: 0x04000060 RID: 96
		public const string HttpRequestedWithHeader = "x-requested-with";

		// Token: 0x04000061 RID: 97
		public const string HttpRequestedWithHeaderValue = "XMLHttpRequest";

		// Token: 0x04000062 RID: 98
		public const string HttpHostHeader = "Host";

		// Token: 0x04000063 RID: 99
		public const string HttpVersionToken = "HTTP";

		// Token: 0x04000064 RID: 100
		private static readonly string[] dateFormats = new string[]
		{
			"ddd, d MMM yyyy H:m:s 'GMT'",
			"ddd, d MMM yyyy H:m:s",
			"d MMM yyyy H:m:s 'GMT'",
			"d MMM yyyy H:m:s",
			"ddd, d MMM yy H:m:s 'GMT'",
			"ddd, d MMM yy H:m:s",
			"d MMM yy H:m:s 'GMT'",
			"d MMM yy H:m:s",
			"dddd, d'-'MMM'-'yy H:m:s 'GMT'",
			"dddd, d'-'MMM'-'yy H:m:s",
			"ddd MMM d H:m:s yyyy",
			"ddd, d MMM yyyy H:m:s zzz",
			"ddd, d MMM yyyy H:m:s",
			"d MMM yyyy H:m:s zzz",
			"d MMM yyyy H:m:s"
		};

		// Token: 0x04000065 RID: 101
		public static readonly Type HttpRequestMessageType = typeof(HttpRequestMessage);

		// Token: 0x04000066 RID: 102
		public static readonly Type HttpResponseMessageType = typeof(HttpResponseMessage);

		// Token: 0x04000067 RID: 103
		public static readonly Type HttpContentType = typeof(HttpContent);

		// Token: 0x04000068 RID: 104
		public static readonly Type DelegatingEnumerableGenericType = typeof(DelegatingEnumerable<>);

		// Token: 0x04000069 RID: 105
		public static readonly Type EnumerableInterfaceGenericType = typeof(IEnumerable<>);

		// Token: 0x0400006A RID: 106
		public static readonly Type QueryableInterfaceGenericType = typeof(IQueryable<>);

		// Token: 0x0400006B RID: 107
		public static readonly XsdDataContractExporter XsdDataContractExporter = new XsdDataContractExporter();
	}
}
