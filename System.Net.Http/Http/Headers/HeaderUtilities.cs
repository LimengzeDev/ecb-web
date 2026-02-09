using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Mail;
using System.Text;

namespace System.Net.Http.Headers
{
	// Token: 0x02000019 RID: 25
	internal static class HeaderUtilities
	{
		// Token: 0x0600013B RID: 315 RVA: 0x000062D8 File Offset: 0x000044D8
		internal static void SetQuality(ICollection<NameValueHeaderValue> parameters, double? value)
		{
			NameValueHeaderValue nameValueHeaderValue = NameValueHeaderValue.Find(parameters, "q");
			if (value != null)
			{
				double? num = value;
				if (num.GetValueOrDefault() >= 0.0 || num == null)
				{
					double? num2 = value;
					if (num2.GetValueOrDefault() <= 1.0 || num2 == null)
					{
						string value2 = value.Value.ToString("0.0##", NumberFormatInfo.InvariantInfo);
						if (nameValueHeaderValue != null)
						{
							nameValueHeaderValue.Value = value2;
							return;
						}
						parameters.Add(new NameValueHeaderValue("q", value2));
						return;
					}
				}
				throw new ArgumentOutOfRangeException("value");
			}
			if (nameValueHeaderValue != null)
			{
				parameters.Remove(nameValueHeaderValue);
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00006390 File Offset: 0x00004590
		internal static double? GetQuality(ICollection<NameValueHeaderValue> parameters)
		{
			NameValueHeaderValue nameValueHeaderValue = NameValueHeaderValue.Find(parameters, "q");
			if (nameValueHeaderValue != null)
			{
				double value = 0.0;
				if (double.TryParse(nameValueHeaderValue.Value, NumberStyles.AllowDecimalPoint, NumberFormatInfo.InvariantInfo, out value))
				{
					return new double?(value);
				}
				if (Logging.On)
				{
					Logging.PrintError(Logging.Http, string.Format(CultureInfo.InvariantCulture, SR.net_http_log_headers_invalid_quality, new object[]
					{
						nameValueHeaderValue.Value
					}));
				}
			}
			return null;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00006410 File Offset: 0x00004610
		internal static void CheckValidToken(string value, string parameterName)
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(SR.net_http_argument_empty_string, parameterName);
			}
			if (HttpRuleParser.GetTokenLength(value, 0) != value.Length)
			{
				throw new FormatException(string.Format(CultureInfo.InvariantCulture, SR.net_http_headers_invalid_value, new object[]
				{
					value
				}));
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00006464 File Offset: 0x00004664
		internal static void CheckValidComment(string value, string parameterName)
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(SR.net_http_argument_empty_string, parameterName);
			}
			int num = 0;
			if (HttpRuleParser.GetCommentLength(value, 0, out num) != HttpParseResult.Parsed || num != value.Length)
			{
				throw new FormatException(string.Format(CultureInfo.InvariantCulture, SR.net_http_headers_invalid_value, new object[]
				{
					value
				}));
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x000064BC File Offset: 0x000046BC
		internal static void CheckValidQuotedString(string value, string parameterName)
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(SR.net_http_argument_empty_string, parameterName);
			}
			int num = 0;
			if (HttpRuleParser.GetQuotedStringLength(value, 0, out num) != HttpParseResult.Parsed || num != value.Length)
			{
				throw new FormatException(string.Format(CultureInfo.InvariantCulture, SR.net_http_headers_invalid_value, new object[]
				{
					value
				}));
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00006514 File Offset: 0x00004714
		internal static bool AreEqualCollections<T>(ICollection<T> x, ICollection<T> y)
		{
			return HeaderUtilities.AreEqualCollections<T>(x, y, null);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00006520 File Offset: 0x00004720
		internal static bool AreEqualCollections<T>(ICollection<T> x, ICollection<T> y, IEqualityComparer<T> comparer)
		{
			if (x == null)
			{
				return y == null || y.Count == 0;
			}
			if (y == null)
			{
				return x.Count == 0;
			}
			if (x.Count != y.Count)
			{
				return false;
			}
			if (x.Count == 0)
			{
				return true;
			}
			bool[] array = new bool[x.Count];
			foreach (T x2 in x)
			{
				int num = 0;
				bool flag = false;
				foreach (T t in y)
				{
					if (!array[num] && ((comparer == null && x2.Equals(t)) || (comparer != null && comparer.Equals(x2, t))))
					{
						array[num] = true;
						flag = true;
						break;
					}
					num++;
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000662C File Offset: 0x0000482C
		internal static int GetNextNonEmptyOrWhitespaceIndex(string input, int startIndex, bool skipEmptyValues, out bool separatorFound)
		{
			separatorFound = false;
			int num = startIndex + HttpRuleParser.GetWhitespaceLength(input, startIndex);
			if (num == input.Length || input[num] != ',')
			{
				return num;
			}
			separatorFound = true;
			num++;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			if (skipEmptyValues)
			{
				while (num < input.Length && input[num] == ',')
				{
					num++;
					num += HttpRuleParser.GetWhitespaceLength(input, num);
				}
			}
			return num;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00006698 File Offset: 0x00004898
		internal static DateTimeOffset? GetDateTimeOffsetValue(string headerName, HttpHeaders store)
		{
			object parsedValues = store.GetParsedValues(headerName);
			if (parsedValues != null)
			{
				return new DateTimeOffset?((DateTimeOffset)parsedValues);
			}
			return null;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000066C8 File Offset: 0x000048C8
		internal static TimeSpan? GetTimeSpanValue(string headerName, HttpHeaders store)
		{
			object parsedValues = store.GetParsedValues(headerName);
			if (parsedValues != null)
			{
				return new TimeSpan?((TimeSpan)parsedValues);
			}
			return null;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x000066F5 File Offset: 0x000048F5
		internal static bool TryParseInt32(string value, out int result)
		{
			return int.TryParse(value, NumberStyles.None, NumberFormatInfo.InvariantInfo, out result);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00006704 File Offset: 0x00004904
		internal static bool TryParseInt64(string value, out long result)
		{
			return long.TryParse(value, NumberStyles.None, NumberFormatInfo.InvariantInfo, out result);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00006714 File Offset: 0x00004914
		internal static string DumpHeaders(params HttpHeaders[] headers)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\r\n");
			for (int i = 0; i < headers.Length; i++)
			{
				if (headers[i] != null)
				{
					foreach (KeyValuePair<string, IEnumerable<string>> keyValuePair in headers[i])
					{
						foreach (string value in keyValuePair.Value)
						{
							stringBuilder.Append("  ");
							stringBuilder.Append(keyValuePair.Key);
							stringBuilder.Append(": ");
							stringBuilder.Append(value);
							stringBuilder.Append("\r\n");
						}
					}
				}
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00006810 File Offset: 0x00004A10
		internal static bool IsValidEmailAddress(string value)
		{
			try
			{
				new MailAddress(value);
				return true;
			}
			catch (FormatException ex)
			{
				if (Logging.On)
				{
					Logging.PrintError(Logging.Http, string.Format(CultureInfo.InvariantCulture, SR.net_http_log_headers_wrong_email_format, new object[]
					{
						value,
						ex.Message
					}));
				}
			}
			return false;
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00006874 File Offset: 0x00004A74
		private static void ValidateToken(HttpHeaderValueCollection<string> collection, string value)
		{
			HeaderUtilities.CheckValidToken(value, "item");
		}

		// Token: 0x04000069 RID: 105
		private const string qualityName = "q";

		// Token: 0x0400006A RID: 106
		internal const string ConnectionClose = "close";

		// Token: 0x0400006B RID: 107
		internal const string BytesUnit = "bytes";

		// Token: 0x0400006C RID: 108
		internal static readonly TransferCodingHeaderValue TransferEncodingChunked = new TransferCodingHeaderValue("chunked");

		// Token: 0x0400006D RID: 109
		internal static readonly NameValueWithParametersHeaderValue ExpectContinue = new NameValueWithParametersHeaderValue("100-continue");

		// Token: 0x0400006E RID: 110
		internal static readonly Action<HttpHeaderValueCollection<string>, string> TokenValidator = new Action<HttpHeaderValueCollection<string>, string>(HeaderUtilities.ValidateToken);
	}
}
