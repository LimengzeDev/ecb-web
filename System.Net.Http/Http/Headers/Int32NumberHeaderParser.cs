using System;
using System.Globalization;

namespace System.Net.Http.Headers
{
	// Token: 0x02000022 RID: 34
	internal class Int32NumberHeaderParser : BaseHeaderParser
	{
		// Token: 0x06000220 RID: 544 RVA: 0x000095B8 File Offset: 0x000077B8
		private Int32NumberHeaderParser() : base(false)
		{
		}

		// Token: 0x06000221 RID: 545 RVA: 0x000095C4 File Offset: 0x000077C4
		public override string ToString(object value)
		{
			return ((int)value).ToString(NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x000095E4 File Offset: 0x000077E4
		protected override int GetParsedValueLength(string value, int startIndex, object storeValue, out object parsedValue)
		{
			parsedValue = null;
			int numberLength = HttpRuleParser.GetNumberLength(value, startIndex, false);
			if (numberLength == 0 || numberLength > 10)
			{
				return 0;
			}
			int num = 0;
			if (!HeaderUtilities.TryParseInt32(value.Substring(startIndex, numberLength), out num))
			{
				return 0;
			}
			parsedValue = num;
			return numberLength;
		}

		// Token: 0x040000A4 RID: 164
		internal static readonly Int32NumberHeaderParser Parser = new Int32NumberHeaderParser();
	}
}
