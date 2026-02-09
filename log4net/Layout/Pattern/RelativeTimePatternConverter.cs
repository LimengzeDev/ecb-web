using System;
using System.Globalization;
using System.IO;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000A6 RID: 166
	internal sealed class RelativeTimePatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004D7 RID: 1239 RVA: 0x00013C38 File Offset: 0x00012C38
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			writer.Write(RelativeTimePatternConverter.TimeDifferenceInMillis(LoggingEvent.StartTime, loggingEvent.TimeStamp).ToString(NumberFormatInfo.InvariantInfo));
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00013C6C File Offset: 0x00012C6C
		private static long TimeDifferenceInMillis(DateTime start, DateTime end)
		{
			return (long)(end.ToUniversalTime() - start.ToUniversalTime()).TotalMilliseconds;
		}
	}
}
