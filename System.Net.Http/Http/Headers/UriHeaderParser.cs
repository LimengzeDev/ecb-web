using System;
using System.Text;

namespace System.Net.Http.Headers
{
	// Token: 0x02000036 RID: 54
	internal class UriHeaderParser : HttpHeaderParser
	{
		// Token: 0x060002F0 RID: 752 RVA: 0x0000BC4F File Offset: 0x00009E4F
		private UriHeaderParser(UriKind uriKind) : base(false)
		{
			this.uriKind = uriKind;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000BC60 File Offset: 0x00009E60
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
			Uri uri;
			if (!Uri.TryCreate(text, this.uriKind, out uri))
			{
				text = UriHeaderParser.DecodeUtf8FromString(text);
				if (!Uri.TryCreate(text, this.uriKind, out uri))
				{
					return false;
				}
			}
			index = value.Length;
			parsedValue = uri;
			return true;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000BCCC File Offset: 0x00009ECC
		internal static string DecodeUtf8FromString(string input)
		{
			if (string.IsNullOrWhiteSpace(input))
			{
				return input;
			}
			bool flag = false;
			for (int i = 0; i < input.Length; i++)
			{
				if (input[i] > 'ÿ')
				{
					return input;
				}
				if (input[i] > '\u007f')
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				byte[] array = new byte[input.Length];
				for (int j = 0; j < input.Length; j++)
				{
					if (input[j] > 'ÿ')
					{
						return input;
					}
					array[j] = (byte)input[j];
				}
				try
				{
					Encoding encoding = Encoding.GetEncoding("utf-8", EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
					return encoding.GetString(array);
				}
				catch (ArgumentException)
				{
				}
				return input;
			}
			return input;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000BD8C File Offset: 0x00009F8C
		public override string ToString(object value)
		{
			Uri uri = (Uri)value;
			if (uri.IsAbsoluteUri)
			{
				return uri.AbsoluteUri;
			}
			return uri.GetComponents(UriComponents.SerializationInfoString, UriFormat.UriEscaped);
		}

		// Token: 0x040000CE RID: 206
		private UriKind uriKind;

		// Token: 0x040000CF RID: 207
		internal static readonly UriHeaderParser RelativeOrAbsoluteUriParser = new UriHeaderParser(UriKind.RelativeOrAbsolute);
	}
}
