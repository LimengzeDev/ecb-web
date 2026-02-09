using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000A2 RID: 162
	internal sealed class MessagePatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004CF RID: 1231 RVA: 0x00013B8C File Offset: 0x00012B8C
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			loggingEvent.WriteRenderedMessage(writer);
		}
	}
}
