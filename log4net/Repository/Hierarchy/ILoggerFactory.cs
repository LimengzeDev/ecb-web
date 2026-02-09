using System;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x020000C8 RID: 200
	public interface ILoggerFactory
	{
		// Token: 0x060005C3 RID: 1475
		Logger CreateLogger(ILoggerRepository repository, string name);
	}
}
