using System;

namespace System.Net.Http.Headers
{
	// Token: 0x02000024 RID: 36
	internal class MediaTypeHeaderParser : BaseHeaderParser
	{
		// Token: 0x06000228 RID: 552 RVA: 0x000096AC File Offset: 0x000078AC
		private MediaTypeHeaderParser(bool supportsMultipleValues, Func<MediaTypeHeaderValue> mediaTypeCreator) : base(supportsMultipleValues)
		{
			this.supportsMultipleValues = supportsMultipleValues;
			this.mediaTypeCreator = mediaTypeCreator;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x000096C4 File Offset: 0x000078C4
		protected override int GetParsedValueLength(string value, int startIndex, object storeValue, out object parsedValue)
		{
			MediaTypeHeaderValue mediaTypeHeaderValue = null;
			int mediaTypeLength = MediaTypeHeaderValue.GetMediaTypeLength(value, startIndex, this.mediaTypeCreator, out mediaTypeHeaderValue);
			parsedValue = mediaTypeHeaderValue;
			return mediaTypeLength;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x000096E8 File Offset: 0x000078E8
		private static MediaTypeHeaderValue CreateMediaType()
		{
			return new MediaTypeHeaderValue();
		}

		// Token: 0x0600022B RID: 555 RVA: 0x000096EF File Offset: 0x000078EF
		private static MediaTypeHeaderValue CreateMediaTypeWithQuality()
		{
			return new MediaTypeWithQualityHeaderValue();
		}

		// Token: 0x040000A6 RID: 166
		private bool supportsMultipleValues;

		// Token: 0x040000A7 RID: 167
		private Func<MediaTypeHeaderValue> mediaTypeCreator;

		// Token: 0x040000A8 RID: 168
		internal static readonly MediaTypeHeaderParser SingleValueParser = new MediaTypeHeaderParser(false, new Func<MediaTypeHeaderValue>(MediaTypeHeaderParser.CreateMediaType));

		// Token: 0x040000A9 RID: 169
		internal static readonly MediaTypeHeaderParser SingleValueWithQualityParser = new MediaTypeHeaderParser(false, new Func<MediaTypeHeaderValue>(MediaTypeHeaderParser.CreateMediaTypeWithQuality));

		// Token: 0x040000AA RID: 170
		internal static readonly MediaTypeHeaderParser MultipleValuesParser = new MediaTypeHeaderParser(true, new Func<MediaTypeHeaderValue>(MediaTypeHeaderParser.CreateMediaTypeWithQuality));
	}
}
