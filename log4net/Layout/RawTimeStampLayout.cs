using System;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x020000B0 RID: 176
	public class RawTimeStampLayout : IRawLayout
	{
		// Token: 0x060004F5 RID: 1269 RVA: 0x000140B4 File Offset: 0x000130B4
		public virtual object Format(LoggingEvent loggingEvent)
		{
			return loggingEvent.TimeStamp;
		}
	}
}
