using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x0200008E RID: 142
	public class ExceptionLayout : LayoutSkeleton
	{
		// Token: 0x06000490 RID: 1168 RVA: 0x00012EFC File Offset: 0x00011EFC
		public ExceptionLayout()
		{
			this.IgnoresException = false;
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00012F0F File Offset: 0x00011F0F
		public override void ActivateOptions()
		{
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00012F14 File Offset: 0x00011F14
		public override void Format(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			writer.Write(loggingEvent.GetExceptionString());
		}
	}
}
