using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x0200009B RID: 155
	internal sealed class FileLocationPatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004BE RID: 1214 RVA: 0x0001391C File Offset: 0x0001291C
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.LocationInformation.FileName);
		}
	}
}
