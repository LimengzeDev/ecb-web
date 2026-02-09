using System;

namespace System.Web.Caching
{
	// Token: 0x02000885 RID: 2181
	internal class DependencyCacheEntry
	{
		// Token: 0x17001CB8 RID: 7352
		// (get) Token: 0x060066A6 RID: 26278 RVA: 0x0016961F File Offset: 0x0016781F
		internal string ProviderName
		{
			get
			{
				return this._providerName;
			}
		}

		// Token: 0x17001CB9 RID: 7353
		// (get) Token: 0x060066A7 RID: 26279 RVA: 0x00169627 File Offset: 0x00167827
		internal string OutputCacheEntryKey
		{
			get
			{
				return this._outputCacheEntryKey;
			}
		}

		// Token: 0x17001CBA RID: 7354
		// (get) Token: 0x060066A8 RID: 26280 RVA: 0x0016962F File Offset: 0x0016782F
		internal string KernelCacheEntryKey
		{
			get
			{
				return this._kernelCacheEntryKey;
			}
		}

		// Token: 0x060066A9 RID: 26281 RVA: 0x00169637 File Offset: 0x00167837
		internal DependencyCacheEntry(string oceKey, string kernelCacheEntryKey, string providerName)
		{
			this._outputCacheEntryKey = oceKey;
			this._kernelCacheEntryKey = kernelCacheEntryKey;
			this._providerName = providerName;
		}

		// Token: 0x040034EB RID: 13547
		private string _providerName;

		// Token: 0x040034EC RID: 13548
		private string _outputCacheEntryKey;

		// Token: 0x040034ED RID: 13549
		private string _kernelCacheEntryKey;
	}
}
