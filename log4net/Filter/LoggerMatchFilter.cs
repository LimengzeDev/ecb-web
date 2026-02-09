using System;
using log4net.Core;

namespace log4net.Filter
{
	// Token: 0x02000084 RID: 132
	public class LoggerMatchFilter : FilterSkeleton
	{
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x00012128 File Offset: 0x00011128
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x00012140 File Offset: 0x00011140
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

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x0001214C File Offset: 0x0001114C
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x00012164 File Offset: 0x00011164
		public string LoggerToMatch
		{
			get
			{
				return this.m_loggerToMatch;
			}
			set
			{
				this.m_loggerToMatch = value;
			}
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00012170 File Offset: 0x00011170
		public override FilterDecision Decide(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			FilterDecision result;
			if (this.m_loggerToMatch != null && this.m_loggerToMatch.Length != 0 && loggingEvent.LoggerName.StartsWith(this.m_loggerToMatch))
			{
				if (this.m_acceptOnMatch)
				{
					result = FilterDecision.Accept;
				}
				else
				{
					result = FilterDecision.Deny;
				}
			}
			else
			{
				result = FilterDecision.Neutral;
			}
			return result;
		}

		// Token: 0x040001E9 RID: 489
		private bool m_acceptOnMatch = true;

		// Token: 0x040001EA RID: 490
		private string m_loggerToMatch;
	}
}
