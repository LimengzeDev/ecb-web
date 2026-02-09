using System;
using System.IO;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x02000104 RID: 260
	internal class UtcDatePatternConverter : DatePatternConverter
	{
		// Token: 0x060007B2 RID: 1970 RVA: 0x0001E9A4 File Offset: 0x0001D9A4
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				this.m_dateFormatter.FormatDate(DateTime.UtcNow, writer);
			}
			catch (Exception exception)
			{
				LogLog.Error(UtcDatePatternConverter.declaringType, "Error occurred while converting date.", exception);
			}
		}

		// Token: 0x040002E0 RID: 736
		private static readonly Type declaringType = typeof(UtcDatePatternConverter);
	}
}
