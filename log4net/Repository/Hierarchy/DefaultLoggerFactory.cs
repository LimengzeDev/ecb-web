using System;
using log4net.Core;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x020000C9 RID: 201
	internal class DefaultLoggerFactory : ILoggerFactory
	{
		// Token: 0x060005C4 RID: 1476 RVA: 0x000167E4 File Offset: 0x000157E4
		internal DefaultLoggerFactory()
		{
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x000167F0 File Offset: 0x000157F0
		public Logger CreateLogger(ILoggerRepository repository, string name)
		{
			Logger result;
			if (name == null)
			{
				result = new RootLogger(repository.LevelMap.LookupWithDefault(Level.Debug));
			}
			else
			{
				result = new DefaultLoggerFactory.LoggerImpl(name);
			}
			return result;
		}

		// Token: 0x020000CB RID: 203
		internal sealed class LoggerImpl : Logger
		{
			// Token: 0x060005E1 RID: 1505 RVA: 0x00016FEE File Offset: 0x00015FEE
			internal LoggerImpl(string name) : base(name)
			{
			}
		}
	}
}
