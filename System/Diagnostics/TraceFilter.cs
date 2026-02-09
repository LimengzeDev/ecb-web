using System;

namespace System.Diagnostics
{
	// Token: 0x020004AE RID: 1198
	public abstract class TraceFilter
	{
		// Token: 0x06002C7D RID: 11389
		public abstract bool ShouldTrace(TraceEventCache cache, string source, TraceEventType eventType, int id, string formatOrMessage, object[] args, object data1, object[] data);

		// Token: 0x06002C7E RID: 11390 RVA: 0x000C78D4 File Offset: 0x000C5AD4
		internal bool ShouldTrace(TraceEventCache cache, string source, TraceEventType eventType, int id, string formatOrMessage)
		{
			return this.ShouldTrace(cache, source, eventType, id, formatOrMessage, null, null, null);
		}

		// Token: 0x06002C7F RID: 11391 RVA: 0x000C78F4 File Offset: 0x000C5AF4
		internal bool ShouldTrace(TraceEventCache cache, string source, TraceEventType eventType, int id, string formatOrMessage, object[] args)
		{
			return this.ShouldTrace(cache, source, eventType, id, formatOrMessage, args, null, null);
		}

		// Token: 0x06002C80 RID: 11392 RVA: 0x000C7914 File Offset: 0x000C5B14
		internal bool ShouldTrace(TraceEventCache cache, string source, TraceEventType eventType, int id, string formatOrMessage, object[] args, object data1)
		{
			return this.ShouldTrace(cache, source, eventType, id, formatOrMessage, args, data1, null);
		}

		// Token: 0x040026BD RID: 9917
		internal string initializeData;
	}
}
