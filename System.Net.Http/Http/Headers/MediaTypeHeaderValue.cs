using System;
using System.Collections.Generic;
using System.Globalization;

namespace System.Net.Http.Headers
{
	// Token: 0x02000025 RID: 37
	public class MediaTypeHeaderValue : ICloneable
	{
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600022D RID: 557 RVA: 0x0000974C File Offset: 0x0000794C
		// (set) Token: 0x0600022E RID: 558 RVA: 0x00009778 File Offset: 0x00007978
		public string CharSet
		{
			get
			{
				NameValueHeaderValue nameValueHeaderValue = NameValueHeaderValue.Find(this.parameters, "charset");
				if (nameValueHeaderValue != null)
				{
					return nameValueHeaderValue.Value;
				}
				return null;
			}
			set
			{
				NameValueHeaderValue nameValueHeaderValue = NameValueHeaderValue.Find(this.parameters, "charset");
				if (string.IsNullOrEmpty(value))
				{
					if (nameValueHeaderValue != null)
					{
						this.parameters.Remove(nameValueHeaderValue);
						return;
					}
				}
				else
				{
					if (nameValueHeaderValue != null)
					{
						nameValueHeaderValue.Value = value;
						return;
					}
					this.Parameters.Add(new NameValueHeaderValue("charset", value));
				}
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600022F RID: 559 RVA: 0x000097D0 File Offset: 0x000079D0
		public ICollection<NameValueHeaderValue> Parameters
		{
			get
			{
				if (this.parameters == null)
				{
					this.parameters = new ObjectCollection<NameValueHeaderValue>();
				}
				return this.parameters;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000230 RID: 560 RVA: 0x000097EB File Offset: 0x000079EB
		// (set) Token: 0x06000231 RID: 561 RVA: 0x000097F3 File Offset: 0x000079F3
		public string MediaType
		{
			get
			{
				return this.mediaType;
			}
			set
			{
				MediaTypeHeaderValue.CheckMediaTypeFormat(value, "value");
				this.mediaType = value;
			}
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00009807 File Offset: 0x00007A07
		internal MediaTypeHeaderValue()
		{
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00009810 File Offset: 0x00007A10
		protected MediaTypeHeaderValue(MediaTypeHeaderValue source)
		{
			this.mediaType = source.mediaType;
			if (source.parameters != null)
			{
				foreach (NameValueHeaderValue nameValueHeaderValue in source.parameters)
				{
					this.Parameters.Add((NameValueHeaderValue)((ICloneable)nameValueHeaderValue).Clone());
				}
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00009888 File Offset: 0x00007A88
		public MediaTypeHeaderValue(string mediaType)
		{
			MediaTypeHeaderValue.CheckMediaTypeFormat(mediaType, "mediaType");
			this.mediaType = mediaType;
		}

		// Token: 0x06000235 RID: 565 RVA: 0x000098A2 File Offset: 0x00007AA2
		public override string ToString()
		{
			return this.mediaType + NameValueHeaderValue.ToString(this.parameters, ';', true);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x000098C0 File Offset: 0x00007AC0
		public override bool Equals(object obj)
		{
			MediaTypeHeaderValue mediaTypeHeaderValue = obj as MediaTypeHeaderValue;
			return mediaTypeHeaderValue != null && string.Compare(this.mediaType, mediaTypeHeaderValue.mediaType, StringComparison.OrdinalIgnoreCase) == 0 && HeaderUtilities.AreEqualCollections<NameValueHeaderValue>(this.parameters, mediaTypeHeaderValue.parameters);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00009900 File Offset: 0x00007B00
		public override int GetHashCode()
		{
			return this.mediaType.ToLowerInvariant().GetHashCode() ^ NameValueHeaderValue.GetHashCode(this.parameters);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00009920 File Offset: 0x00007B20
		public static MediaTypeHeaderValue Parse(string input)
		{
			int num = 0;
			return (MediaTypeHeaderValue)MediaTypeHeaderParser.SingleValueParser.ParseValue(input, null, ref num);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00009944 File Offset: 0x00007B44
		public static bool TryParse(string input, out MediaTypeHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (MediaTypeHeaderParser.SingleValueParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (MediaTypeHeaderValue)obj;
				return true;
			}
			return false;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00009974 File Offset: 0x00007B74
		internal static int GetMediaTypeLength(string input, int startIndex, Func<MediaTypeHeaderValue> mediaTypeCreator, out MediaTypeHeaderValue parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(input) || startIndex >= input.Length)
			{
				return 0;
			}
			string text = null;
			int mediaTypeExpressionLength = MediaTypeHeaderValue.GetMediaTypeExpressionLength(input, startIndex, out text);
			if (mediaTypeExpressionLength == 0)
			{
				return 0;
			}
			int num = startIndex + mediaTypeExpressionLength;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			MediaTypeHeaderValue mediaTypeHeaderValue;
			if (num >= input.Length || input[num] != ';')
			{
				mediaTypeHeaderValue = mediaTypeCreator();
				mediaTypeHeaderValue.mediaType = text;
				parsedValue = mediaTypeHeaderValue;
				return num - startIndex;
			}
			mediaTypeHeaderValue = mediaTypeCreator();
			mediaTypeHeaderValue.mediaType = text;
			num++;
			int nameValueListLength = NameValueHeaderValue.GetNameValueListLength(input, num, ';', mediaTypeHeaderValue.Parameters);
			if (nameValueListLength == 0)
			{
				return 0;
			}
			parsedValue = mediaTypeHeaderValue;
			return num + nameValueListLength - startIndex;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00009A14 File Offset: 0x00007C14
		private static int GetMediaTypeExpressionLength(string input, int startIndex, out string mediaType)
		{
			mediaType = null;
			int tokenLength = HttpRuleParser.GetTokenLength(input, startIndex);
			if (tokenLength == 0)
			{
				return 0;
			}
			int num = startIndex + tokenLength;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			if (num >= input.Length || input[num] != '/')
			{
				return 0;
			}
			num++;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			int tokenLength2 = HttpRuleParser.GetTokenLength(input, num);
			if (tokenLength2 == 0)
			{
				return 0;
			}
			int num2 = num + tokenLength2 - startIndex;
			if (tokenLength + tokenLength2 + 1 == num2)
			{
				mediaType = input.Substring(startIndex, num2);
			}
			else
			{
				mediaType = input.Substring(startIndex, tokenLength) + "/" + input.Substring(num, tokenLength2);
			}
			return num2;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00009AA8 File Offset: 0x00007CA8
		private static void CheckMediaTypeFormat(string mediaType, string parameterName)
		{
			if (string.IsNullOrEmpty(mediaType))
			{
				throw new ArgumentException(SR.net_http_argument_empty_string, parameterName);
			}
			string text;
			int mediaTypeExpressionLength = MediaTypeHeaderValue.GetMediaTypeExpressionLength(mediaType, 0, out text);
			if (mediaTypeExpressionLength == 0 || text.Length != mediaType.Length)
			{
				throw new FormatException(string.Format(CultureInfo.InvariantCulture, SR.net_http_headers_invalid_value, new object[]
				{
					mediaType
				}));
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00009B05 File Offset: 0x00007D05
		object ICloneable.Clone()
		{
			return new MediaTypeHeaderValue(this);
		}

		// Token: 0x040000AB RID: 171
		private const string charSet = "charset";

		// Token: 0x040000AC RID: 172
		private ICollection<NameValueHeaderValue> parameters;

		// Token: 0x040000AD RID: 173
		private string mediaType;
	}
}
