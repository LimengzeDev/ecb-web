using System;
using log4net.Repository;

namespace log4net.Plugin
{
	// Token: 0x020000C4 RID: 196
	public abstract class PluginSkeleton : IPlugin
	{
		// Token: 0x060005B0 RID: 1456 RVA: 0x000165F4 File Offset: 0x000155F4
		protected PluginSkeleton(string name)
		{
			this.m_name = name;
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x00016608 File Offset: 0x00015608
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x00016620 File Offset: 0x00015620
		public virtual string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001662A File Offset: 0x0001562A
		public virtual void Attach(ILoggerRepository repository)
		{
			this.m_repository = repository;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00016634 File Offset: 0x00015634
		public virtual void Shutdown()
		{
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00016638 File Offset: 0x00015638
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x00016650 File Offset: 0x00015650
		protected virtual ILoggerRepository LoggerRepository
		{
			get
			{
				return this.m_repository;
			}
			set
			{
				this.m_repository = value;
			}
		}

		// Token: 0x04000246 RID: 582
		private string m_name;

		// Token: 0x04000247 RID: 583
		private ILoggerRepository m_repository;
	}
}
