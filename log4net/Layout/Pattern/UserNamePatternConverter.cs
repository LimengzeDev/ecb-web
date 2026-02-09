using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000AB RID: 171
	internal sealed class UserNamePatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004E6 RID: 1254 RVA: 0x00013F69 File Offset: 0x00012F69
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(loggingEvent.UserName);
		}
	}
}
