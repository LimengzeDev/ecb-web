using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000A3 RID: 163
	internal sealed class MethodLocationPatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004D1 RID: 1233 RVA: 0x00013B9F File Offset: 0x00012B9F
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.LocationInformation.MethodName);
		}
	}
}
