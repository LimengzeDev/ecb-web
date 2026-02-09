using System;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	// Token: 0x0200003E RID: 62
	public abstract class MediaTypeMapping
	{
		// Token: 0x06000209 RID: 521 RVA: 0x000092ED File Offset: 0x000074ED
		protected MediaTypeMapping(MediaTypeHeaderValue mediaType)
		{
			if (mediaType == null)
			{
				throw Error.ArgumentNull("mediaType");
			}
			this.MediaType = mediaType;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000930A File Offset: 0x0000750A
		protected MediaTypeMapping(string mediaType)
		{
			if (string.IsNullOrWhiteSpace(mediaType))
			{
				throw Error.ArgumentNull("mediaType");
			}
			this.MediaType = new MediaTypeHeaderValue(mediaType);
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00009331 File Offset: 0x00007531
		// (set) Token: 0x0600020C RID: 524 RVA: 0x00009339 File Offset: 0x00007539
		public MediaTypeHeaderValue MediaType { get; private set; }

		// Token: 0x0600020D RID: 525
		public abstract double TryMatchMediaType(HttpRequestMessage request);
	}
}
