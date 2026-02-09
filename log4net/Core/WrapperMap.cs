using System;
using System.Collections;
using log4net.Repository;

namespace log4net.Core
{
	// Token: 0x02000078 RID: 120
	public class WrapperMap
	{
		// Token: 0x0600042F RID: 1071 RVA: 0x00011944 File Offset: 0x00010944
		public WrapperMap(WrapperCreationHandler createWrapperHandler)
		{
			this.m_createWrapperHandler = createWrapperHandler;
			this.m_shutdownHandler = new LoggerRepositoryShutdownEventHandler(this.ILoggerRepository_Shutdown);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00011974 File Offset: 0x00010974
		public virtual ILoggerWrapper GetWrapper(ILogger logger)
		{
			ILoggerWrapper result;
			if (logger == null)
			{
				result = null;
			}
			else
			{
				lock (this)
				{
					Hashtable hashtable = (Hashtable)this.m_repositories[logger.Repository];
					if (hashtable == null)
					{
						hashtable = new Hashtable();
						this.m_repositories[logger.Repository] = hashtable;
						logger.Repository.ShutdownEvent += this.m_shutdownHandler;
					}
					ILoggerWrapper loggerWrapper = hashtable[logger] as ILoggerWrapper;
					if (loggerWrapper == null)
					{
						loggerWrapper = this.CreateNewWrapperObject(logger);
						hashtable[logger] = loggerWrapper;
					}
					result = loggerWrapper;
				}
			}
			return result;
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x00011A50 File Offset: 0x00010A50
		protected Hashtable Repositories
		{
			get
			{
				return this.m_repositories;
			}
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00011A68 File Offset: 0x00010A68
		protected virtual ILoggerWrapper CreateNewWrapperObject(ILogger logger)
		{
			ILoggerWrapper result;
			if (this.m_createWrapperHandler != null)
			{
				result = this.m_createWrapperHandler(logger);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00011A98 File Offset: 0x00010A98
		protected virtual void RepositoryShutdown(ILoggerRepository repository)
		{
			lock (this)
			{
				this.m_repositories.Remove(repository);
				repository.ShutdownEvent -= this.m_shutdownHandler;
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00011AF4 File Offset: 0x00010AF4
		private void ILoggerRepository_Shutdown(object sender, EventArgs e)
		{
			ILoggerRepository loggerRepository = sender as ILoggerRepository;
			if (loggerRepository != null)
			{
				this.RepositoryShutdown(loggerRepository);
			}
		}

		// Token: 0x040001D4 RID: 468
		private readonly Hashtable m_repositories = new Hashtable();

		// Token: 0x040001D5 RID: 469
		private readonly WrapperCreationHandler m_createWrapperHandler;

		// Token: 0x040001D6 RID: 470
		private readonly LoggerRepositoryShutdownEventHandler m_shutdownHandler;
	}
}
