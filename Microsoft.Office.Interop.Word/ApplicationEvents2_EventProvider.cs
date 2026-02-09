using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200027A RID: 634
	internal sealed class ApplicationEvents2_EventProvider : ApplicationEvents2_Event, IDisposable
	{
		// Token: 0x06001C7B RID: 7291 RVA: 0x00005900 File Offset: 0x00004900
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				254,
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

		// Token: 0x06001C7C RID: 7292 RVA: 0x00005A14 File Offset: 0x00004A14
		public void add_WindowBeforeDoubleClick(ApplicationEvents2_WindowBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_WindowBeforeDoubleClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x00005AA4 File Offset: 0x00004AA4
		public void remove_WindowBeforeDoubleClick(ApplicationEvents2_WindowBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
					for (;;)
					{
						applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents2_SinkHelper.m_WindowBeforeDoubleClickDelegate != null && ((applicationEvents2_SinkHelper.m_WindowBeforeDoubleClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C7E RID: 7294 RVA: 0x00005BA4 File Offset: 0x00004BA4
		public void add_WindowBeforeRightClick(ApplicationEvents2_WindowBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_WindowBeforeRightClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x00005C34 File Offset: 0x00004C34
		public void remove_WindowBeforeRightClick(ApplicationEvents2_WindowBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
					for (;;)
					{
						applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents2_SinkHelper.m_WindowBeforeRightClickDelegate != null && ((applicationEvents2_SinkHelper.m_WindowBeforeRightClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C80 RID: 7296 RVA: 0x00005D34 File Offset: 0x00004D34
		public void add_WindowSelectionChange(ApplicationEvents2_WindowSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_WindowSelectionChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06001C81 RID: 7297 RVA: 0x00005DC4 File Offset: 0x00004DC4
		public void remove_WindowSelectionChange(ApplicationEvents2_WindowSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
					for (;;)
					{
						applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents2_SinkHelper.m_WindowSelectionChangeDelegate != null && ((applicationEvents2_SinkHelper.m_WindowSelectionChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C82 RID: 7298 RVA: 0x00005EC4 File Offset: 0x00004EC4
		public void add_WindowDeactivate(ApplicationEvents2_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_WindowDeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x00005F54 File Offset: 0x00004F54
		public void remove_WindowDeactivate(ApplicationEvents2_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
					for (;;)
					{
						applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents2_SinkHelper.m_WindowDeactivateDelegate != null && ((applicationEvents2_SinkHelper.m_WindowDeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C84 RID: 7300 RVA: 0x00006054 File Offset: 0x00005054
		public void add_WindowActivate(ApplicationEvents2_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_WindowActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06001C85 RID: 7301 RVA: 0x000060E4 File Offset: 0x000050E4
		public void remove_WindowActivate(ApplicationEvents2_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
					for (;;)
					{
						applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents2_SinkHelper.m_WindowActivateDelegate != null && ((applicationEvents2_SinkHelper.m_WindowActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C86 RID: 7302 RVA: 0x000061E4 File Offset: 0x000051E4
		public void add_NewDocument(ApplicationEvents2_NewDocumentEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_NewDocumentDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x00006274 File Offset: 0x00005274
		public void remove_NewDocument(ApplicationEvents2_NewDocumentEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
					for (;;)
					{
						applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents2_SinkHelper.m_NewDocumentDelegate != null && ((applicationEvents2_SinkHelper.m_NewDocumentDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C88 RID: 7304 RVA: 0x00006374 File Offset: 0x00005374
		public void add_DocumentBeforeSave(ApplicationEvents2_DocumentBeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_DocumentBeforeSaveDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x00006404 File Offset: 0x00005404
		public void remove_DocumentBeforeSave(ApplicationEvents2_DocumentBeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
					for (;;)
					{
						applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents2_SinkHelper.m_DocumentBeforeSaveDelegate != null && ((applicationEvents2_SinkHelper.m_DocumentBeforeSaveDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C8A RID: 7306 RVA: 0x00006504 File Offset: 0x00005504
		public void add_DocumentBeforePrint(ApplicationEvents2_DocumentBeforePrintEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_DocumentBeforePrintDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x00006594 File Offset: 0x00005594
		public void remove_DocumentBeforePrint(ApplicationEvents2_DocumentBeforePrintEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
					for (;;)
					{
						applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents2_SinkHelper.m_DocumentBeforePrintDelegate != null && ((applicationEvents2_SinkHelper.m_DocumentBeforePrintDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C8C RID: 7308 RVA: 0x00006694 File Offset: 0x00005694
		public void add_DocumentBeforeClose(ApplicationEvents2_DocumentBeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_DocumentBeforeCloseDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x00006724 File Offset: 0x00005724
		public void remove_DocumentBeforeClose(ApplicationEvents2_DocumentBeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
					for (;;)
					{
						applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents2_SinkHelper.m_DocumentBeforeCloseDelegate != null && ((applicationEvents2_SinkHelper.m_DocumentBeforeCloseDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C8E RID: 7310 RVA: 0x00006824 File Offset: 0x00005824
		public void add_DocumentOpen(ApplicationEvents2_DocumentOpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_DocumentOpenDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x000068B4 File Offset: 0x000058B4
		public void remove_DocumentOpen(ApplicationEvents2_DocumentOpenEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
					for (;;)
					{
						applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents2_SinkHelper.m_DocumentOpenDelegate != null && ((applicationEvents2_SinkHelper.m_DocumentOpenDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C90 RID: 7312 RVA: 0x000069B4 File Offset: 0x000059B4
		public void add_DocumentChange(ApplicationEvents2_DocumentChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_DocumentChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06001C91 RID: 7313 RVA: 0x00006A44 File Offset: 0x00005A44
		public void remove_DocumentChange(ApplicationEvents2_DocumentChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
					for (;;)
					{
						applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents2_SinkHelper.m_DocumentChangeDelegate != null && ((applicationEvents2_SinkHelper.m_DocumentChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C92 RID: 7314 RVA: 0x00006B44 File Offset: 0x00005B44
		public void add_Quit(ApplicationEvents2_QuitEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_QuitDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x00006BD4 File Offset: 0x00005BD4
		public void remove_Quit(ApplicationEvents2_QuitEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
					for (;;)
					{
						applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents2_SinkHelper.m_QuitDelegate != null && ((applicationEvents2_SinkHelper.m_QuitDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C94 RID: 7316 RVA: 0x00006CD4 File Offset: 0x00005CD4
		public void add_Startup(ApplicationEvents2_StartupEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = new ApplicationEvents2_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)applicationEvents2_SinkHelper, out dwCookie);
				applicationEvents2_SinkHelper.m_dwCookie = dwCookie;
				applicationEvents2_SinkHelper.m_StartupDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)applicationEvents2_SinkHelper);
			}
		}

		// Token: 0x06001C95 RID: 7317 RVA: 0x00006D64 File Offset: 0x00005D64
		public void remove_Startup(ApplicationEvents2_StartupEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper;
					for (;;)
					{
						applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
						if (applicationEvents2_SinkHelper.m_StartupDelegate != null && ((applicationEvents2_SinkHelper.m_StartupDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C96 RID: 7318 RVA: 0x00006E64 File Offset: 0x00005E64
		public ApplicationEvents2_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x06001C97 RID: 7319 RVA: 0x00006E8C File Offset: 0x00005E8C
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
								ApplicationEvents2_SinkHelper applicationEvents2_SinkHelper = (ApplicationEvents2_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(applicationEvents2_SinkHelper.m_dwCookie);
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

		// Token: 0x06001C98 RID: 7320 RVA: 0x00006F50 File Offset: 0x00005F50
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000C16 RID: 3094
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x04000C17 RID: 3095
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000C18 RID: 3096
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
