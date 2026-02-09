using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000274 RID: 628
	internal sealed class OCXEvents_EventProvider : OCXEvents_Event, IDisposable
	{
		// Token: 0x06001C13 RID: 7187 RVA: 0x000020E0 File Offset: 0x000010E0
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				243,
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

		// Token: 0x06001C14 RID: 7188 RVA: 0x000021F4 File Offset: 0x000011F4
		public void add_LostFocus(OCXEvents_LostFocusEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				OCXEvents_SinkHelper ocxevents_SinkHelper = new OCXEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)ocxevents_SinkHelper, out dwCookie);
				ocxevents_SinkHelper.m_dwCookie = dwCookie;
				ocxevents_SinkHelper.m_LostFocusDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)ocxevents_SinkHelper);
			}
		}

		// Token: 0x06001C15 RID: 7189 RVA: 0x00002284 File Offset: 0x00001284
		public void remove_LostFocus(OCXEvents_LostFocusEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					OCXEvents_SinkHelper ocxevents_SinkHelper;
					for (;;)
					{
						ocxevents_SinkHelper = (OCXEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (ocxevents_SinkHelper.m_LostFocusDelegate != null && ((ocxevents_SinkHelper.m_LostFocusDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(ocxevents_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C16 RID: 7190 RVA: 0x00002384 File Offset: 0x00001384
		public void add_GotFocus(OCXEvents_GotFocusEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				OCXEvents_SinkHelper ocxevents_SinkHelper = new OCXEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)ocxevents_SinkHelper, out dwCookie);
				ocxevents_SinkHelper.m_dwCookie = dwCookie;
				ocxevents_SinkHelper.m_GotFocusDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)ocxevents_SinkHelper);
			}
		}

		// Token: 0x06001C17 RID: 7191 RVA: 0x00002414 File Offset: 0x00001414
		public void remove_GotFocus(OCXEvents_GotFocusEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					OCXEvents_SinkHelper ocxevents_SinkHelper;
					for (;;)
					{
						ocxevents_SinkHelper = (OCXEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (ocxevents_SinkHelper.m_GotFocusDelegate != null && ((ocxevents_SinkHelper.m_GotFocusDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(ocxevents_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C18 RID: 7192 RVA: 0x00002514 File Offset: 0x00001514
		public OCXEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x06001C19 RID: 7193 RVA: 0x0000253C File Offset: 0x0000153C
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
								OCXEvents_SinkHelper ocxevents_SinkHelper = (OCXEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(ocxevents_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C1A RID: 7194 RVA: 0x00002600 File Offset: 0x00001600
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000BE5 RID: 3045
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000BE6 RID: 3046
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000BE7 RID: 3047
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
