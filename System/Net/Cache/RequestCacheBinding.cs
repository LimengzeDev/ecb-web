using System;

namespace System.Net.Cache
{
	// Token: 0x02000310 RID: 784
	internal class RequestCacheBinding
	{
		// Token: 0x06001C00 RID: 7168 RVA: 0x00085818 File Offset: 0x00083A18
		internal RequestCacheBinding(RequestCache requestCache, RequestCacheValidator cacheValidator, RequestCachePolicy policy)
		{
			this.m_RequestCache = requestCache;
			this.m_CacheValidator = cacheValidator;
			this.m_Policy = policy;
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06001C01 RID: 7169 RVA: 0x00085835 File Offset: 0x00083A35
		internal RequestCache Cache
		{
			get
			{
				return this.m_RequestCache;
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06001C02 RID: 7170 RVA: 0x0008583D File Offset: 0x00083A3D
		internal RequestCacheValidator Validator
		{
			get
			{
				return this.m_CacheValidator;
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06001C03 RID: 7171 RVA: 0x00085845 File Offset: 0x00083A45
		internal RequestCachePolicy Policy
		{
			get
			{
				return this.m_Policy;
			}
		}

		// Token: 0x04001B33 RID: 6963
		private RequestCache m_RequestCache;

		// Token: 0x04001B34 RID: 6964
		private RequestCacheValidator m_CacheValidator;

		// Token: 0x04001B35 RID: 6965
		private RequestCachePolicy m_Policy;
	}
}
