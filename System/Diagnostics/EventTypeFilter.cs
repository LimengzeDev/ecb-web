using System;

namespace System.Diagnostics
{
	// Token: 0x0200049E RID: 1182
	public class EventTypeFilter : TraceFilter
	{
		// Token: 0x06002BD8 RID: 11224 RVA: 0x000C63A8 File Offset: 0x000C45A8
		public EventTypeFilter(SourceLevels level)
		{
			this.level = level;
		}

		// Token: 0x06002BD9 RID: 11225 RVA: 0x000C63B7 File Offset: 0x000C45B7
		public override bool ShouldTrace(TraceEventCache cache, string source, TraceEventType eventType, int id, string formatOrMessage, object[] args, object data1, object[] data)
		{
			return (eventType & (TraceEventType)this.level) > (TraceEventType)0;
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06002BDA RID: 11226 RVA: 0x000C63C4 File Offset: 0x000C45C4
		// (set) Token: 0x06002BDB RID: 11227 RVA: 0x000C63CC File Offset: 0x000C45CC
		public SourceLevels EventType
		{
			get
			{
				return this.level;
			}
			set
			{
				this.level = value;
			}
		}

		// Token: 0x0400267E RID: 9854
		private SourceLevels level;
	}
}
