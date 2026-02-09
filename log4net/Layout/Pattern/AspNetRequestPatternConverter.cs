using System;
using System.IO;
using System.Web;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000097 RID: 151
	internal sealed class AspNetRequestPatternConverter : AspNetPatternLayoutConverter
	{
		// Token: 0x060004B4 RID: 1204 RVA: 0x00013540 File Offset: 0x00012540
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent, HttpContext httpContext)
		{
			HttpRequest httpRequest = null;
			try
			{
				httpRequest = httpContext.Request;
			}
			catch (HttpException)
			{
			}
			if (httpRequest != null)
			{
				if (this.Option != null)
				{
					PatternConverter.WriteObject(writer, loggingEvent.Repository, httpContext.Request.Params[this.Option]);
				}
				else
				{
					PatternConverter.WriteObject(writer, loggingEvent.Repository, httpContext.Request.Params);
				}
			}
			else
			{
				writer.Write(SystemInfo.NotAvailableText);
			}
		}
	}
}
