using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net.Http.Formatting;
using System.Text;
using System.Web.Http;

namespace System.Net.Http.Headers
{
	// Token: 0x02000029 RID: 41
	public class CookieHeaderValue : ICloneable
	{
		// Token: 0x06000101 RID: 257 RVA: 0x00005EF4 File Offset: 0x000040F4
		public CookieHeaderValue(string name, string value)
		{
			CookieState item = new CookieState(name, value);
			this.Cookies.Add(item);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00005F1C File Offset: 0x0000411C
		public CookieHeaderValue(string name, NameValueCollection values)
		{
			CookieState item = new CookieState(name, values);
			this.Cookies.Add(item);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00005F43 File Offset: 0x00004143
		protected CookieHeaderValue()
		{
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00005F4C File Offset: 0x0000414C
		private CookieHeaderValue(CookieHeaderValue source)
		{
			if (source == null)
			{
				throw Error.ArgumentNull("source");
			}
			this.Expires = source.Expires;
			this.MaxAge = source.MaxAge;
			this.Domain = source.Domain;
			this.Path = source.Path;
			this.Secure = source.Secure;
			this.HttpOnly = source.HttpOnly;
			foreach (CookieState value in source.Cookies)
			{
				this.Cookies.Add(value.Clone<CookieState>());
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00006000 File Offset: 0x00004200
		public Collection<CookieState> Cookies
		{
			get
			{
				if (this._cookies == null)
				{
					this._cookies = new Collection<CookieState>();
				}
				return this._cookies;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000106 RID: 262 RVA: 0x0000601B File Offset: 0x0000421B
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00006023 File Offset: 0x00004223
		public DateTimeOffset? Expires { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000108 RID: 264 RVA: 0x0000602C File Offset: 0x0000422C
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00006034 File Offset: 0x00004234
		public TimeSpan? MaxAge { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600010A RID: 266 RVA: 0x0000603D File Offset: 0x0000423D
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00006045 File Offset: 0x00004245
		public string Domain { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600010C RID: 268 RVA: 0x0000604E File Offset: 0x0000424E
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00006056 File Offset: 0x00004256
		public string Path { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600010E RID: 270 RVA: 0x0000605F File Offset: 0x0000425F
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00006067 File Offset: 0x00004267
		public bool Secure { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00006070 File Offset: 0x00004270
		// (set) Token: 0x06000111 RID: 273 RVA: 0x00006078 File Offset: 0x00004278
		public bool HttpOnly { get; set; }

		// Token: 0x17000023 RID: 35
		public CookieState this[string name]
		{
			get
			{
				if (string.IsNullOrEmpty(name))
				{
					return null;
				}
				CookieState cookieState = this.Cookies.FirstOrDefault((CookieState c) => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));
				if (cookieState == null)
				{
					cookieState = new CookieState(name, string.Empty);
					this.Cookies.Add(cookieState);
				}
				return cookieState;
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00006104 File Offset: 0x00004304
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool first = true;
			foreach (CookieState cookieState in this.Cookies)
			{
				first = CookieHeaderValue.AppendSegment(stringBuilder, first, cookieState.ToString(), null);
			}
			if (this.Expires != null)
			{
				first = CookieHeaderValue.AppendSegment(stringBuilder, first, "expires", FormattingUtilities.DateToString(this.Expires.Value));
			}
			if (this.MaxAge != null)
			{
				first = CookieHeaderValue.AppendSegment(stringBuilder, first, "max-age", ((int)this.MaxAge.Value.TotalSeconds).ToString(NumberFormatInfo.InvariantInfo));
			}
			if (this.Domain != null)
			{
				first = CookieHeaderValue.AppendSegment(stringBuilder, first, "domain", this.Domain);
			}
			if (this.Path != null)
			{
				first = CookieHeaderValue.AppendSegment(stringBuilder, first, "path", this.Path);
			}
			if (this.Secure)
			{
				first = CookieHeaderValue.AppendSegment(stringBuilder, first, "secure", null);
			}
			if (this.HttpOnly)
			{
				first = CookieHeaderValue.AppendSegment(stringBuilder, first, "httponly", null);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00006240 File Offset: 0x00004440
		public object Clone()
		{
			return new CookieHeaderValue(this);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00006248 File Offset: 0x00004448
		public static bool TryParse(string input, out CookieHeaderValue parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(input))
			{
				return false;
			}
			string[] array = input.Split(CookieHeaderValue.segmentSeparator);
			CookieHeaderValue cookieHeaderValue = new CookieHeaderValue();
			foreach (string segment in array)
			{
				if (!CookieHeaderValue.ParseCookieSegment(cookieHeaderValue, segment))
				{
					return false;
				}
			}
			if (cookieHeaderValue.Cookies.Count == 0)
			{
				return false;
			}
			parsedValue = cookieHeaderValue;
			return true;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x000062B2 File Offset: 0x000044B2
		private static bool AppendSegment(StringBuilder builder, bool first, string name, string value)
		{
			if (first)
			{
				first = false;
			}
			else
			{
				builder.Append("; ");
			}
			builder.Append(name);
			if (value != null)
			{
				builder.Append("=");
				builder.Append(value);
			}
			return first;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000062E8 File Offset: 0x000044E8
		private static bool ParseCookieSegment(CookieHeaderValue instance, string segment)
		{
			if (string.IsNullOrWhiteSpace(segment))
			{
				return true;
			}
			string[] array = segment.Split(CookieHeaderValue.nameValueSeparator, 2);
			if (array.Length < 1 || string.IsNullOrWhiteSpace(array[0]))
			{
				return false;
			}
			string text = array[0].Trim();
			if (string.Equals(text, "expires", StringComparison.OrdinalIgnoreCase))
			{
				string segmentValue = CookieHeaderValue.GetSegmentValue(array, null);
				DateTimeOffset value;
				if (FormattingUtilities.TryParseDate(segmentValue, out value))
				{
					instance.Expires = new DateTimeOffset?(value);
					return true;
				}
				return false;
			}
			else if (string.Equals(text, "max-age", StringComparison.OrdinalIgnoreCase))
			{
				string segmentValue2 = CookieHeaderValue.GetSegmentValue(array, null);
				int seconds;
				if (FormattingUtilities.TryParseInt32(segmentValue2, out seconds))
				{
					instance.MaxAge = new TimeSpan?(new TimeSpan(0, 0, seconds));
					return true;
				}
				return false;
			}
			else
			{
				if (string.Equals(text, "domain", StringComparison.OrdinalIgnoreCase))
				{
					instance.Domain = CookieHeaderValue.GetSegmentValue(array, null);
					return true;
				}
				if (string.Equals(text, "path", StringComparison.OrdinalIgnoreCase))
				{
					instance.Path = CookieHeaderValue.GetSegmentValue(array, "/");
					return true;
				}
				if (string.Equals(text, "secure", StringComparison.OrdinalIgnoreCase))
				{
					string segmentValue3 = CookieHeaderValue.GetSegmentValue(array, null);
					if (!string.IsNullOrWhiteSpace(segmentValue3))
					{
						return false;
					}
					instance.Secure = true;
					return true;
				}
				else
				{
					if (!string.Equals(text, "httponly", StringComparison.OrdinalIgnoreCase))
					{
						string segmentValue4 = CookieHeaderValue.GetSegmentValue(array, null);
						bool result;
						try
						{
							FormDataCollection formDataCollection = new FormDataCollection(segmentValue4);
							NameValueCollection values = formDataCollection.ReadAsNameValueCollection();
							CookieState item = new CookieState(text, values);
							instance.Cookies.Add(item);
							result = true;
						}
						catch
						{
							result = false;
						}
						return result;
					}
					string segmentValue5 = CookieHeaderValue.GetSegmentValue(array, null);
					if (!string.IsNullOrWhiteSpace(segmentValue5))
					{
						return false;
					}
					instance.HttpOnly = true;
					return true;
				}
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00006474 File Offset: 0x00004674
		private static string GetSegmentValue(string[] nameValuePair, string defaultValue)
		{
			if (nameValuePair.Length <= 1)
			{
				return defaultValue;
			}
			return FormattingUtilities.UnquoteToken(nameValuePair[1]);
		}

		// Token: 0x04000047 RID: 71
		private const string ExpiresToken = "expires";

		// Token: 0x04000048 RID: 72
		private const string MaxAgeToken = "max-age";

		// Token: 0x04000049 RID: 73
		private const string DomainToken = "domain";

		// Token: 0x0400004A RID: 74
		private const string PathToken = "path";

		// Token: 0x0400004B RID: 75
		private const string SecureToken = "secure";

		// Token: 0x0400004C RID: 76
		private const string HttpOnlyToken = "httponly";

		// Token: 0x0400004D RID: 77
		private const string DefaultPath = "/";

		// Token: 0x0400004E RID: 78
		private static readonly char[] segmentSeparator = new char[]
		{
			';'
		};

		// Token: 0x0400004F RID: 79
		private static readonly char[] nameValueSeparator = new char[]
		{
			'='
		};

		// Token: 0x04000050 RID: 80
		private Collection<CookieState> _cookies;
	}
}
