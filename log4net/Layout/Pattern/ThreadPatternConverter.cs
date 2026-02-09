using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000A9 RID: 169
	internal sealed class ThreadPatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004E2 RID: 1250 RVA: 0x00013F29 File Offset: 0x00012F29
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.ThreadName);
		}
	}
}
