using System;
using System.Linq;
using System.Net.Http.Headers;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000019 RID: 25
	internal static class MediaTypeHeaderValueExtensions
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x00004708 File Offset: 0x00002908
		public static bool IsSubsetOf(this MediaTypeHeaderValue mediaType1, MediaTypeHeaderValue mediaType2)
		{
			MediaTypeHeaderValueRange mediaTypeHeaderValueRange;
			return mediaType1.IsSubsetOf(mediaType2, out mediaTypeHeaderValueRange);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004734 File Offset: 0x00002934
		public static bool IsSubsetOf(this MediaTypeHeaderValue mediaType1, MediaTypeHeaderValue mediaType2, out MediaTypeHeaderValueRange mediaType2Range)
		{
			if (mediaType2 == null)
			{
				mediaType2Range = MediaTypeHeaderValueRange.None;
				return false;
			}
			ParsedMediaTypeHeaderValue parsedMediaTypeHeaderValue = new ParsedMediaTypeHeaderValue(mediaType1);
			ParsedMediaTypeHeaderValue parsedMediaTypeHeaderValue2 = new ParsedMediaTypeHeaderValue(mediaType2);
			mediaType2Range = (parsedMediaTypeHeaderValue2.IsAllMediaRange ? MediaTypeHeaderValueRange.AllMediaRange : (parsedMediaTypeHeaderValue2.IsSubtypeMediaRange ? MediaTypeHeaderValueRange.SubtypeMediaRange : MediaTypeHeaderValueRange.None));
			if (!string.Equals(parsedMediaTypeHeaderValue.Type, parsedMediaTypeHeaderValue2.Type, StringComparison.OrdinalIgnoreCase))
			{
				if (mediaType2Range != MediaTypeHeaderValueRange.AllMediaRange)
				{
					return false;
				}
			}
			else if (!string.Equals(parsedMediaTypeHeaderValue.Subtype, parsedMediaTypeHeaderValue2.Subtype, StringComparison.OrdinalIgnoreCase) && mediaType2Range != MediaTypeHeaderValueRange.SubtypeMediaRange)
			{
				return false;
			}
			NameValueHeaderValue parameter1;
			foreach (NameValueHeaderValue parameter in mediaType1.Parameters)
			{
				parameter1 = parameter;
				if (!mediaType2.Parameters.Any((NameValueHeaderValue parameter2) => parameter1.Equals(parameter2)))
				{
					return false;
				}
			}
			return true;
		}
	}
}
