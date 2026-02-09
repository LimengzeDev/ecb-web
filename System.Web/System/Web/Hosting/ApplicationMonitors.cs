using System;

namespace System.Web.Hosting
{
	// Token: 0x02000782 RID: 1922
	public sealed class ApplicationMonitors
	{
		// Token: 0x17001B00 RID: 6912
		// (get) Token: 0x06005C44 RID: 23620 RVA: 0x0013F334 File Offset: 0x0013D534
		// (set) Token: 0x06005C45 RID: 23621 RVA: 0x0013F33C File Offset: 0x0013D53C
		public IApplicationMonitor MemoryMonitor
		{
			get
			{
				return this._memoryMonitor;
			}
			set
			{
				if (this._memoryMonitor != null && this._memoryMonitor != value)
				{
					this._memoryMonitor.Stop();
					this._memoryMonitor.Dispose();
				}
				this._memoryMonitor = value;
				if (this._memoryMonitor != null)
				{
					this._memoryMonitor.Start();
				}
			}
		}

		// Token: 0x06005C46 RID: 23622 RVA: 0x0013F38C File Offset: 0x0013D58C
		internal ApplicationMonitors()
		{
			this._memoryMonitor = new AspNetMemoryMonitor();
			this._memoryMonitor.Start();
			ApplicationMonitors.AppMonitorRegisteredObject obj = new ApplicationMonitors.AppMonitorRegisteredObject(this);
			HostingEnvironment.RegisterObject(obj);
		}

		// Token: 0x04003088 RID: 12424
		private IApplicationMonitor _memoryMonitor;

		// Token: 0x02000A4C RID: 2636
		private class AppMonitorRegisteredObject : IRegisteredObject
		{
			// Token: 0x06006EA4 RID: 28324 RVA: 0x00189EA4 File Offset: 0x001880A4
			public AppMonitorRegisteredObject(ApplicationMonitors appMonitors)
			{
				this._appMonitors = appMonitors;
			}

			// Token: 0x06006EA5 RID: 28325 RVA: 0x00189EB4 File Offset: 0x001880B4
			public void Stop(bool immediate)
			{
				if (this._appMonitors != null)
				{
					IApplicationMonitor memoryMonitor = this._appMonitors.MemoryMonitor;
					if (memoryMonitor != null)
					{
						memoryMonitor.Stop();
						memoryMonitor.Dispose();
					}
				}
				HostingEnvironment.UnregisterObject(this);
			}

			// Token: 0x04003B36 RID: 15158
			private ApplicationMonitors _appMonitors;
		}
	}
}
