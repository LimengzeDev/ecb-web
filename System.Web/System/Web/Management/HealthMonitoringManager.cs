using System;
using System.Threading;
using System.Web.Configuration;
using System.Web.Hosting;

namespace System.Web.Management
{
	// Token: 0x0200019F RID: 415
	internal class HealthMonitoringManager
	{
		// Token: 0x060015EB RID: 5611 RVA: 0x0004390C File Offset: 0x00041B0C
		internal static HealthMonitoringManager Manager()
		{
			if (HealthMonitoringManager.s_initing)
			{
				return null;
			}
			if (HealthMonitoringManager.s_inited)
			{
				return HealthMonitoringManager.s_manager;
			}
			object obj = HealthMonitoringManager.s_lockObject;
			lock (obj)
			{
				if (HealthMonitoringManager.s_inited)
				{
					return HealthMonitoringManager.s_manager;
				}
				try
				{
					HealthMonitoringManager.s_initing = true;
					HealthMonitoringManager.s_manager = new HealthMonitoringManager();
				}
				finally
				{
					HealthMonitoringManager.s_initing = false;
					HealthMonitoringManager.s_inited = true;
				}
			}
			return HealthMonitoringManager.s_manager;
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x060015EC RID: 5612 RVA: 0x0004399C File Offset: 0x00041B9C
		internal static bool Enabled
		{
			get
			{
				if (HostingEnvironment.InClientBuildManager)
				{
					return false;
				}
				HealthMonitoringManager healthMonitoringManager = HealthMonitoringManager.Manager();
				return healthMonitoringManager != null && healthMonitoringManager._enabled;
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x060015ED RID: 5613 RVA: 0x000439C3 File Offset: 0x00041BC3
		// (set) Token: 0x060015EE RID: 5614 RVA: 0x000439CA File Offset: 0x00041BCA
		internal static bool IsCacheDisposed
		{
			get
			{
				return HealthMonitoringManager.s_isCacheDisposed;
			}
			set
			{
				HealthMonitoringManager.s_isCacheDisposed = value;
			}
		}

		// Token: 0x060015EF RID: 5615 RVA: 0x000439D4 File Offset: 0x00041BD4
		internal static void StartHealthMonitoringHeartbeat()
		{
			HealthMonitoringManager healthMonitoringManager = HealthMonitoringManager.Manager();
			if (healthMonitoringManager == null)
			{
				return;
			}
			if (!healthMonitoringManager._enabled)
			{
				return;
			}
			healthMonitoringManager.StartHeartbeatTimer();
		}

		// Token: 0x060015F0 RID: 5616 RVA: 0x000439FA File Offset: 0x00041BFA
		private HealthMonitoringManager()
		{
			this._sectionHelper = HealthMonitoringSectionHelper.GetHelper();
			this._enabled = this._sectionHelper.Enabled;
			bool enabled = this._enabled;
		}

		// Token: 0x060015F1 RID: 5617 RVA: 0x00043A25 File Offset: 0x00041C25
		internal static void Shutdown()
		{
			WebEventManager.Shutdown();
			HealthMonitoringManager.Dispose();
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x00043A34 File Offset: 0x00041C34
		internal static void Dispose()
		{
			try
			{
				if (HealthMonitoringManager.s_heartbeatTimer != null)
				{
					HealthMonitoringManager.s_heartbeatTimer.Dispose();
					HealthMonitoringManager.s_heartbeatTimer = null;
				}
			}
			catch
			{
			}
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x00043A70 File Offset: 0x00041C70
		internal void HeartbeatCallback(object state)
		{
			WebBaseEvent.RaiseSystemEvent(null, 1005);
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x00043A80 File Offset: 0x00041C80
		internal void StartHeartbeatTimer()
		{
			TimeSpan heartbeatInterval = this._sectionHelper.HealthMonitoringSection.HeartbeatInterval;
			if (heartbeatInterval == TimeSpan.Zero)
			{
				return;
			}
			HealthMonitoringManager.s_heartbeatTimer = new Timer(new TimerCallback(this.HeartbeatCallback), null, TimeSpan.Zero, heartbeatInterval);
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x060015F5 RID: 5621 RVA: 0x00043ACC File Offset: 0x00041CCC
		internal static HealthMonitoringSectionHelper.ProviderInstances ProviderInstances
		{
			get
			{
				HealthMonitoringManager healthMonitoringManager = HealthMonitoringManager.Manager();
				if (healthMonitoringManager == null)
				{
					return null;
				}
				if (!healthMonitoringManager._enabled)
				{
					return null;
				}
				return healthMonitoringManager._sectionHelper._providerInstances;
			}
		}

		// Token: 0x0400166D RID: 5741
		internal HealthMonitoringSectionHelper _sectionHelper;

		// Token: 0x0400166E RID: 5742
		internal bool _enabled;

		// Token: 0x0400166F RID: 5743
		private static Timer s_heartbeatTimer = null;

		// Token: 0x04001670 RID: 5744
		private static HealthMonitoringManager s_manager = null;

		// Token: 0x04001671 RID: 5745
		private static bool s_inited = false;

		// Token: 0x04001672 RID: 5746
		private static bool s_initing = false;

		// Token: 0x04001673 RID: 5747
		private static object s_lockObject = new object();

		// Token: 0x04001674 RID: 5748
		private static bool s_isCacheDisposed = false;
	}
}
