using System;
using System.IO;
using System.Web;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000098 RID: 152
	internal sealed class AspNetSessionPatternConverter : AspNetPatternLayoutConverter
	{
		// Token: 0x060004B6 RID: 1206 RVA: 0x000135E4 File Offset: 0x000125E4
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent, HttpContext httpContext)
		{
			if (httpContext.Session != null)
			{
				if (this.Option != null)
				{
					PatternConverter.WriteObject(writer, loggingEvent.Repository, httpContext.Session.Contents[this.Option]);
				}
				else
				{
					PatternConverter.WriteObject(writer, loggingEvent.Repository, httpContext.Session);
				}
			}
			else
			{
				writer.Write(SystemInfo.NotAvailableText);
			}
		}
	}
}
