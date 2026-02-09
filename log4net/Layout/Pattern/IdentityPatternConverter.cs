using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x0200009D RID: 157
	internal sealed class IdentityPatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004C2 RID: 1218 RVA: 0x00013956 File Offset: 0x00012956
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.Identity);
		}
	}
}
