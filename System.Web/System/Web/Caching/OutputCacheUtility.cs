using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.Hosting;

namespace System.Web.Caching
{
	// Token: 0x0200088B RID: 2187
	public static class OutputCacheUtility
	{
		// Token: 0x060066E3 RID: 26339 RVA: 0x0016A5F7 File Offset: 0x001687F7
		public static string SetupKernelCaching(string originalCacheUrl, HttpResponse response)
		{
			return response.SetupKernelCaching(originalCacheUrl);
		}

		// Token: 0x060066E4 RID: 26340 RVA: 0x0016A600 File Offset: 0x00168800
		public static void FlushKernelCache(string cacheKey)
		{
			UnsafeIISMethods.MgdFlushKernelCache(cacheKey);
		}

		// Token: 0x060066E5 RID: 26341 RVA: 0x0016A609 File Offset: 0x00168809
		public static CacheDependency CreateCacheDependency(HttpResponse response)
		{
			return response.CreateCacheDependencyForResponse();
		}

		// Token: 0x060066E6 RID: 26342 RVA: 0x0016A611 File Offset: 0x00168811
		public static ArrayList GetContentBuffers(HttpResponse response)
		{
			return response.GetSnapshot().Buffers;
		}

		// Token: 0x060066E7 RID: 26343 RVA: 0x0016A61E File Offset: 0x0016881E
		public static void SetContentBuffers(HttpResponse response, ArrayList buffers)
		{
			response.SetResponseBuffers(buffers);
		}

		// Token: 0x060066E8 RID: 26344 RVA: 0x0016A628 File Offset: 0x00168828
		public static IEnumerable<KeyValuePair<HttpCacheValidateHandler, object>> GetValidationCallbacks(HttpResponse response)
		{
			List<KeyValuePair<HttpCacheValidateHandler, object>> list = new List<KeyValuePair<HttpCacheValidateHandler, object>>();
			foreach (object obj in response.Cache.GetValidationCallbacks())
			{
				ValidationCallbackInfo validationCallbackInfo = (ValidationCallbackInfo)obj;
				list.Add(new KeyValuePair<HttpCacheValidateHandler, object>(validationCallbackInfo.handler, validationCallbackInfo.data));
			}
			return list;
		}
	}
}
