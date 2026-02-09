using System;
using log4net.Core;

namespace log4net.Filter
{
	// Token: 0x02000086 RID: 134
	public class PropertyFilter : StringMatchFilter
	{
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x00012378 File Offset: 0x00011378
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x00012390 File Offset: 0x00011390
		public string Key
		{
			get
			{
				return this.m_key;
			}
			set
			{
				this.m_key = value;
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0001239C File Offset: 0x0001139C
		public override FilterDecision Decide(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			FilterDecision result;
			if (this.m_key == null)
			{
				result = FilterDecision.Neutral;
			}
			else
			{
				object obj = loggingEvent.LookupProperty(this.m_key);
				string text = loggingEvent.Repository.RendererMap.FindAndRender(obj);
				if (text == null || (this.m_stringToMatch == null && this.m_regexToMatch == null))
				{
					result = FilterDecision.Neutral;
				}
				else if (this.m_regexToMatch != null)
				{
					if (!this.m_regexToMatch.Match(text).Success)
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
					if (text.IndexOf(this.m_stringToMatch) == -1)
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
			}
			return result;
		}

		// Token: 0x040001EF RID: 495
		private string m_key;
	}
}
