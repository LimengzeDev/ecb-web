using System;

namespace System.Web
{
	// Token: 0x02000088 RID: 136
	internal sealed class ValidationCallbackInfo
	{
		// Token: 0x0600081D RID: 2077 RVA: 0x00011630 File Offset: 0x0000F830
		internal ValidationCallbackInfo(HttpCacheValidateHandler handler, object data)
		{
			this.handler = handler;
			this.data = data;
		}

		// Token: 0x040002C0 RID: 704
		internal readonly HttpCacheValidateHandler handler;

		// Token: 0x040002C1 RID: 705
		internal readonly object data;
	}
}
