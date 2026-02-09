using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000A4 RID: 164
	internal sealed class NdcPatternConverter : PatternLayoutConverter
	{
		// Token: 0x060004D3 RID: 1235 RVA: 0x00013BBC File Offset: 0x00012BBC
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			PatternConverter.WriteObject(writer, loggingEvent.Repository, loggingEvent.LookupProperty("NDC"));
		}
	}
}
