using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000093 RID: 147
	internal sealed class AppDomainPatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004AB RID: 1195 RVA: 0x00013408 File Offset: 0x00012408
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.Domain);
		}
	}
}
