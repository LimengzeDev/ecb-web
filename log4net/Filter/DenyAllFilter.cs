using System;
using log4net.Core;

namespace log4net.Filter
{
	// Token: 0x02000080 RID: 128
	public sealed class DenyAllFilter : FilterSkeleton
	{
		// Token: 0x06000449 RID: 1097 RVA: 0x00011F20 File Offset: 0x00010F20
		public override FilterDecision Decide(LoggingEvent loggingEvent)
		{
			return FilterDecision.Deny;
		}
	}
}
