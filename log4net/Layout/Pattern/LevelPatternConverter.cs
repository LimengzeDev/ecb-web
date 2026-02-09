using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x0200009E RID: 158
	internal sealed class LevelPatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004C4 RID: 1220 RVA: 0x0001396E File Offset: 0x0001296E
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.Level.DisplayName);
		}
	}
}
