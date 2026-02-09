using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000276 RID: 630
	internal sealed class ApplicationEvents_EventProvider : ApplicationEvents_Event, IDisposable
	{
		// Token: 0x06001C1C RID: 7196 RVA: 0x00002644 File Offset: 0x00001644
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				247,
				9,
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

		// Token: 0x06001C1D RID: 7197 RVA: 0x00002758 File Offset: 0x00001758
		public ApplicationEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x06001C1E RID: 7198 RVA: 0x00002780 File Offset: 0x00001780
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
								ApplicationEvents_SinkHelper applicationEvents_SinkHelper = (ApplicationEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(applicationEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C1F RID: 7199 RVA: 0x00002844 File Offset: 0x00001844
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000BE9 RID: 3049
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000BEA RID: 3050
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000BEB RID: 3051
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
