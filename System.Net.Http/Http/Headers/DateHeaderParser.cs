using System;

namespace System.Net.Http.Headers
{
	// Token: 0x02000015 RID: 21
	internal class DateHeaderParser : HttpHeaderParser
	{
		// Token: 0x06000119 RID: 281 RVA: 0x00005C53 File Offset: 0x00003E53
		private DateHeaderParser() : base(false)
		{
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00005C5C File Offset: 0x00003E5C
		public override string ToString(object value)
		{
			return HttpRuleParser.DateToString((DateTimeOffset)value);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00005C6C File Offset: 0x00003E6C
		public override bool TryParseValue(string value, object storeValue, ref int index, out object parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(value) || index == value.Length)
			{
				return false;
			}
			string input = value;
			if (index > 0)
			{
				input = value.Substring(index);
			}
			DateTimeOffset dateTimeOffset;
			if (!HttpRuleParser.TryStringToDate(input, out dateTimeOffset))
			{
				return false;
			}
			index = value.Length;
			parsedValue = dateTimeOffset;
			return true;
		}

		// Token: 0x0400004B RID: 75
		internal static readonly DateHeaderParser Parser = new DateHeaderParser();
	}
}
