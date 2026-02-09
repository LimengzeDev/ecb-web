using System;

namespace Newtonsoft.Json
{
	// Token: 0x02000026 RID: 38
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false)]
	public sealed class JsonDictionaryAttribute : JsonContainerAttribute
	{
		// Token: 0x0600017F RID: 383 RVA: 0x0000704B File Offset: 0x0000524B
		public JsonDictionaryAttribute()
		{
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00007053 File Offset: 0x00005253
		public JsonDictionaryAttribute(string id) : base(id)
		{
		}
	}
}
