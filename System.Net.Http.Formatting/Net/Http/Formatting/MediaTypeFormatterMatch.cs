using System;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000043 RID: 67
	public class MediaTypeFormatterMatch
	{
		// Token: 0x0600022B RID: 555 RVA: 0x00009718 File Offset: 0x00007918
		public MediaTypeFormatterMatch(MediaTypeFormatter formatter, MediaTypeHeaderValue mediaType, double? quality, MediaTypeFormatterMatchRanking ranking)
		{
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			this.Formatter = formatter;
			this.MediaType = ((mediaType != null) ? mediaType.Clone<MediaTypeHeaderValue>() : MediaTypeConstants.ApplicationOctetStreamMediaType);
			double? num = quality;
			this.Quality = ((num != null) ? num.GetValueOrDefault() : 1.0);
			this.Ranking = ranking;
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600022C RID: 556 RVA: 0x00009783 File Offset: 0x00007983
		// (set) Token: 0x0600022D RID: 557 RVA: 0x0000978B File Offset: 0x0000798B
		public MediaTypeFormatter Formatter { get; private set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00009794 File Offset: 0x00007994
		// (set) Token: 0x0600022F RID: 559 RVA: 0x0000979C File Offset: 0x0000799C
		public MediaTypeHeaderValue MediaType { get; private set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000230 RID: 560 RVA: 0x000097A5 File Offset: 0x000079A5
		// (set) Token: 0x06000231 RID: 561 RVA: 0x000097AD File Offset: 0x000079AD
		public double Quality { get; private set; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000232 RID: 562 RVA: 0x000097B6 File Offset: 0x000079B6
		// (set) Token: 0x06000233 RID: 563 RVA: 0x000097BE File Offset: 0x000079BE
		public MediaTypeFormatterMatchRanking Ranking { get; private set; }
	}
}
