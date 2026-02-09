using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000280 RID: 640
	internal sealed class DocumentEvents_EventProvider : DocumentEvents_Event, IDisposable
	{
		// Token: 0x06001D0D RID: 7437 RVA: 0x0000B208 File Offset: 0x0000A208
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				246,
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

		// Token: 0x06001D0E RID: 7438 RVA: 0x0000B31C File Offset: 0x0000A31C
		public void add_Close(DocumentEvents_CloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents_SinkHelper documentEvents_SinkHelper = new DocumentEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents_SinkHelper, out dwCookie);
				documentEvents_SinkHelper.m_dwCookie = dwCookie;
				documentEvents_SinkHelper.m_CloseDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents_SinkHelper);
			}
		}

		// Token: 0x06001D0F RID: 7439 RVA: 0x0000B3AC File Offset: 0x0000A3AC
		public void remove_Close(DocumentEvents_CloseEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocumentEvents_SinkHelper documentEvents_SinkHelper;
					for (;;)
					{
						documentEvents_SinkHelper = (DocumentEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (documentEvents_SinkHelper.m_CloseDelegate != null && ((documentEvents_SinkHelper.m_CloseDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(documentEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06001D10 RID: 7440 RVA: 0x0000B4AC File Offset: 0x0000A4AC
		public void add_Open(DocumentEvents_OpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents_SinkHelper documentEvents_SinkHelper = new DocumentEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents_SinkHelper, out dwCookie);
				documentEvents_SinkHelper.m_dwCookie = dwCookie;
				documentEvents_SinkHelper.m_OpenDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents_SinkHelper);
			}
		}

		// Token: 0x06001D11 RID: 7441 RVA: 0x0000B53C File Offset: 0x0000A53C
		public void remove_Open(DocumentEvents_OpenEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocumentEvents_SinkHelper documentEvents_SinkHelper;
					for (;;)
					{
						documentEvents_SinkHelper = (DocumentEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (documentEvents_SinkHelper.m_OpenDelegate != null && ((documentEvents_SinkHelper.m_OpenDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(documentEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06001D12 RID: 7442 RVA: 0x0000B63C File Offset: 0x0000A63C
		public void add_New(DocumentEvents_NewEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocumentEvents_SinkHelper documentEvents_SinkHelper = new DocumentEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)documentEvents_SinkHelper, out dwCookie);
				documentEvents_SinkHelper.m_dwCookie = dwCookie;
				documentEvents_SinkHelper.m_NewDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)documentEvents_SinkHelper);
			}
		}

		// Token: 0x06001D13 RID: 7443 RVA: 0x0000B6CC File Offset: 0x0000A6CC
		public void remove_New(DocumentEvents_NewEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocumentEvents_SinkHelper documentEvents_SinkHelper;
					for (;;)
					{
						documentEvents_SinkHelper = (DocumentEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (documentEvents_SinkHelper.m_NewDelegate != null && ((documentEvents_SinkHelper.m_NewDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(documentEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06001D14 RID: 7444 RVA: 0x0000B7CC File Offset: 0x0000A7CC
		public DocumentEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x06001D15 RID: 7445 RVA: 0x0000B7F4 File Offset: 0x0000A7F4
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
								DocumentEvents_SinkHelper documentEvents_SinkHelper = (DocumentEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(documentEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06001D16 RID: 7446 RVA: 0x0000B8B8 File Offset: 0x0000A8B8
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000C47 RID: 3143
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000C48 RID: 3144
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000C49 RID: 3145
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
