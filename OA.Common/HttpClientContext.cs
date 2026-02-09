using System;
using System.Net;

namespace OA.Common
{
	// Token: 0x02000026 RID: 38
	public class HttpClientContext
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00006724 File Offset: 0x00004924
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x0000672C File Offset: 0x0000492C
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

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00006735 File Offset: 0x00004935
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x0000673D File Offset: 0x0000493D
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

		// Token: 0x040000BE RID: 190
		private CookieCollection cookies;

		// Token: 0x040000BF RID: 191
		private string referer;
	}
}
