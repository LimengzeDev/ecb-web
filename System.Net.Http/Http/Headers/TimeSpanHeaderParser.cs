using System;
using System.Globalization;

namespace System.Net.Http.Headers
{
	// Token: 0x02000032 RID: 50
	internal class TimeSpanHeaderParser : BaseHeaderParser
	{
		// Token: 0x060002D2 RID: 722 RVA: 0x0000B834 File Offset: 0x00009A34
		private TimeSpanHeaderParser() : base(false)
		{
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000B840 File Offset: 0x00009A40
		public override string ToString(object value)
		{
			return ((int)((TimeSpan)value).TotalSeconds).ToString(NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000B86C File Offset: 0x00009A6C
		protected override int GetParsedValueLength(string value, int startIndex, object storeValue, out object parsedValue)
		{
			parsedValue = null;
			int numberLength = HttpRuleParser.GetNumberLength(value, startIndex, false);
			if (numberLength == 0 || numberLength > 10)
			{
				return 0;
			}
			int seconds = 0;
			if (!HeaderUtilities.TryParseInt32(value.Substring(startIndex, numberLength), out seconds))
			{
				return 0;
			}
			parsedValue = new TimeSpan(0, 0, seconds);
			return numberLength;
		}

		// Token: 0x040000C6 RID: 198
		internal static readonly TimeSpanHeaderParser Parser = new TimeSpanHeaderParser();
	}
}
