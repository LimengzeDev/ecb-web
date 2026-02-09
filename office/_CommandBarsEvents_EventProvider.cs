using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Office.Core
{
	// Token: 0x02000210 RID: 528
	internal sealed class _CommandBarsEvents_EventProvider : _CommandBarsEvents_Event, IDisposable
	{
		// Token: 0x060011BC RID: 4540 RVA: 0x00002CA4 File Offset: 0x00001CA4
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				82,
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

		// Token: 0x060011BD RID: 4541 RVA: 0x00002DB8 File Offset: 0x00001DB8
		public void add_OnUpdate(_CommandBarsEvents_OnUpdateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_CommandBarsEvents_SinkHelper commandBarsEvents_SinkHelper = new _CommandBarsEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)commandBarsEvents_SinkHelper, out dwCookie);
				commandBarsEvents_SinkHelper.m_dwCookie = dwCookie;
				commandBarsEvents_SinkHelper.m_OnUpdateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)commandBarsEvents_SinkHelper);
			}
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x00002E48 File Offset: 0x00001E48
		public void remove_OnUpdate(_CommandBarsEvents_OnUpdateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						_CommandBarsEvents_SinkHelper commandBarsEvents_SinkHelper;
						for (;;)
						{
							commandBarsEvents_SinkHelper = (_CommandBarsEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (commandBarsEvents_SinkHelper.m_OnUpdateDelegate != null && ((commandBarsEvents_SinkHelper.m_OnUpdateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(commandBarsEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060011BF RID: 4543 RVA: 0x00002F58 File Offset: 0x00001F58
		public _CommandBarsEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x00002F80 File Offset: 0x00001F80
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
								_CommandBarsEvents_SinkHelper commandBarsEvents_SinkHelper = (_CommandBarsEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(commandBarsEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060011C1 RID: 4545 RVA: 0x00003044 File Offset: 0x00002044
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000B6D RID: 2925
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000B6E RID: 2926
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000B6F RID: 2927
		private IConnectionPoint m_ConnectionPoint;
	}
}
