using System;
using System.Globalization;
using System.IO;
using log4net.Core;
using log4net.DateFormatter;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000099 RID: 153
	internal class DatePatternConverter : PatternLayoutConverter, IOptionHandler
	{
		// Token: 0x060004B8 RID: 1208 RVA: 0x00013664 File Offset: 0x00012664
		public void ActivateOptions()
		{
			string text = this.Option;
			if (text == null)
			{
				text = "ISO8601";
			}
			if (string.Compare(text, "ISO8601", true, CultureInfo.InvariantCulture) == 0)
			{
				this.m_dateFormatter = new Iso8601DateFormatter();
			}
			else if (string.Compare(text, "ABSOLUTE", true, CultureInfo.InvariantCulture) == 0)
			{
				this.m_dateFormatter = new AbsoluteTimeDateFormatter();
			}
			else if (string.Compare(text, "DATE", true, CultureInfo.InvariantCulture) == 0)
			{
				this.m_dateFormatter = new DateTimeDateFormatter();
			}
			else
			{
				try
				{
					this.m_dateFormatter = new SimpleDateFormatter(text);
				}
				catch (Exception exception)
				{
					LogLog.Error(DatePatternConverter.declaringType, "Could not instantiate SimpleDateFormatter with [" + text + "]", exception);
					this.m_dateFormatter = new Iso8601DateFormatter();
				}
			}
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0001375C File Offset: 0x0001275C
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			try
			{
				this.m_dateFormatter.FormatDate(loggingEvent.TimeStamp, writer);
			}
			catch (Exception exception)
			{
				LogLog.Error(DatePatternConverter.declaringType, "Error occurred while converting date.", exception);
			}
		}

		// Token: 0x04000208 RID: 520
		protected IDateFormatter m_dateFormatter;

		// Token: 0x04000209 RID: 521
		private static readonly Type declaringType = typeof(DatePatternConverter);
	}
}
