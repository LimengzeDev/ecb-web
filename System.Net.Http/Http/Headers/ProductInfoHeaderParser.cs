using System;

namespace System.Net.Http.Headers
{
	// Token: 0x0200002B RID: 43
	internal class ProductInfoHeaderParser : HttpHeaderParser
	{
		// Token: 0x06000281 RID: 641 RVA: 0x0000A5AA File Offset: 0x000087AA
		private ProductInfoHeaderParser(bool supportsMultipleValues) : base(supportsMultipleValues, " ")
		{
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000A5B8 File Offset: 0x000087B8
		public override bool TryParseValue(string value, object storeValue, ref int index, out object parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(value) || index == value.Length)
			{
				return false;
			}
			int num = index + HttpRuleParser.GetWhitespaceLength(value, index);
			if (num == value.Length)
			{
				return false;
			}
			ProductInfoHeaderValue productInfoHeaderValue = null;
			int productInfoLength = ProductInfoHeaderValue.GetProductInfoLength(value, num, out productInfoHeaderValue);
			if (productInfoLength == 0)
			{
				return false;
			}
			num += productInfoLength;
			if (num < value.Length)
			{
				char c = value[num - 1];
				if (c != ' ' && c != '\t')
				{
					return false;
				}
			}
			index = num;
			parsedValue = productInfoHeaderValue;
			return true;
		}

		// Token: 0x040000B7 RID: 183
		private const string separator = " ";

		// Token: 0x040000B8 RID: 184
		internal static readonly ProductInfoHeaderParser SingleValueParser = new ProductInfoHeaderParser(false);

		// Token: 0x040000B9 RID: 185
		internal static readonly ProductInfoHeaderParser MultipleValueParser = new ProductInfoHeaderParser(true);
	}
}
