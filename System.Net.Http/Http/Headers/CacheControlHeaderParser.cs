using System;

namespace System.Net.Http.Headers
{
	// Token: 0x02000011 RID: 17
	internal class CacheControlHeaderParser : BaseHeaderParser
	{
		// Token: 0x060000A9 RID: 169 RVA: 0x00003D38 File Offset: 0x00001F38
		private CacheControlHeaderParser() : base(true)
		{
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00003D44 File Offset: 0x00001F44
		protected override int GetParsedValueLength(string value, int startIndex, object storeValue, out object parsedValue)
		{
			CacheControlHeaderValue cacheControlHeaderValue = storeValue as CacheControlHeaderValue;
			int cacheControlLength = CacheControlHeaderValue.GetCacheControlLength(value, startIndex, cacheControlHeaderValue, out cacheControlHeaderValue);
			parsedValue = cacheControlHeaderValue;
			return cacheControlLength;
		}

		// Token: 0x0400001F RID: 31
		internal static readonly CacheControlHeaderParser Parser = new CacheControlHeaderParser();
	}
}
