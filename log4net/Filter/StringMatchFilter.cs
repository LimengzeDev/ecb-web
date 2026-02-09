using System;
using System.Text.RegularExpressions;
using log4net.Core;

namespace log4net.Filter
{
	// Token: 0x02000085 RID: 133
	public class StringMatchFilter : FilterSkeleton
	{
		// Token: 0x0600045F RID: 1119 RVA: 0x000121F8 File Offset: 0x000111F8
		public override void ActivateOptions()
		{
			if (this.m_stringRegexToMatch != null)
			{
				this.m_regexToMatch = new Regex(this.m_stringRegexToMatch, RegexOptions.Compiled);
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00012228 File Offset: 0x00011228
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x00012240 File Offset: 0x00011240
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

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x0001224C File Offset: 0x0001124C
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x00012264 File Offset: 0x00011264
		public string StringToMatch
		{
			get
			{
				return this.m_stringToMatch;
			}
			set
			{
				this.m_stringToMatch = value;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x00012270 File Offset: 0x00011270
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x00012288 File Offset: 0x00011288
		public string RegexToMatch
		{
			get
			{
				return this.m_stringRegexToMatch;
			}
			set
			{
				this.m_stringRegexToMatch = value;
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00012294 File Offset: 0x00011294
		public override FilterDecision Decide(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			string renderedMessage = loggingEvent.RenderedMessage;
			FilterDecision result;
			if (renderedMessage == null || (this.m_stringToMatch == null && this.m_regexToMatch == null))
			{
				result = FilterDecision.Neutral;
			}
			else if (this.m_regexToMatch != null)
			{
				if (!this.m_regexToMatch.Match(renderedMessage).Success)
				{
					result = FilterDecision.Neutral;
				}
				else if (this.m_acceptOnMatch)
				{
					result = FilterDecision.Accept;
				}
				else
				{
					result = FilterDecision.Deny;
				}
			}
			else if (this.m_stringToMatch != null)
			{
				if (renderedMessage.IndexOf(this.m_stringToMatch) == -1)
				{
					result = FilterDecision.Neutral;
				}
				else if (this.m_acceptOnMatch)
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

		// Token: 0x040001EB RID: 491
		protected bool m_acceptOnMatch = true;

		// Token: 0x040001EC RID: 492
		protected string m_stringToMatch;

		// Token: 0x040001ED RID: 493
		protected string m_stringRegexToMatch;

		// Token: 0x040001EE RID: 494
		protected Regex m_regexToMatch;
	}
}
