using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000314 RID: 788
	internal sealed class RefreshEvents_EventProvider : RefreshEvents_Event, IDisposable
	{
		// Token: 0x06003EE3 RID: 16099 RVA: 0x00003344 File Offset: 0x00002344
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				27,
				68,
				2,
				0,
				0,
				0,
				0,
				0,
				192,
				0,
				0,
				0,
				0,
				0,
				0,
				70
			});
			this.m_ConnectionPointContainer.FindConnectionPoint(ref guid, out ucomiconnectionPoint);
			this.m_ConnectionPoint = (UCOMIConnectionPoint)ucomiconnectionPoint;
			this.m_aEventSinkHelpers = new ArrayList();
		}

		// Token: 0x06003EE4 RID: 16100 RVA: 0x00003458 File Offset: 0x00002458
		public void add_AfterRefresh(RefreshEvents_AfterRefreshEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				RefreshEvents_SinkHelper refreshEvents_SinkHelper = new RefreshEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)refreshEvents_SinkHelper, out dwCookie);
				refreshEvents_SinkHelper.m_dwCookie = dwCookie;
				refreshEvents_SinkHelper.m_AfterRefreshDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)refreshEvents_SinkHelper);
			}
		}

		// Token: 0x06003EE5 RID: 16101 RVA: 0x000034E8 File Offset: 0x000024E8
		public void remove_AfterRefresh(RefreshEvents_AfterRefreshEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					RefreshEvents_SinkHelper refreshEvents_SinkHelper;
					for (;;)
					{
						refreshEvents_SinkHelper = (RefreshEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (refreshEvents_SinkHelper.m_AfterRefreshDelegate != null && ((refreshEvents_SinkHelper.m_AfterRefreshDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(refreshEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06003EE6 RID: 16102 RVA: 0x000035E8 File Offset: 0x000025E8
		public void add_BeforeRefresh(RefreshEvents_BeforeRefreshEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				RefreshEvents_SinkHelper refreshEvents_SinkHelper = new RefreshEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)refreshEvents_SinkHelper, out dwCookie);
				refreshEvents_SinkHelper.m_dwCookie = dwCookie;
				refreshEvents_SinkHelper.m_BeforeRefreshDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)refreshEvents_SinkHelper);
			}
		}

		// Token: 0x06003EE7 RID: 16103 RVA: 0x00003678 File Offset: 0x00002678
		public void remove_BeforeRefresh(RefreshEvents_BeforeRefreshEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					RefreshEvents_SinkHelper refreshEvents_SinkHelper;
					for (;;)
					{
						refreshEvents_SinkHelper = (RefreshEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (refreshEvents_SinkHelper.m_BeforeRefreshDelegate != null && ((refreshEvents_SinkHelper.m_BeforeRefreshDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(refreshEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x06003EE8 RID: 16104 RVA: 0x00003778 File Offset: 0x00002778
		public RefreshEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x06003EE9 RID: 16105 RVA: 0x000037A0 File Offset: 0x000027A0
		public override void Finalize()
		{
			lock (this)
			{
				try
				{
					if (this.m_ConnectionPoint != null)
					{
						int count = this.m_aEventSinkHelpers.Count;
						int num = 0;
						if (0 < count)
						{
							do
							{
								RefreshEvents_SinkHelper refreshEvents_SinkHelper = (RefreshEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(refreshEvents_SinkHelper.m_dwCookie);
								num++;
							}
							while (num < count);
						}
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
					}
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x06003EEA RID: 16106 RVA: 0x00003864 File Offset: 0x00002864
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x040006DC RID: 1756
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x040006DD RID: 1757
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x040006DE RID: 1758
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
