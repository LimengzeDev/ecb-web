using System;
using System.Globalization;

namespace System.Net.Http.Headers
{
	// Token: 0x02000010 RID: 16
	internal class ByteArrayHeaderParser : HttpHeaderParser
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x00003C7D File Offset: 0x00001E7D
		private ByteArrayHeaderParser() : base(false)
		{
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00003C86 File Offset: 0x00001E86
		public override string ToString(object value)
		{
			return Convert.ToBase64String((byte[])value);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00003C94 File Offset: 0x00001E94
		public override bool TryParseValue(string value, object storeValue, ref int index, out object parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(value) || index == value.Length)
			{
				return false;
			}
			string text = value;
			if (index > 0)
			{
				text = value.Substring(index);
			}
			try
			{
				parsedValue = Convert.FromBase64String(text);
				index = value.Length;
				return true;
			}
			catch (FormatException ex)
			{
				if (Logging.On)
				{
					Logging.PrintError(Logging.Http, string.Format(CultureInfo.InvariantCulture, SR.net_http_parser_invalid_base64_string, new object[]
					{
						text,
						ex.Message
					}));
				}
			}
			return false;
		}

		// Token: 0x0400001E RID: 30
		internal static readonly ByteArrayHeaderParser Parser = new ByteArrayHeaderParser();
	}
}
