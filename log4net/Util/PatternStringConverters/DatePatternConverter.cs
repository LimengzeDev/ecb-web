using System;
using System.Globalization;
using System.IO;
using log4net.Core;
using log4net.DateFormatter;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000FA RID: 250
	internal class DatePatternConverter : PatternConverter, IOptionHandler
	{
		// Token: 0x06000793 RID: 1939 RVA: 0x0001E1B0 File Offset: 0x0001D1B0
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

		// Token: 0x06000794 RID: 1940 RVA: 0x0001E2A8 File Offset: 0x0001D2A8
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				this.m_dateFormatter.FormatDate(DateTime.Now, writer);
			}
			catch (Exception exception)
			{
				LogLog.Error(DatePatternConverter.declaringType, "Error occurred while converting date.", exception);
			}
		}

		// Token: 0x040002D6 RID: 726
		protected IDateFormatter m_dateFormatter;

		// Token: 0x040002D7 RID: 727
		private static readonly Type declaringType = typeof(DatePatternConverter);
	}
}
