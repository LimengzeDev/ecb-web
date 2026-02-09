using System;
using log4net.Core;

namespace log4net.Filter
{
	// Token: 0x02000083 RID: 131
	public class LevelRangeFilter : FilterSkeleton
	{
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x00012008 File Offset: 0x00011008
		// (set) Token: 0x06000452 RID: 1106 RVA: 0x00012020 File Offset: 0x00011020
		public bool AcceptOnMatch
		{
			get
			{
				return this.m_acceptOnMatch;
			}
			set
			{
				this.m_acceptOnMatch = value;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x0001202C File Offset: 0x0001102C
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x00012044 File Offset: 0x00011044
		public Level LevelMin
		{
			get
			{
				return this.m_levelMin;
			}
			set
			{
				this.m_levelMin = value;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00012050 File Offset: 0x00011050
		// (set) Token: 0x06000456 RID: 1110 RVA: 0x00012068 File Offset: 0x00011068
		public Level LevelMax
		{
			get
			{
				return this.m_levelMax;
			}
			set
			{
				this.m_levelMax = value;
			}
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00012074 File Offset: 0x00011074
		public override FilterDecision Decide(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			if (this.m_levelMin != null)
			{
				if (loggingEvent.Level < this.m_levelMin)
				{
					return FilterDecision.Deny;
				}
			}
			if (this.m_levelMax != null)
			{
				if (loggingEvent.Level > this.m_levelMax)
				{
					return FilterDecision.Deny;
				}
			}
			FilterDecision result;
			if (this.m_acceptOnMatch)
			{
				result = FilterDecision.Accept;
			}
			else
			{
				result = FilterDecision.Neutral;
			}
			return result;
		}

		// Token: 0x040001E6 RID: 486
		private bool m_acceptOnMatch = true;

		// Token: 0x040001E7 RID: 487
		private Level m_levelMin;

		// Token: 0x040001E8 RID: 488
		private Level m_levelMax;
	}
}
