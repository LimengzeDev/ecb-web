using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace stdole
{
	// Token: 0x02000019 RID: 25
	internal sealed class FontEvents_EventProvider : FontEvents_Event, IDisposable
	{
		// Token: 0x060000A0 RID: 160 RVA: 0x00002150 File Offset: 0x00000350
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				10,
				16,
				246,
				78,
				136,
				175,
				208,
				17,
				152,
				70,
				0,
				192,
				79,
				194,
				153,
				147
			});
			this.m_ConnectionPointContainer.FindConnectionPoint(ref guid, out ucomiconnectionPoint);
			this.m_ConnectionPoint = (UCOMIConnectionPoint)ucomiconnectionPoint;
			this.m_aEventSinkHelpers = new ArrayList();
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00002264 File Offset: 0x00000464
		public void add_FontChanged(FontEvents_FontChangedEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				FontEvents_SinkHelper fontEvents_SinkHelper = new FontEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)fontEvents_SinkHelper, out dwCookie);
				fontEvents_SinkHelper.m_dwCookie = dwCookie;
				fontEvents_SinkHelper.m_FontChangedDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)fontEvents_SinkHelper);
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000022F4 File Offset: 0x000004F4
		public void remove_FontChanged(FontEvents_FontChangedEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					FontEvents_SinkHelper fontEvents_SinkHelper;
					for (;;)
					{
						fontEvents_SinkHelper = (FontEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (fontEvents_SinkHelper.m_FontChangedDelegate != null && ((fontEvents_SinkHelper.m_FontChangedDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_C4;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(fontEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_C4:;
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000023E4 File Offset: 0x000005E4
		public FontEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000240C File Offset: 0x0000060C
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
								FontEvents_SinkHelper fontEvents_SinkHelper = (FontEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(fontEvents_SinkHelper.m_dwCookie);
								num++;
							}
							while (num < count);
						}
					}
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000024C0 File Offset: 0x000006C0
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400001D RID: 29
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x0400001E RID: 30
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x0400001F RID: 31
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
