using System;
using System.Collections;

namespace System.Net.Http.Headers
{
	// Token: 0x02000017 RID: 23
	internal sealed class GenericHeaderParser : BaseHeaderParser
	{
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00005F57 File Offset: 0x00004157
		public override IEqualityComparer Comparer
		{
			get
			{
				return this.comparer;
			}
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00005F5F File Offset: 0x0000415F
		private GenericHeaderParser(bool supportsMultipleValues, GenericHeaderParser.GetParsedValueLengthDelegate getParsedValueLength) : this(supportsMultipleValues, getParsedValueLength, null)
		{
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00005F6A File Offset: 0x0000416A
		private GenericHeaderParser(bool supportsMultipleValues, GenericHeaderParser.GetParsedValueLengthDelegate getParsedValueLength, IEqualityComparer comparer) : base(supportsMultipleValues)
		{
			this.getParsedValueLength = getParsedValueLength;
			this.comparer = comparer;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00005F81 File Offset: 0x00004181
		protected override int GetParsedValueLength(string value, int startIndex, object storeValue, out object parsedValue)
		{
			return this.getParsedValueLength(value, startIndex, out parsedValue);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00005F94 File Offset: 0x00004194
		private static int ParseNameValue(string value, int startIndex, out object parsedValue)
		{
			NameValueHeaderValue nameValueHeaderValue = null;
			int nameValueLength = NameValueHeaderValue.GetNameValueLength(value, startIndex, out nameValueHeaderValue);
			parsedValue = nameValueHeaderValue;
			return nameValueLength;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00005FB4 File Offset: 0x000041B4
		private static int ParseProduct(string value, int startIndex, out object parsedValue)
		{
			ProductHeaderValue productHeaderValue = null;
			int productLength = ProductHeaderValue.GetProductLength(value, startIndex, out productHeaderValue);
			parsedValue = productHeaderValue;
			return productLength;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00005FD4 File Offset: 0x000041D4
		private static int ParseSingleEntityTag(string value, int startIndex, out object parsedValue)
		{
			EntityTagHeaderValue entityTagHeaderValue = null;
			parsedValue = null;
			int entityTagLength = EntityTagHeaderValue.GetEntityTagLength(value, startIndex, out entityTagHeaderValue);
			if (entityTagHeaderValue == EntityTagHeaderValue.Any)
			{
				return 0;
			}
			parsedValue = entityTagHeaderValue;
			return entityTagLength;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00006000 File Offset: 0x00004200
		private static int ParseMultipleEntityTags(string value, int startIndex, out object parsedValue)
		{
			EntityTagHeaderValue entityTagHeaderValue = null;
			int entityTagLength = EntityTagHeaderValue.GetEntityTagLength(value, startIndex, out entityTagHeaderValue);
			parsedValue = entityTagHeaderValue;
			return entityTagLength;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00006020 File Offset: 0x00004220
		private static int ParseMailAddress(string value, int startIndex, out object parsedValue)
		{
			parsedValue = null;
			if (HttpRuleParser.ContainsInvalidNewLine(value, startIndex))
			{
				return 0;
			}
			string text = value.Substring(startIndex);
			if (!HeaderUtilities.IsValidEmailAddress(text))
			{
				return 0;
			}
			parsedValue = text;
			return text.Length;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00006058 File Offset: 0x00004258
		private static int ParseHost(string value, int startIndex, out object parsedValue)
		{
			string text = null;
			int hostLength = HttpRuleParser.GetHostLength(value, startIndex, false, out text);
			parsedValue = text;
			return hostLength;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00006078 File Offset: 0x00004278
		private static int ParseTokenList(string value, int startIndex, out object parsedValue)
		{
			int tokenLength = HttpRuleParser.GetTokenLength(value, startIndex);
			parsedValue = value.Substring(startIndex, tokenLength);
			return tokenLength;
		}

		// Token: 0x0400004F RID: 79
		internal static readonly HttpHeaderParser HostParser = new GenericHeaderParser(false, new GenericHeaderParser.GetParsedValueLengthDelegate(GenericHeaderParser.ParseHost), StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000050 RID: 80
		internal static readonly HttpHeaderParser TokenListParser = new GenericHeaderParser(true, new GenericHeaderParser.GetParsedValueLengthDelegate(GenericHeaderParser.ParseTokenList), StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000051 RID: 81
		internal static readonly HttpHeaderParser SingleValueNameValueWithParametersParser = new GenericHeaderParser(false, new GenericHeaderParser.GetParsedValueLengthDelegate(NameValueWithParametersHeaderValue.GetNameValueWithParametersLength));

		// Token: 0x04000052 RID: 82
		internal static readonly HttpHeaderParser MultipleValueNameValueWithParametersParser = new GenericHeaderParser(true, new GenericHeaderParser.GetParsedValueLengthDelegate(NameValueWithParametersHeaderValue.GetNameValueWithParametersLength));

		// Token: 0x04000053 RID: 83
		internal static readonly HttpHeaderParser SingleValueNameValueParser = new GenericHeaderParser(false, new GenericHeaderParser.GetParsedValueLengthDelegate(GenericHeaderParser.ParseNameValue));

		// Token: 0x04000054 RID: 84
		internal static readonly HttpHeaderParser MultipleValueNameValueParser = new GenericHeaderParser(true, new GenericHeaderParser.GetParsedValueLengthDelegate(GenericHeaderParser.ParseNameValue));

		// Token: 0x04000055 RID: 85
		internal static readonly HttpHeaderParser MailAddressParser = new GenericHeaderParser(false, new GenericHeaderParser.GetParsedValueLengthDelegate(GenericHeaderParser.ParseMailAddress));

		// Token: 0x04000056 RID: 86
		internal static readonly HttpHeaderParser SingleValueProductParser = new GenericHeaderParser(false, new GenericHeaderParser.GetParsedValueLengthDelegate(GenericHeaderParser.ParseProduct));

		// Token: 0x04000057 RID: 87
		internal static readonly HttpHeaderParser MultipleValueProductParser = new GenericHeaderParser(true, new GenericHeaderParser.GetParsedValueLengthDelegate(GenericHeaderParser.ParseProduct));

		// Token: 0x04000058 RID: 88
		internal static readonly HttpHeaderParser RangeConditionParser = new GenericHeaderParser(false, new GenericHeaderParser.GetParsedValueLengthDelegate(RangeConditionHeaderValue.GetRangeConditionLength));

		// Token: 0x04000059 RID: 89
		internal static readonly HttpHeaderParser SingleValueAuthenticationParser = new GenericHeaderParser(false, new GenericHeaderParser.GetParsedValueLengthDelegate(AuthenticationHeaderValue.GetAuthenticationLength));

		// Token: 0x0400005A RID: 90
		internal static readonly HttpHeaderParser MultipleValueAuthenticationParser = new GenericHeaderParser(true, new GenericHeaderParser.GetParsedValueLengthDelegate(AuthenticationHeaderValue.GetAuthenticationLength));

		// Token: 0x0400005B RID: 91
		internal static readonly HttpHeaderParser RangeParser = new GenericHeaderParser(false, new GenericHeaderParser.GetParsedValueLengthDelegate(RangeHeaderValue.GetRangeLength));

		// Token: 0x0400005C RID: 92
		internal static readonly HttpHeaderParser RetryConditionParser = new GenericHeaderParser(false, new GenericHeaderParser.GetParsedValueLengthDelegate(RetryConditionHeaderValue.GetRetryConditionLength));

		// Token: 0x0400005D RID: 93
		internal static readonly HttpHeaderParser ContentRangeParser = new GenericHeaderParser(false, new GenericHeaderParser.GetParsedValueLengthDelegate(ContentRangeHeaderValue.GetContentRangeLength));

		// Token: 0x0400005E RID: 94
		internal static readonly HttpHeaderParser ContentDispositionParser = new GenericHeaderParser(false, new GenericHeaderParser.GetParsedValueLengthDelegate(ContentDispositionHeaderValue.GetDispositionTypeLength));

		// Token: 0x0400005F RID: 95
		internal static readonly HttpHeaderParser SingleValueStringWithQualityParser = new GenericHeaderParser(false, new GenericHeaderParser.GetParsedValueLengthDelegate(StringWithQualityHeaderValue.GetStringWithQualityLength));

		// Token: 0x04000060 RID: 96
		internal static readonly HttpHeaderParser MultipleValueStringWithQualityParser = new GenericHeaderParser(true, new GenericHeaderParser.GetParsedValueLengthDelegate(StringWithQualityHeaderValue.GetStringWithQualityLength));

		// Token: 0x04000061 RID: 97
		internal static readonly HttpHeaderParser SingleValueEntityTagParser = new GenericHeaderParser(false, new GenericHeaderParser.GetParsedValueLengthDelegate(GenericHeaderParser.ParseSingleEntityTag));

		// Token: 0x04000062 RID: 98
		internal static readonly HttpHeaderParser MultipleValueEntityTagParser = new GenericHeaderParser(true, new GenericHeaderParser.GetParsedValueLengthDelegate(GenericHeaderParser.ParseMultipleEntityTags));

		// Token: 0x04000063 RID: 99
		internal static readonly HttpHeaderParser SingleValueViaParser = new GenericHeaderParser(false, new GenericHeaderParser.GetParsedValueLengthDelegate(ViaHeaderValue.GetViaLength));

		// Token: 0x04000064 RID: 100
		internal static readonly HttpHeaderParser MultipleValueViaParser = new GenericHeaderParser(true, new GenericHeaderParser.GetParsedValueLengthDelegate(ViaHeaderValue.GetViaLength));

		// Token: 0x04000065 RID: 101
		internal static readonly HttpHeaderParser SingleValueWarningParser = new GenericHeaderParser(false, new GenericHeaderParser.GetParsedValueLengthDelegate(WarningHeaderValue.GetWarningLength));

		// Token: 0x04000066 RID: 102
		internal static readonly HttpHeaderParser MultipleValueWarningParser = new GenericHeaderParser(true, new GenericHeaderParser.GetParsedValueLengthDelegate(WarningHeaderValue.GetWarningLength));

		// Token: 0x04000067 RID: 103
		private GenericHeaderParser.GetParsedValueLengthDelegate getParsedValueLength;

		// Token: 0x04000068 RID: 104
		private IEqualityComparer comparer;

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x06000138 RID: 312
		private delegate int GetParsedValueLengthDelegate(string value, int startIndex, out object parsedValue);
	}
}
