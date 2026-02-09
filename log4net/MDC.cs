using System;

namespace log4net
{
	// Token: 0x020000B8 RID: 184
	public sealed class MDC
	{
		// Token: 0x06000540 RID: 1344 RVA: 0x00015098 File Offset: 0x00014098
		private MDC()
		{
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x000150A4 File Offset: 0x000140A4
		public static string Get(string key)
		{
			object obj = ThreadContext.Properties[key];
			string result;
			if (obj == null)
			{
				result = null;
			}
			else
			{
				result = obj.ToString();
			}
			return result;
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x000150D8 File Offset: 0x000140D8
		public static void Set(string key, string value)
		{
			ThreadContext.Properties[key] = value;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x000150E8 File Offset: 0x000140E8
		public static void Remove(string key)
		{
			ThreadContext.Properties.Remove(key);
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x000150F7 File Offset: 0x000140F7
		public static void Clear()
		{
			ThreadContext.Properties.Clear();
		}
	}
}
