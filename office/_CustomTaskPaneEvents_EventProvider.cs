using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Office.Core
{
	// Token: 0x02000214 RID: 532
	internal sealed class _CustomTaskPaneEvents_EventProvider : _CustomTaskPaneEvents_Event, IDisposable
	{
		// Token: 0x060011D0 RID: 4560 RVA: 0x000036EC File Offset: 0x000026EC
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				60,
				3,
				12,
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
			this.m_ConnectionPointContainer.FindConnectionPoint(ref guid, out connectionPoint);
			this.m_ConnectionPoint = (IConnectionPoint)connectionPoint;
			this.m_aEventSinkHelpers = new ArrayList();
		}

		// Token: 0x060011D1 RID: 4561 RVA: 0x00003800 File Offset: 0x00002800
		public void add_VisibleStateChange(_CustomTaskPaneEvents_VisibleStateChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_CustomTaskPaneEvents_SinkHelper customTaskPaneEvents_SinkHelper = new _CustomTaskPaneEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)customTaskPaneEvents_SinkHelper, out dwCookie);
				customTaskPaneEvents_SinkHelper.m_dwCookie = dwCookie;
				customTaskPaneEvents_SinkHelper.m_VisibleStateChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)customTaskPaneEvents_SinkHelper);
			}
		}

		// Token: 0x060011D2 RID: 4562 RVA: 0x00003890 File Offset: 0x00002890
		public void remove_VisibleStateChange(_CustomTaskPaneEvents_VisibleStateChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						_CustomTaskPaneEvents_SinkHelper customTaskPaneEvents_SinkHelper;
						for (;;)
						{
							customTaskPaneEvents_SinkHelper = (_CustomTaskPaneEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (customTaskPaneEvents_SinkHelper.m_VisibleStateChangeDelegate != null && ((customTaskPaneEvents_SinkHelper.m_VisibleStateChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
							{
								break;
							}
							num++;
							if (num >= count)
							{
								goto IL_E1;
							}
						}
						this.m_aEventSinkHelpers.RemoveAt(num);
						this.m_ConnectionPoint.Unadvise(customTaskPaneEvents_SinkHelper.m_dwCookie);
						if (count <= 1)
						{
							Marshal.ReleaseComObject(this.m_ConnectionPoint);
							this.m_ConnectionPoint = null;
							this.m_aEventSinkHelpers = null;
						}
					}
				}
				IL_E1:;
			}
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x000039A0 File Offset: 0x000029A0
		public void add_DockPositionStateChange(_CustomTaskPaneEvents_DockPositionStateChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_CustomTaskPaneEvents_SinkHelper customTaskPaneEvents_SinkHelper = new _CustomTaskPaneEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)customTaskPaneEvents_SinkHelper, out dwCookie);
				customTaskPaneEvents_SinkHelper.m_dwCookie = dwCookie;
				customTaskPaneEvents_SinkHelper.m_DockPositionStateChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)customTaskPaneEvents_SinkHelper);
			}
		}

		// Token: 0x060011D4 RID: 4564 RVA: 0x00003A30 File Offset: 0x00002A30
		public void remove_DockPositionStateChange(_CustomTaskPaneEvents_DockPositionStateChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						_CustomTaskPaneEvents_SinkHelper customTaskPaneEvents_SinkHelper;
						for (;;)
						{
							customTaskPaneEvents_SinkHelper = (_CustomTaskPaneEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (customTaskPaneEvents_SinkHelper.m_DockPositionStateChangeDelegate != null && ((customTaskPaneEvents_SinkHelper.m_DockPositionStateChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
							{
								break;
							}
							num++;
							if (num >= count)
							{
								goto IL_E1;
							}
						}
						this.m_aEventSinkHelpers.RemoveAt(num);
						this.m_ConnectionPoint.Unadvise(customTaskPaneEvents_SinkHelper.m_dwCookie);
						if (count <= 1)
						{
							Marshal.ReleaseComObject(this.m_ConnectionPoint);
							this.m_ConnectionPoint = null;
							this.m_aEventSinkHelpers = null;
						}
					}
				}
				IL_E1:;
			}
		}

		// Token: 0x060011D5 RID: 4565 RVA: 0x00003B40 File Offset: 0x00002B40
		public _CustomTaskPaneEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060011D6 RID: 4566 RVA: 0x00003B68 File Offset: 0x00002B68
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
								_CustomTaskPaneEvents_SinkHelper customTaskPaneEvents_SinkHelper = (_CustomTaskPaneEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(customTaskPaneEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060011D7 RID: 4567 RVA: 0x00003C2C File Offset: 0x00002C2C
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000B79 RID: 2937
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000B7A RID: 2938
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000B7B RID: 2939
		private IConnectionPoint m_ConnectionPoint;
	}
}
