using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000060 RID: 96
	internal sealed class _dispCommandBarControlEvents_EventProvider : _dispCommandBarControlEvents_Event, IDisposable
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x00002CA8 File Offset: 0x00001CA8
		private void Init()
		{
			IConnectionPoint connectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				49,
				225,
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
			this.m_ConnectionPointContainer.FindConnectionPoint(ref guid, out connectionPoint);
			this.m_ConnectionPoint = (IConnectionPoint)connectionPoint;
			this.m_aEventSinkHelpers = new ArrayList();
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00002DBC File Offset: 0x00001DBC
		public void add_Click(_dispCommandBarControlEvents_ClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				_dispCommandBarControlEvents_SinkHelper dispCommandBarControlEvents_SinkHelper = new _dispCommandBarControlEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)dispCommandBarControlEvents_SinkHelper, out dwCookie);
				dispCommandBarControlEvents_SinkHelper.m_dwCookie = dwCookie;
				dispCommandBarControlEvents_SinkHelper.m_ClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)dispCommandBarControlEvents_SinkHelper);
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00002E4C File Offset: 0x00001E4C
		public void remove_Click(_dispCommandBarControlEvents_ClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_aEventSinkHelpers != null)
				{
					int count = this.m_aEventSinkHelpers.Count;
					int num = 0;
					if (0 < count)
					{
						_dispCommandBarControlEvents_SinkHelper dispCommandBarControlEvents_SinkHelper;
						for (;;)
						{
							dispCommandBarControlEvents_SinkHelper = (_dispCommandBarControlEvents_SinkHelper)this.m_aEventSinkHelpers[num];
							if (dispCommandBarControlEvents_SinkHelper.m_ClickDelegate != null && ((dispCommandBarControlEvents_SinkHelper.m_ClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
						this.m_ConnectionPoint.Unadvise(dispCommandBarControlEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060001F5 RID: 501 RVA: 0x00002F5C File Offset: 0x00001F5C
		public _dispCommandBarControlEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (IConnectionPointContainer)A_1;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00002F84 File Offset: 0x00001F84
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
								_dispCommandBarControlEvents_SinkHelper dispCommandBarControlEvents_SinkHelper = (_dispCommandBarControlEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(dispCommandBarControlEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x060001F7 RID: 503 RVA: 0x00003048 File Offset: 0x00002048
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400004B RID: 75
		private IConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x0400004C RID: 76
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x0400004D RID: 77
		private IConnectionPoint m_ConnectionPoint;
	}
}
