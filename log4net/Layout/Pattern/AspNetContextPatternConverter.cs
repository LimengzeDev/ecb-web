using System;
using System.IO;
using System.Web;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000096 RID: 150
	internal sealed class AspNetContextPatternConverter : AspNetPatternLayoutConverter
	{
		// Token: 0x060004B2 RID: 1202 RVA: 0x000134E4 File Offset: 0x000124E4
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent, HttpContext httpContext)
		{
			if (this.Option != null)
			{
				PatternConverter.WriteObject(writer, loggingEvent.Repository, httpContext.Items[this.Option]);
			}
			else
			{
				PatternConverter.WriteObject(writer, loggingEvent.Repository, httpContext.Items);
			}
		}
	}
}
