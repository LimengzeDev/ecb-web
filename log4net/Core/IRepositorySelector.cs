using System;
using System.Reflection;
using log4net.Repository;

namespace log4net.Core
{
	// Token: 0x02000056 RID: 86
	public interface IRepositorySelector
	{
		// Token: 0x060002C5 RID: 709
		ILoggerRepository GetRepository(Assembly assembly);

		// Token: 0x060002C6 RID: 710
		ILoggerRepository GetRepository(string repositoryName);

		// Token: 0x060002C7 RID: 711
		ILoggerRepository CreateRepository(Assembly assembly, Type repositoryType);

		// Token: 0x060002C8 RID: 712
		ILoggerRepository CreateRepository(string repositoryName, Type repositoryType);

		// Token: 0x060002C9 RID: 713
		bool ExistsRepository(string repositoryName);

		// Token: 0x060002CA RID: 714
		ILoggerRepository[] GetAllRepositories();

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060002CB RID: 715
		// (remove) Token: 0x060002CC RID: 716
		event LoggerRepositoryCreationEventHandler LoggerRepositoryCreatedEvent;
	}
}
