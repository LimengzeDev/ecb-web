using System;
using log4net.Repository;

namespace log4net.Core
{
	// Token: 0x0200005E RID: 94
	public interface ILogger
	{
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002F9 RID: 761
		string Name { get; }

		// Token: 0x060002FA RID: 762
		void Log(Type callerStackBoundaryDeclaringType, Level level, object message, Exception exception);

		// Token: 0x060002FB RID: 763
		void Log(LoggingEvent logEvent);

		// Token: 0x060002FC RID: 764
		bool IsEnabledFor(Level level);

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002FD RID: 765
		ILoggerRepository Repository { get; }
	}
}
