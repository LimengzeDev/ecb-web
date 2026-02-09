using System;
using System.IO;
using System.Web;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000095 RID: 149
	internal sealed class AspNetCachePatternConverter : AspNetPatternLayoutConverter
	{
		// Token: 0x060004B0 RID: 1200 RVA: 0x00013468 File Offset: 0x00012468
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent, HttpContext httpContext)
		{
			if (HttpRuntime.Cache != null)
			{
				if (this.Option != null)
				{
					PatternConverter.WriteObject(writer, loggingEvent.Repository, HttpRuntime.Cache[this.Option]);
				}
				else
				{
					PatternConverter.WriteObject(writer, loggingEvent.Repository, HttpRuntime.Cache.GetEnumerator());
				}
			}
			else
			{
				writer.Write(SystemInfo.NotAvailableText);
			}
		}
	}
}
