using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200031C RID: 796
	internal sealed class OLEObjectEvents_EventProvider : OLEObjectEvents_Event, IDisposable
	{
		// Token: 0x06003FCF RID: 16335 RVA: 0x0000BDF8 File Offset: 0x0000ADF8
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				16,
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

		// Token: 0x06003FD0 RID: 16336 RVA: 0x0000BF0C File Offset: 0x0000AF0C
		public void add_LostFocus(OLEObjectEvents_LostFocusEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				OLEObjectEvents_SinkHelper oleobjectEvents_SinkHelper = new OLEObjectEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)oleobjectEvents_SinkHelper, out dwCookie);
				oleobjectEvents_SinkHelper.m_dwCookie = dwCookie;
				oleobjectEvents_SinkHelper.m_LostFocusDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)oleobjectEvents_SinkHelper);
			}
		}

		// Token: 0x06003FD1 RID: 16337 RVA: 0x0000BF9C File Offset: 0x0000AF9C
		public void remove_LostFocus(OLEObjectEvents_LostFocusEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					OLEObjectEvents_SinkHelper oleobjectEvents_SinkHelper;
					for (;;)
					{
						oleobjectEvents_SinkHelper = (OLEObjectEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (oleobjectEvents_SinkHelper.m_LostFocusDelegate != null && ((oleobjectEvents_SinkHelper.m_LostFocusDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(oleobjectEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FD2 RID: 16338 RVA: 0x0000C09C File Offset: 0x0000B09C
		public void add_GotFocus(OLEObjectEvents_GotFocusEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				OLEObjectEvents_SinkHelper oleobjectEvents_SinkHelper = new OLEObjectEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)oleobjectEvents_SinkHelper, out dwCookie);
				oleobjectEvents_SinkHelper.m_dwCookie = dwCookie;
				oleobjectEvents_SinkHelper.m_GotFocusDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)oleobjectEvents_SinkHelper);
			}
		}

		// Token: 0x06003FD3 RID: 16339 RVA: 0x0000C12C File Offset: 0x0000B12C
		public void remove_GotFocus(OLEObjectEvents_GotFocusEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					OLEObjectEvents_SinkHelper oleobjectEvents_SinkHelper;
					for (;;)
					{
						oleobjectEvents_SinkHelper = (OLEObjectEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (oleobjectEvents_SinkHelper.m_GotFocusDelegate != null && ((oleobjectEvents_SinkHelper.m_GotFocusDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(oleobjectEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FD4 RID: 16340 RVA: 0x0000C22C File Offset: 0x0000B22C
		public OLEObjectEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x06003FD5 RID: 16341 RVA: 0x0000C254 File Offset: 0x0000B254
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
								OLEObjectEvents_SinkHelper oleobjectEvents_SinkHelper = (OLEObjectEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(oleobjectEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FD6 RID: 16342 RVA: 0x0000C318 File Offset: 0x0000B318
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000734 RID: 1844
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000735 RID: 1845
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000736 RID: 1846
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
