using System;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x020000B1 RID: 177
	public class RawUtcTimeStampLayout : IRawLayout
	{
		// Token: 0x060004F7 RID: 1271 RVA: 0x000140DC File Offset: 0x000130DC
		public virtual object Format(LoggingEvent loggingEvent)
		{
			return loggingEvent.TimeStamp.ToUniversalTime();
		}
	}
}
