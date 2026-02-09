using System;
using System.Globalization;

namespace System.Net.Http.Headers
{
	// Token: 0x02000023 RID: 35
	internal class Int64NumberHeaderParser : BaseHeaderParser
	{
		// Token: 0x06000224 RID: 548 RVA: 0x00009633 File Offset: 0x00007833
		private Int64NumberHeaderParser() : base(false)
		{
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000963C File Offset: 0x0000783C
		public override string ToString(object value)
		{
			return ((long)value).ToString(NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000965C File Offset: 0x0000785C
		protected override int GetParsedValueLength(string value, int startIndex, object storeValue, out object parsedValue)
		{
			parsedValue = null;
			int numberLength = HttpRuleParser.GetNumberLength(value, startIndex, false);
			if (numberLength == 0 || numberLength > 19)
			{
				return 0;
			}
			long num = 0L;
			if (!HeaderUtilities.TryParseInt64(value.Substring(startIndex, numberLength), out num))
			{
				return 0;
			}
			parsedValue = num;
			return numberLength;
		}

		// Token: 0x040000A5 RID: 165
		internal static readonly Int64NumberHeaderParser Parser = new Int64NumberHeaderParser();
	}
}
