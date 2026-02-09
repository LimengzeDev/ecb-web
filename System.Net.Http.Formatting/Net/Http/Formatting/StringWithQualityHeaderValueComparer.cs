using System;
using System.Collections.Generic;
using System.Net.Http.Headers;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000022 RID: 34
	internal class StringWithQualityHeaderValueComparer : IComparer<StringWithQualityHeaderValue>
	{
		// Token: 0x060000D5 RID: 213 RVA: 0x0000532E File Offset: 0x0000352E
		private StringWithQualityHeaderValueComparer()
		{
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00005336 File Offset: 0x00003536
		public static StringWithQualityHeaderValueComparer QualityComparer
		{
			get
			{
				return StringWithQualityHeaderValueComparer._qualityComparer;
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00005340 File Offset: 0x00003540
		public int Compare(StringWithQualityHeaderValue stringWithQuality1, StringWithQualityHeaderValue stringWithQuality2)
		{
			double? quality = stringWithQuality1.Quality;
			double num = (quality != null) ? quality.GetValueOrDefault() : 1.0;
			double? quality2 = stringWithQuality2.Quality;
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
			if (!string.Equals(stringWithQuality1.Value, stringWithQuality2.Value, StringComparison.OrdinalIgnoreCase))
			{
				if (string.Equals(stringWithQuality1.Value, "*", StringComparison.OrdinalIgnoreCase))
				{
					return -1;
				}
				if (string.Equals(stringWithQuality2.Value, "*", StringComparison.OrdinalIgnoreCase))
				{
					return 1;
				}
			}
			return 0;
		}

		// Token: 0x0400003B RID: 59
		private static readonly StringWithQualityHeaderValueComparer _qualityComparer = new StringWithQualityHeaderValueComparer();
	}
}
