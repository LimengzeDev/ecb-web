using System;
using log4net.Appender;

namespace log4net.Repository
{
	// Token: 0x020000D0 RID: 208
	public interface IBasicRepositoryConfigurator
	{
		// Token: 0x06000629 RID: 1577
		void Configure(IAppender appender);

		// Token: 0x0600062A RID: 1578
		void Configure(params IAppender[] appenders);
	}
}
