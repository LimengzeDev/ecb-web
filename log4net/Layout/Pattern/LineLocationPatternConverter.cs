using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x0200009F RID: 159
	internal sealed class LineLocationPatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004C6 RID: 1222 RVA: 0x0001398B File Offset: 0x0001298B
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.LocationInformation.LineNumber);
		}
	}
}
