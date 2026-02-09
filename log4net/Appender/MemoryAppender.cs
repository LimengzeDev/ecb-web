using System;
using System.Collections;
using log4net.Core;

namespace log4net.Appender
{
	// Token: 0x02000030 RID: 48
	public class MemoryAppender : AppenderSkeleton
	{
		// Token: 0x060001AC RID: 428 RVA: 0x000075A0 File Offset: 0x000065A0
		public MemoryAppender()
		{
			this.m_eventsList = new ArrayList();
		}

		// Token: 0x060001AD RID: 429 RVA: 0x000075C4 File Offset: 0x000065C4
		public virtual LoggingEvent[] GetEvents()
		{
			LoggingEvent[] result;
			lock (this.m_eventsList.SyncRoot)
			{
				result = (LoggingEvent[])this.m_eventsList.ToArray(typeof(LoggingEvent));
			}
			return result;
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001AE RID: 430 RVA: 0x0000762C File Offset: 0x0000662C
		// (set) Token: 0x060001AF RID: 431 RVA: 0x0000764C File Offset: 0x0000664C
		[Obsolete("Use Fix property")]
		public virtual bool OnlyFixPartialEventData
		{
			get
			{
				return this.Fix == FixFlags.Partial;
			}
			set
			{
				if (value)
				{
					this.Fix = FixFlags.Partial;
				}
				else
				{
					this.Fix = FixFlags.All;
				}
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00007680 File Offset: 0x00006680
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x00007698 File Offset: 0x00006698
		public virtual FixFlags Fix
		{
			get
			{
				return this.m_fixFlags;
			}
			set
			{
				this.m_fixFlags = value;
			}
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x000076A4 File Offset: 0x000066A4
		protected override void Append(LoggingEvent loggingEvent)
		{
			loggingEvent.Fix = this.Fix;
			lock (this.m_eventsList.SyncRoot)
			{
				this.m_eventsList.Add(loggingEvent);
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00007708 File Offset: 0x00006708
		public virtual void Clear()
		{
			lock (this.m_eventsList.SyncRoot)
			{
				this.m_eventsList.Clear();
			}
		}

		// Token: 0x040000C8 RID: 200
		protected ArrayList m_eventsList;

		// Token: 0x040000C9 RID: 201
		protected FixFlags m_fixFlags = FixFlags.All;
	}
}
