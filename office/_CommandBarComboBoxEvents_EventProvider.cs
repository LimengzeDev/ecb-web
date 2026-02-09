using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Office.Core
{
	// Token: 0x02000216 RID: 534
	internal sealed class _CommandBarComboBoxEvents_EventProvider : _CommandBarComboBoxEvents_Event, IDisposable
	{
		// Token: 0x060011DA RID: 4570 RVA: 0x00003CAC File Offset: 0x00002CAC
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				84,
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

		// Token: 0x060011DB RID: 4571 RVA: 0x00003DC0 File Offset: 0x00002DC0
		public void add_Change(_CommandBarComboBoxEvents_ChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_CommandBarComboBoxEvents_SinkHelper commandBarComboBoxEvents_SinkHelper = new _CommandBarComboBoxEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)commandBarComboBoxEvents_SinkHelper, out dwCookie);
				commandBarComboBoxEvents_SinkHelper.m_dwCookie = dwCookie;
				commandBarComboBoxEvents_SinkHelper.m_ChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)commandBarComboBoxEvents_SinkHelper);
			}
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x00003E50 File Offset: 0x00002E50
		public void remove_Change(_CommandBarComboBoxEvents_ChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						_CommandBarComboBoxEvents_SinkHelper commandBarComboBoxEvents_SinkHelper;
						for (;;)
						{
							commandBarComboBoxEvents_SinkHelper = (_CommandBarComboBoxEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (commandBarComboBoxEvents_SinkHelper.m_ChangeDelegate != null && ((commandBarComboBoxEvents_SinkHelper.m_ChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(commandBarComboBoxEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060011DD RID: 4573 RVA: 0x00003F60 File Offset: 0x00002F60
		public _CommandBarComboBoxEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x00003F88 File Offset: 0x00002F88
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
								_CommandBarComboBoxEvents_SinkHelper commandBarComboBoxEvents_SinkHelper = (_CommandBarComboBoxEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(commandBarComboBoxEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060011DF RID: 4575 RVA: 0x0000404C File Offset: 0x0000304C
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000B7E RID: 2942
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000B7F RID: 2943
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000B80 RID: 2944
		private IConnectionPoint m_ConnectionPoint;
	}
}
