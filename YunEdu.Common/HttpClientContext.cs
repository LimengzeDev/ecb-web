using System;
using System.Net;

namespace YunEdu.Common
{
	// Token: 0x02000029 RID: 41
	public class HttpClientContext
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00010400 File Offset: 0x0000F400
		// (set) Token: 0x06000180 RID: 384 RVA: 0x00010418 File Offset: 0x0000F418
		public CookieCollection Cookies
		{
			get
			{
				return this.cookies;
			}
			set
			{
				this.cookies = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000181 RID: 385 RVA: 0x00010424 File Offset: 0x0000F424
		// (set) Token: 0x06000182 RID: 386 RVA: 0x0001043C File Offset: 0x0000F43C
		public string Referer
		{
			get
			{
				return this.referer;
			}
			set
			{
				this.referer = value;
			}
		}

		// Token: 0x0400007D RID: 125
		private CookieCollection cookies;

		// Token: 0x0400007E RID: 126
		private string referer;
	}
}
