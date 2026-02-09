using System;
using log4net.Core;

namespace log4net.Filter
{
	// Token: 0x0200007E RID: 126
	public interface IFilter : IOptionHandler
	{
		// Token: 0x06000440 RID: 1088
		FilterDecision Decide(LoggingEvent loggingEvent);

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000441 RID: 1089
		// (set) Token: 0x06000442 RID: 1090
		IFilter Next { get; set; }
	}
}
