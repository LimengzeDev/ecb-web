using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000AC RID: 172
	internal class UtcDatePatternConverter : DatePatternConverter
	{
		// Token: 0x060004E8 RID: 1256 RVA: 0x00013F84 File Offset: 0x00012F84
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			try
			{
				this.m_dateFormatter.FormatDate(loggingEvent.TimeStamp.ToUniversalTime(), writer);
			}
			catch (Exception exception)
			{
				LogLog.Error(UtcDatePatternConverter.declaringType, "Error occurred while converting date.", exception);
			}
		}

		// Token: 0x04000210 RID: 528
		private static readonly Type declaringType = typeof(UtcDatePatternConverter);
	}
}
