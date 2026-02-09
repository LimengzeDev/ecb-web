using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x0200009C RID: 156
	internal sealed class FullLocationPatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004C0 RID: 1216 RVA: 0x00013939 File Offset: 0x00012939
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.LocationInformation.FullInfo);
		}
	}
}
