using System;

namespace log4net.Core
{
	// Token: 0x02000068 RID: 104
	public class LevelEvaluator : ITriggeringEventEvaluator
	{
		// Token: 0x06000360 RID: 864 RVA: 0x0000ECB0 File Offset: 0x0000DCB0
		public LevelEvaluator() : this(Level.Off)
		{
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000ECC0 File Offset: 0x0000DCC0
		public LevelEvaluator(Level threshold)
		{
			if (threshold == null)
			{
				throw new ArgumentNullException("threshold");
			}
			this.m_threshold = threshold;
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000362 RID: 866 RVA: 0x0000ECF8 File Offset: 0x0000DCF8
		// (set) Token: 0x06000363 RID: 867 RVA: 0x0000ED10 File Offset: 0x0000DD10
		public Level Threshold
		{
			get
			{
				return this.m_threshold;
			}
			set
			{
				this.m_threshold = value;
			}
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000ED1C File Offset: 0x0000DD1C
		public bool IsTriggeringEvent(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			return loggingEvent.Level >= this.m_threshold;
		}

		// Token: 0x0400018C RID: 396
		private Level m_threshold;
	}
}
