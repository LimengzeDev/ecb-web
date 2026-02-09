using System;

namespace System.Net.Http.Headers
{
	// Token: 0x0200000F RID: 15
	internal abstract class BaseHeaderParser : HttpHeaderParser
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x00003BC7 File Offset: 0x00001DC7
		protected BaseHeaderParser(bool supportsMultipleValues) : base(supportsMultipleValues)
		{
		}

		// Token: 0x060000A3 RID: 163
		protected abstract int GetParsedValueLength(string value, int startIndex, object storeValue, out object parsedValue);

		// Token: 0x060000A4 RID: 164 RVA: 0x00003BD0 File Offset: 0x00001DD0
		public sealed override bool TryParseValue(string value, object storeValue, ref int index, out object parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(value) || index == value.Length)
			{
				return base.SupportsMultipleValues;
			}
			bool flag = false;
			int num = HeaderUtilities.GetNextNonEmptyOrWhitespaceIndex(value, index, base.SupportsMultipleValues, out flag);
			if (flag && !base.SupportsMultipleValues)
			{
				return false;
			}
			if (num == value.Length)
			{
				if (base.SupportsMultipleValues)
				{
					index = num;
				}
				return base.SupportsMultipleValues;
			}
			object obj = null;
			int parsedValueLength = this.GetParsedValueLength(value, num, storeValue, out obj);
			if (parsedValueLength == 0)
			{
				return false;
			}
			num += parsedValueLength;
			num = HeaderUtilities.GetNextNonEmptyOrWhitespaceIndex(value, num, base.SupportsMultipleValues, out flag);
			if ((flag && !base.SupportsMultipleValues) || (!flag && num < value.Length))
			{
				return false;
			}
			index = num;
			parsedValue = obj;
			return true;
		}
	}
}
