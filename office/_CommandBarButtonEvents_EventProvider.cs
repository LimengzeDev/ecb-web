using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Office.Core
{
	// Token: 0x0200020C RID: 524
	internal sealed class _CommandBarButtonEvents_EventProvider : _CommandBarButtonEvents_Event, IDisposable
	{
		// Token: 0x060011A6 RID: 4518 RVA: 0x000020B4 File Offset: 0x000010B4
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				81,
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

		// Token: 0x060011A7 RID: 4519 RVA: 0x000021C8 File Offset: 0x000011C8
		public void add_Click(_CommandBarButtonEvents_ClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_CommandBarButtonEvents_SinkHelper commandBarButtonEvents_SinkHelper = new _CommandBarButtonEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)commandBarButtonEvents_SinkHelper, out dwCookie);
				commandBarButtonEvents_SinkHelper.m_dwCookie = dwCookie;
				commandBarButtonEvents_SinkHelper.m_ClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)commandBarButtonEvents_SinkHelper);
			}
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x00002258 File Offset: 0x00001258
		public void remove_Click(_CommandBarButtonEvents_ClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						_CommandBarButtonEvents_SinkHelper commandBarButtonEvents_SinkHelper;
						for (;;)
						{
							commandBarButtonEvents_SinkHelper = (_CommandBarButtonEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (commandBarButtonEvents_SinkHelper.m_ClickDelegate != null && ((commandBarButtonEvents_SinkHelper.m_ClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(commandBarButtonEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060011A9 RID: 4521 RVA: 0x00002368 File Offset: 0x00001368
		public _CommandBarButtonEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x00002390 File Offset: 0x00001390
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
								_CommandBarButtonEvents_SinkHelper commandBarButtonEvents_SinkHelper = (_CommandBarButtonEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(commandBarButtonEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060011AB RID: 4523 RVA: 0x00002454 File Offset: 0x00001454
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000B61 RID: 2913
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000B62 RID: 2914
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000B63 RID: 2915
		private IConnectionPoint m_ConnectionPoint;
	}
}
