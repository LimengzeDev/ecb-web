using System;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000A1 RID: 161
	internal sealed class LoggerPatternConverter : NamedPatternConverter
	{
		// Token: 0x060004CD RID: 1229 RVA: 0x00013B6C File Offset: 0x00012B6C
		protected override string GetFullyQualifiedName(LoggingEvent loggingEvent)
		{
			return loggingEvent.LoggerName;
		}
	}
}
