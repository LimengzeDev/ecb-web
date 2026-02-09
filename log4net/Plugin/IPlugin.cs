using System;
using log4net.Repository;

namespace log4net.Plugin
{
	// Token: 0x020000BD RID: 189
	public interface IPlugin
	{
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600055E RID: 1374
		string Name { get; }

		// Token: 0x0600055F RID: 1375
		void Attach(ILoggerRepository repository);

		// Token: 0x06000560 RID: 1376
		void Shutdown();
	}
}
