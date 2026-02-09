using System;
using System.Collections.Generic;

namespace YunEdu.Weixin.Cache
{
	// Token: 0x02000009 RID: 9
	public static class LocalCache
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00004B3D File Offset: 0x00002D3D
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00004B44 File Offset: 0x00002D44
		private static Dictionary<string, object> Cache { get; set; } = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x06000052 RID: 82 RVA: 0x00004B5D File Offset: 0x00002D5D
		public static bool Exists(string key)
		{
			return LocalCache.Cache.ContainsKey(key);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00004B6A File Offset: 0x00002D6A
		public static void Add(string key, object value)
		{
			if (!LocalCache.Cache.ContainsKey(key))
			{
				LocalCache.Cache.Add(key, value);
				return;
			}
			LocalCache.Cache[key] = value;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00004B92 File Offset: 0x00002D92
		public static void Remove(string key)
		{
			if (LocalCache.Cache.ContainsKey(key))
			{
				LocalCache.Cache.Remove(key);
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00004BB0 File Offset: 0x00002DB0
		public static T Get<T>(string key)
		{
			T result = default(T);
			try
			{
				if (LocalCache.Cache.ContainsKey(key))
				{
					result = (T)((object)LocalCache.Cache[key]);
				}
			}
			catch (Exception)
			{
				result = default(T);
			}
			return result;
		}
	}
}
