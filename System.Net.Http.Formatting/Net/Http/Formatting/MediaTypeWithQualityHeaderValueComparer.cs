using System;
using System.Collections.Generic;
using System.Net.Http.Headers;

namespace System.Net.Http.Formatting
{
	// Token: 0x0200003D RID: 61
	internal class MediaTypeWithQualityHeaderValueComparer : IComparer<MediaTypeWithQualityHeaderValue>
	{
		// Token: 0x06000204 RID: 516 RVA: 0x000091AC File Offset: 0x000073AC
		private MediaTypeWithQualityHeaderValueComparer()
		{
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000205 RID: 517 RVA: 0x000091B4 File Offset: 0x000073B4
		public static MediaTypeWithQualityHeaderValueComparer QualityComparer
		{
			get
			{
				return MediaTypeWithQualityHeaderValueComparer._mediaTypeComparer;
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x000091BC File Offset: 0x000073BC
		public int Compare(MediaTypeWithQualityHeaderValue mediaType1, MediaTypeWithQualityHeaderValue mediaType2)
		{
			if (object.ReferenceEquals(mediaType1, mediaType2))
			{
				return 0;
			}
			int num = MediaTypeWithQualityHeaderValueComparer.CompareBasedOnQualityFactor(mediaType1, mediaType2);
			if (num == 0)
			{
				ParsedMediaTypeHeaderValue parsedMediaTypeHeaderValue = new ParsedMediaTypeHeaderValue(mediaType1);
				ParsedMediaTypeHeaderValue parsedMediaTypeHeaderValue2 = new ParsedMediaTypeHeaderValue(mediaType2);
				if (!string.Equals(parsedMediaTypeHeaderValue.Type, parsedMediaTypeHeaderValue2.Type, StringComparison.OrdinalIgnoreCase))
				{
					if (parsedMediaTypeHeaderValue.IsAllMediaRange)
					{
						return -1;
					}
					if (parsedMediaTypeHeaderValue2.IsAllMediaRange)
					{
						return 1;
					}
					if (parsedMediaTypeHeaderValue.IsSubtypeMediaRange && !parsedMediaTypeHeaderValue2.IsSubtypeMediaRange)
					{
						return -1;
					}
					if (!parsedMediaTypeHeaderValue.IsSubtypeMediaRange && parsedMediaTypeHeaderValue2.IsSubtypeMediaRange)
					{
						return 1;
					}
				}
				else if (!string.Equals(parsedMediaTypeHeaderValue.Subtype, parsedMediaTypeHeaderValue2.Subtype, StringComparison.OrdinalIgnoreCase))
				{
					if (parsedMediaTypeHeaderValue.IsSubtypeMediaRange)
					{
						return -1;
					}
					if (parsedMediaTypeHeaderValue2.IsSubtypeMediaRange)
					{
						return 1;
					}
				}
			}
			return num;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00009268 File Offset: 0x00007468
		private static int CompareBasedOnQualityFactor(MediaTypeWithQualityHeaderValue mediaType1, MediaTypeWithQualityHeaderValue mediaType2)
		{
			double? quality = mediaType1.Quality;
			double num = (quality != null) ? quality.GetValueOrDefault() : 1.0;
			double? quality2 = mediaType2.Quality;
			double num2 = (quality2 != null) ? quality2.GetValueOrDefault() : 1.0;
			double num3 = num - num2;
			if (num3 < 0.0)
			{
				return -1;
			}
			if (num3 > 0.0)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x04000097 RID: 151
		private static readonly MediaTypeWithQualityHeaderValueComparer _mediaTypeComparer = new MediaTypeWithQualityHeaderValueComparer();
	}
}
