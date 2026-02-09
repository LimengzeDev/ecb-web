using System;
using System.IO;
using System.Web;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000094 RID: 148
	internal abstract class AspNetPatternLayoutConverter : PatternLayoutConverter
	{
		// Token: 0x060004AD RID: 1197 RVA: 0x00013420 File Offset: 0x00012420
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (HttpContext.Current == null)
			{
				writer.Write(SystemInfo.NotAvailableText);
			}
			else
			{
				this.Convert(writer, loggingEvent, HttpContext.Current);
			}
		}

		// Token: 0x060004AE RID: 1198
		protected abstract void Convert(TextWriter writer, LoggingEvent loggingEvent, HttpContext httpContext);
	}
}
