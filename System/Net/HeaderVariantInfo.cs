using System;

namespace System.Net
{
	// Token: 0x020000D7 RID: 215
	internal struct HeaderVariantInfo
	{
		// Token: 0x06000748 RID: 1864 RVA: 0x00028236 File Offset: 0x00026436
		internal HeaderVariantInfo(string name, CookieVariant variant)
		{
			this.m_name = name;
			this.m_variant = variant;
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x00028246 File Offset: 0x00026446
		internal string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x0002824E File Offset: 0x0002644E
		internal CookieVariant Variant
		{
			get
			{
				return this.m_variant;
			}
		}

		// Token: 0x04000D07 RID: 3335
		private string m_name;

		// Token: 0x04000D08 RID: 3336
		private CookieVariant m_variant;
	}
}
