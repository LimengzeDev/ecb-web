using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace System.Net.Http.Headers
{
	// Token: 0x02000012 RID: 18
	public class CacheControlHeaderValue : ICloneable
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00003D74 File Offset: 0x00001F74
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00003D7C File Offset: 0x00001F7C
		public bool NoCache
		{
			get
			{
				return this.noCache;
			}
			set
			{
				this.noCache = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00003D85 File Offset: 0x00001F85
		public ICollection<string> NoCacheHeaders
		{
			get
			{
				if (this.noCacheHeaders == null)
				{
					this.noCacheHeaders = new ObjectCollection<string>(CacheControlHeaderValue.checkIsValidToken);
				}
				return this.noCacheHeaders;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00003DA5 File Offset: 0x00001FA5
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00003DAD File Offset: 0x00001FAD
		public bool NoStore
		{
			get
			{
				return this.noStore;
			}
			set
			{
				this.noStore = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00003DB6 File Offset: 0x00001FB6
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00003DBE File Offset: 0x00001FBE
		public TimeSpan? MaxAge
		{
			get
			{
				return this.maxAge;
			}
			set
			{
				this.maxAge = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00003DC7 File Offset: 0x00001FC7
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x00003DCF File Offset: 0x00001FCF
		public TimeSpan? SharedMaxAge
		{
			get
			{
				return this.sharedMaxAge;
			}
			set
			{
				this.sharedMaxAge = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00003DD8 File Offset: 0x00001FD8
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00003DE0 File Offset: 0x00001FE0
		public bool MaxStale
		{
			get
			{
				return this.maxStale;
			}
			set
			{
				this.maxStale = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00003DE9 File Offset: 0x00001FE9
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00003DF1 File Offset: 0x00001FF1
		public TimeSpan? MaxStaleLimit
		{
			get
			{
				return this.maxStaleLimit;
			}
			set
			{
				this.maxStaleLimit = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00003DFA File Offset: 0x00001FFA
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00003E02 File Offset: 0x00002002
		public TimeSpan? MinFresh
		{
			get
			{
				return this.minFresh;
			}
			set
			{
				this.minFresh = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00003E0B File Offset: 0x0000200B
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00003E13 File Offset: 0x00002013
		public bool NoTransform
		{
			get
			{
				return this.noTransform;
			}
			set
			{
				this.noTransform = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00003E1C File Offset: 0x0000201C
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00003E24 File Offset: 0x00002024
		public bool OnlyIfCached
		{
			get
			{
				return this.onlyIfCached;
			}
			set
			{
				this.onlyIfCached = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00003E2D File Offset: 0x0000202D
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00003E35 File Offset: 0x00002035
		public bool Public
		{
			get
			{
				return this.publicField;
			}
			set
			{
				this.publicField = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00003E3E File Offset: 0x0000203E
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00003E46 File Offset: 0x00002046
		public bool Private
		{
			get
			{
				return this.privateField;
			}
			set
			{
				this.privateField = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00003E4F File Offset: 0x0000204F
		public ICollection<string> PrivateHeaders
		{
			get
			{
				if (this.privateHeaders == null)
				{
					this.privateHeaders = new ObjectCollection<string>(CacheControlHeaderValue.checkIsValidToken);
				}
				return this.privateHeaders;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00003E6F File Offset: 0x0000206F
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00003E77 File Offset: 0x00002077
		public bool MustRevalidate
		{
			get
			{
				return this.mustRevalidate;
			}
			set
			{
				this.mustRevalidate = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00003E80 File Offset: 0x00002080
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00003E88 File Offset: 0x00002088
		public bool ProxyRevalidate
		{
			get
			{
				return this.proxyRevalidate;
			}
			set
			{
				this.proxyRevalidate = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00003E91 File Offset: 0x00002091
		public ICollection<NameValueHeaderValue> Extensions
		{
			get
			{
				if (this.extensions == null)
				{
					this.extensions = new ObjectCollection<NameValueHeaderValue>();
				}
				return this.extensions;
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00003EAC File Offset: 0x000020AC
		public CacheControlHeaderValue()
		{
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00003EB4 File Offset: 0x000020B4
		private CacheControlHeaderValue(CacheControlHeaderValue source)
		{
			this.noCache = source.noCache;
			this.noStore = source.noStore;
			this.maxAge = source.maxAge;
			this.sharedMaxAge = source.sharedMaxAge;
			this.maxStale = source.maxStale;
			this.maxStaleLimit = source.maxStaleLimit;
			this.minFresh = source.minFresh;
			this.noTransform = source.noTransform;
			this.onlyIfCached = source.onlyIfCached;
			this.publicField = source.publicField;
			this.privateField = source.privateField;
			this.mustRevalidate = source.mustRevalidate;
			this.proxyRevalidate = source.proxyRevalidate;
			if (source.noCacheHeaders != null)
			{
				foreach (string item in source.noCacheHeaders)
				{
					this.NoCacheHeaders.Add(item);
				}
			}
			if (source.privateHeaders != null)
			{
				foreach (string item2 in source.privateHeaders)
				{
					this.PrivateHeaders.Add(item2);
				}
			}
			if (source.extensions != null)
			{
				foreach (NameValueHeaderValue nameValueHeaderValue in source.extensions)
				{
					this.Extensions.Add((NameValueHeaderValue)((ICloneable)nameValueHeaderValue).Clone());
				}
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00004058 File Offset: 0x00002258
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			CacheControlHeaderValue.AppendValueIfRequired(stringBuilder, this.noStore, "no-store");
			CacheControlHeaderValue.AppendValueIfRequired(stringBuilder, this.noTransform, "no-transform");
			CacheControlHeaderValue.AppendValueIfRequired(stringBuilder, this.onlyIfCached, "only-if-cached");
			CacheControlHeaderValue.AppendValueIfRequired(stringBuilder, this.publicField, "public");
			CacheControlHeaderValue.AppendValueIfRequired(stringBuilder, this.mustRevalidate, "must-revalidate");
			CacheControlHeaderValue.AppendValueIfRequired(stringBuilder, this.proxyRevalidate, "proxy-revalidate");
			if (this.noCache)
			{
				CacheControlHeaderValue.AppendValueWithSeparatorIfRequired(stringBuilder, "no-cache");
				if (this.noCacheHeaders != null && this.noCacheHeaders.Count > 0)
				{
					stringBuilder.Append("=\"");
					CacheControlHeaderValue.AppendValues(stringBuilder, this.noCacheHeaders);
					stringBuilder.Append('"');
				}
			}
			if (this.maxAge != null)
			{
				CacheControlHeaderValue.AppendValueWithSeparatorIfRequired(stringBuilder, "max-age");
				stringBuilder.Append('=');
				stringBuilder.Append(((int)this.maxAge.Value.TotalSeconds).ToString(NumberFormatInfo.InvariantInfo));
			}
			if (this.sharedMaxAge != null)
			{
				CacheControlHeaderValue.AppendValueWithSeparatorIfRequired(stringBuilder, "s-maxage");
				stringBuilder.Append('=');
				stringBuilder.Append(((int)this.sharedMaxAge.Value.TotalSeconds).ToString(NumberFormatInfo.InvariantInfo));
			}
			if (this.maxStale)
			{
				CacheControlHeaderValue.AppendValueWithSeparatorIfRequired(stringBuilder, "max-stale");
				if (this.maxStaleLimit != null)
				{
					stringBuilder.Append('=');
					stringBuilder.Append(((int)this.maxStaleLimit.Value.TotalSeconds).ToString(NumberFormatInfo.InvariantInfo));
				}
			}
			if (this.minFresh != null)
			{
				CacheControlHeaderValue.AppendValueWithSeparatorIfRequired(stringBuilder, "min-fresh");
				stringBuilder.Append('=');
				stringBuilder.Append(((int)this.minFresh.Value.TotalSeconds).ToString(NumberFormatInfo.InvariantInfo));
			}
			if (this.privateField)
			{
				CacheControlHeaderValue.AppendValueWithSeparatorIfRequired(stringBuilder, "private");
				if (this.privateHeaders != null && this.privateHeaders.Count > 0)
				{
					stringBuilder.Append("=\"");
					CacheControlHeaderValue.AppendValues(stringBuilder, this.privateHeaders);
					stringBuilder.Append('"');
				}
			}
			NameValueHeaderValue.ToString(this.extensions, ',', false, stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000042AC File Offset: 0x000024AC
		public override bool Equals(object obj)
		{
			CacheControlHeaderValue cacheControlHeaderValue = obj as CacheControlHeaderValue;
			return cacheControlHeaderValue != null && (this.noCache == cacheControlHeaderValue.noCache && this.noStore == cacheControlHeaderValue.noStore) && !(this.maxAge != cacheControlHeaderValue.maxAge) && (!(this.sharedMaxAge != cacheControlHeaderValue.sharedMaxAge) && this.maxStale == cacheControlHeaderValue.maxStale) && !(this.maxStaleLimit != cacheControlHeaderValue.maxStaleLimit) && !(this.minFresh != cacheControlHeaderValue.minFresh) && this.noTransform == cacheControlHeaderValue.noTransform && this.onlyIfCached == cacheControlHeaderValue.onlyIfCached && this.publicField == cacheControlHeaderValue.publicField && this.privateField == cacheControlHeaderValue.privateField && this.mustRevalidate == cacheControlHeaderValue.mustRevalidate && this.proxyRevalidate == cacheControlHeaderValue.proxyRevalidate && HeaderUtilities.AreEqualCollections<string>(this.noCacheHeaders, cacheControlHeaderValue.noCacheHeaders, StringComparer.OrdinalIgnoreCase) && HeaderUtilities.AreEqualCollections<string>(this.privateHeaders, cacheControlHeaderValue.privateHeaders, StringComparer.OrdinalIgnoreCase) && HeaderUtilities.AreEqualCollections<NameValueHeaderValue>(this.extensions, cacheControlHeaderValue.extensions);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000044B0 File Offset: 0x000026B0
		public override int GetHashCode()
		{
			int num = this.noCache.GetHashCode() ^ this.noStore.GetHashCode() << 1 ^ this.maxStale.GetHashCode() << 2 ^ this.noTransform.GetHashCode() << 3 ^ this.onlyIfCached.GetHashCode() << 4 ^ this.publicField.GetHashCode() << 5 ^ this.privateField.GetHashCode() << 6 ^ this.mustRevalidate.GetHashCode() << 7 ^ this.proxyRevalidate.GetHashCode() << 8;
			num = (num ^ ((this.maxAge != null) ? (this.maxAge.Value.GetHashCode() ^ 1) : 0) ^ ((this.sharedMaxAge != null) ? (this.sharedMaxAge.Value.GetHashCode() ^ 2) : 0) ^ ((this.maxStaleLimit != null) ? (this.maxStaleLimit.Value.GetHashCode() ^ 4) : 0) ^ ((this.minFresh != null) ? (this.minFresh.Value.GetHashCode() ^ 8) : 0));
			if (this.noCacheHeaders != null && this.noCacheHeaders.Count > 0)
			{
				foreach (string text in this.noCacheHeaders)
				{
					num ^= text.ToLowerInvariant().GetHashCode();
				}
			}
			if (this.privateHeaders != null && this.privateHeaders.Count > 0)
			{
				foreach (string text2 in this.privateHeaders)
				{
					num ^= text2.ToLowerInvariant().GetHashCode();
				}
			}
			if (this.extensions != null && this.extensions.Count > 0)
			{
				foreach (NameValueHeaderValue nameValueHeaderValue in this.extensions)
				{
					num ^= nameValueHeaderValue.GetHashCode();
				}
			}
			return num;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000470C File Offset: 0x0000290C
		public static CacheControlHeaderValue Parse(string input)
		{
			int num = 0;
			return (CacheControlHeaderValue)CacheControlHeaderParser.Parser.ParseValue(input, null, ref num);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00004730 File Offset: 0x00002930
		public static bool TryParse(string input, out CacheControlHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (CacheControlHeaderParser.Parser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (CacheControlHeaderValue)obj;
				return true;
			}
			return false;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00004760 File Offset: 0x00002960
		internal static int GetCacheControlLength(string input, int startIndex, CacheControlHeaderValue storeValue, out CacheControlHeaderValue parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(input) || startIndex >= input.Length)
			{
				return 0;
			}
			int i = startIndex;
			object obj = null;
			List<NameValueHeaderValue> list = new List<NameValueHeaderValue>();
			while (i < input.Length)
			{
				if (!CacheControlHeaderValue.nameValueListParser.TryParseValue(input, null, ref i, out obj))
				{
					return 0;
				}
				list.Add(obj as NameValueHeaderValue);
			}
			CacheControlHeaderValue cacheControlHeaderValue = storeValue;
			if (cacheControlHeaderValue == null)
			{
				cacheControlHeaderValue = new CacheControlHeaderValue();
			}
			if (!CacheControlHeaderValue.TrySetCacheControlValues(cacheControlHeaderValue, list))
			{
				return 0;
			}
			if (storeValue == null)
			{
				parsedValue = cacheControlHeaderValue;
			}
			return input.Length - startIndex;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000047DC File Offset: 0x000029DC
		private static bool TrySetCacheControlValues(CacheControlHeaderValue cc, List<NameValueHeaderValue> nameValueList)
		{
			foreach (NameValueHeaderValue nameValueHeaderValue in nameValueList)
			{
				bool flag = true;
				string text = nameValueHeaderValue.Name.ToLowerInvariant();
				string key;
				if ((key = text) == null)
				{
					goto IL_20E;
				}
				if (<PrivateImplementationDetails>{C0B29235-E7B6-44DD-8DDB-FA00FEF3B379}.$$method0x60000cd-1 == null)
				{
					<PrivateImplementationDetails>{C0B29235-E7B6-44DD-8DDB-FA00FEF3B379}.$$method0x60000cd-1 = new Dictionary<string, int>(12)
					{
						{
							"no-cache",
							0
						},
						{
							"no-store",
							1
						},
						{
							"max-age",
							2
						},
						{
							"max-stale",
							3
						},
						{
							"min-fresh",
							4
						},
						{
							"no-transform",
							5
						},
						{
							"only-if-cached",
							6
						},
						{
							"public",
							7
						},
						{
							"private",
							8
						},
						{
							"must-revalidate",
							9
						},
						{
							"proxy-revalidate",
							10
						},
						{
							"s-maxage",
							11
						}
					};
				}
				int num;
				if (!<PrivateImplementationDetails>{C0B29235-E7B6-44DD-8DDB-FA00FEF3B379}.$$method0x60000cd-1.TryGetValue(key, out num))
				{
					goto IL_20E;
				}
				switch (num)
				{
				case 0:
					flag = CacheControlHeaderValue.TrySetOptionalTokenList(nameValueHeaderValue, ref cc.noCache, ref cc.noCacheHeaders);
					break;
				case 1:
					flag = CacheControlHeaderValue.TrySetTokenOnlyValue(nameValueHeaderValue, ref cc.noStore);
					break;
				case 2:
					flag = CacheControlHeaderValue.TrySetTimeSpan(nameValueHeaderValue, ref cc.maxAge);
					break;
				case 3:
					flag = (nameValueHeaderValue.Value == null || CacheControlHeaderValue.TrySetTimeSpan(nameValueHeaderValue, ref cc.maxStaleLimit));
					if (flag)
					{
						cc.maxStale = true;
					}
					break;
				case 4:
					flag = CacheControlHeaderValue.TrySetTimeSpan(nameValueHeaderValue, ref cc.minFresh);
					break;
				case 5:
					flag = CacheControlHeaderValue.TrySetTokenOnlyValue(nameValueHeaderValue, ref cc.noTransform);
					break;
				case 6:
					flag = CacheControlHeaderValue.TrySetTokenOnlyValue(nameValueHeaderValue, ref cc.onlyIfCached);
					break;
				case 7:
					flag = CacheControlHeaderValue.TrySetTokenOnlyValue(nameValueHeaderValue, ref cc.publicField);
					break;
				case 8:
					flag = CacheControlHeaderValue.TrySetOptionalTokenList(nameValueHeaderValue, ref cc.privateField, ref cc.privateHeaders);
					break;
				case 9:
					flag = CacheControlHeaderValue.TrySetTokenOnlyValue(nameValueHeaderValue, ref cc.mustRevalidate);
					break;
				case 10:
					flag = CacheControlHeaderValue.TrySetTokenOnlyValue(nameValueHeaderValue, ref cc.proxyRevalidate);
					break;
				case 11:
					flag = CacheControlHeaderValue.TrySetTimeSpan(nameValueHeaderValue, ref cc.sharedMaxAge);
					break;
				default:
					goto IL_20E;
				}
				IL_21A:
				if (!flag)
				{
					return false;
				}
				continue;
				IL_20E:
				cc.Extensions.Add(nameValueHeaderValue);
				goto IL_21A;
			}
			return true;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00004A48 File Offset: 0x00002C48
		private static bool TrySetTokenOnlyValue(NameValueHeaderValue nameValue, ref bool boolField)
		{
			if (nameValue.Value != null)
			{
				return false;
			}
			boolField = true;
			return true;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00004A58 File Offset: 0x00002C58
		private static bool TrySetOptionalTokenList(NameValueHeaderValue nameValue, ref bool boolField, ref ICollection<string> destination)
		{
			if (nameValue.Value == null)
			{
				boolField = true;
				return true;
			}
			string value = nameValue.Value;
			if (value.Length < 3 || value[0] != '"' || value[value.Length - 1] != '"')
			{
				return false;
			}
			int i = 1;
			int num = value.Length - 1;
			bool flag = false;
			int num2 = (destination == null) ? 0 : destination.Count;
			while (i < num)
			{
				i = HeaderUtilities.GetNextNonEmptyOrWhitespaceIndex(value, i, true, out flag);
				if (i == num)
				{
					break;
				}
				int tokenLength = HttpRuleParser.GetTokenLength(value, i);
				if (tokenLength == 0)
				{
					return false;
				}
				if (destination == null)
				{
					destination = new ObjectCollection<string>(CacheControlHeaderValue.checkIsValidToken);
				}
				destination.Add(value.Substring(i, tokenLength));
				i += tokenLength;
			}
			if (destination != null && destination.Count > num2)
			{
				boolField = true;
				return true;
			}
			return false;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00004B1C File Offset: 0x00002D1C
		private static bool TrySetTimeSpan(NameValueHeaderValue nameValue, ref TimeSpan? timeSpan)
		{
			if (nameValue.Value == null)
			{
				return false;
			}
			int seconds;
			if (!HeaderUtilities.TryParseInt32(nameValue.Value, out seconds))
			{
				return false;
			}
			timeSpan = new TimeSpan?(new TimeSpan(0, 0, seconds));
			return true;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00004B58 File Offset: 0x00002D58
		private static void AppendValueIfRequired(StringBuilder sb, bool appendValue, string value)
		{
			if (appendValue)
			{
				CacheControlHeaderValue.AppendValueWithSeparatorIfRequired(sb, value);
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00004B64 File Offset: 0x00002D64
		private static void AppendValueWithSeparatorIfRequired(StringBuilder sb, string value)
		{
			if (sb.Length > 0)
			{
				sb.Append(", ");
			}
			sb.Append(value);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00004B84 File Offset: 0x00002D84
		private static void AppendValues(StringBuilder sb, IEnumerable<string> values)
		{
			bool flag = true;
			foreach (string value in values)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					sb.Append(", ");
				}
				sb.Append(value);
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00004BE4 File Offset: 0x00002DE4
		private static void CheckIsValidToken(string item)
		{
			HeaderUtilities.CheckValidToken(item, "item");
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00004BF1 File Offset: 0x00002DF1
		object ICloneable.Clone()
		{
			return new CacheControlHeaderValue(this);
		}

		// Token: 0x04000020 RID: 32
		private const string maxAgeString = "max-age";

		// Token: 0x04000021 RID: 33
		private const string maxStaleString = "max-stale";

		// Token: 0x04000022 RID: 34
		private const string minFreshString = "min-fresh";

		// Token: 0x04000023 RID: 35
		private const string mustRevalidateString = "must-revalidate";

		// Token: 0x04000024 RID: 36
		private const string noCacheString = "no-cache";

		// Token: 0x04000025 RID: 37
		private const string noStoreString = "no-store";

		// Token: 0x04000026 RID: 38
		private const string noTransformString = "no-transform";

		// Token: 0x04000027 RID: 39
		private const string onlyIfCachedString = "only-if-cached";

		// Token: 0x04000028 RID: 40
		private const string privateString = "private";

		// Token: 0x04000029 RID: 41
		private const string proxyRevalidateString = "proxy-revalidate";

		// Token: 0x0400002A RID: 42
		private const string publicString = "public";

		// Token: 0x0400002B RID: 43
		private const string sharedMaxAgeString = "s-maxage";

		// Token: 0x0400002C RID: 44
		private static readonly HttpHeaderParser nameValueListParser = GenericHeaderParser.MultipleValueNameValueParser;

		// Token: 0x0400002D RID: 45
		private static readonly Action<string> checkIsValidToken = new Action<string>(CacheControlHeaderValue.CheckIsValidToken);

		// Token: 0x0400002E RID: 46
		private bool noCache;

		// Token: 0x0400002F RID: 47
		private ICollection<string> noCacheHeaders;

		// Token: 0x04000030 RID: 48
		private bool noStore;

		// Token: 0x04000031 RID: 49
		private TimeSpan? maxAge;

		// Token: 0x04000032 RID: 50
		private TimeSpan? sharedMaxAge;

		// Token: 0x04000033 RID: 51
		private bool maxStale;

		// Token: 0x04000034 RID: 52
		private TimeSpan? maxStaleLimit;

		// Token: 0x04000035 RID: 53
		private TimeSpan? minFresh;

		// Token: 0x04000036 RID: 54
		private bool noTransform;

		// Token: 0x04000037 RID: 55
		private bool onlyIfCached;

		// Token: 0x04000038 RID: 56
		private bool publicField;

		// Token: 0x04000039 RID: 57
		private bool privateField;

		// Token: 0x0400003A RID: 58
		private ICollection<string> privateHeaders;

		// Token: 0x0400003B RID: 59
		private bool mustRevalidate;

		// Token: 0x0400003C RID: 60
		private bool proxyRevalidate;

		// Token: 0x0400003D RID: 61
		private ICollection<NameValueHeaderValue> extensions;
	}
}
