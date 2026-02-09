using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200031A RID: 794
	internal sealed class WorkbookEvents_EventProvider : WorkbookEvents_Event, IDisposable
	{
		// Token: 0x06003F90 RID: 16272 RVA: 0x00008F88 File Offset: 0x00007F88
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				18,
				68,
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

		// Token: 0x06003F91 RID: 16273 RVA: 0x0000909C File Offset: 0x0000809C
		public void add_AfterXmlExport(WorkbookEvents_AfterXmlExportEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_AfterXmlExportDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003F92 RID: 16274 RVA: 0x0000912C File Offset: 0x0000812C
		public void remove_AfterXmlExport(WorkbookEvents_AfterXmlExportEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_AfterXmlExportDelegate != null && ((workbookEvents_SinkHelper.m_AfterXmlExportDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F93 RID: 16275 RVA: 0x0000922C File Offset: 0x0000822C
		public void add_BeforeXmlExport(WorkbookEvents_BeforeXmlExportEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_BeforeXmlExportDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003F94 RID: 16276 RVA: 0x000092BC File Offset: 0x000082BC
		public void remove_BeforeXmlExport(WorkbookEvents_BeforeXmlExportEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_BeforeXmlExportDelegate != null && ((workbookEvents_SinkHelper.m_BeforeXmlExportDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F95 RID: 16277 RVA: 0x000093BC File Offset: 0x000083BC
		public void add_AfterXmlImport(WorkbookEvents_AfterXmlImportEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_AfterXmlImportDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003F96 RID: 16278 RVA: 0x0000944C File Offset: 0x0000844C
		public void remove_AfterXmlImport(WorkbookEvents_AfterXmlImportEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_AfterXmlImportDelegate != null && ((workbookEvents_SinkHelper.m_AfterXmlImportDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F97 RID: 16279 RVA: 0x0000954C File Offset: 0x0000854C
		public void add_BeforeXmlImport(WorkbookEvents_BeforeXmlImportEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_BeforeXmlImportDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003F98 RID: 16280 RVA: 0x000095DC File Offset: 0x000085DC
		public void remove_BeforeXmlImport(WorkbookEvents_BeforeXmlImportEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_BeforeXmlImportDelegate != null && ((workbookEvents_SinkHelper.m_BeforeXmlImportDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F99 RID: 16281 RVA: 0x000096DC File Offset: 0x000086DC
		public void add_Sync(WorkbookEvents_SyncEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SyncDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003F9A RID: 16282 RVA: 0x0000976C File Offset: 0x0000876C
		public void remove_Sync(WorkbookEvents_SyncEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SyncDelegate != null && ((workbookEvents_SinkHelper.m_SyncDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F9B RID: 16283 RVA: 0x0000986C File Offset: 0x0000886C
		public void add_PivotTableOpenConnection(WorkbookEvents_PivotTableOpenConnectionEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_PivotTableOpenConnectionDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003F9C RID: 16284 RVA: 0x000098FC File Offset: 0x000088FC
		public void remove_PivotTableOpenConnection(WorkbookEvents_PivotTableOpenConnectionEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_PivotTableOpenConnectionDelegate != null && ((workbookEvents_SinkHelper.m_PivotTableOpenConnectionDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F9D RID: 16285 RVA: 0x000099FC File Offset: 0x000089FC
		public void add_PivotTableCloseConnection(WorkbookEvents_PivotTableCloseConnectionEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_PivotTableCloseConnectionDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003F9E RID: 16286 RVA: 0x00009A8C File Offset: 0x00008A8C
		public void remove_PivotTableCloseConnection(WorkbookEvents_PivotTableCloseConnectionEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_PivotTableCloseConnectionDelegate != null && ((workbookEvents_SinkHelper.m_PivotTableCloseConnectionDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F9F RID: 16287 RVA: 0x00009B8C File Offset: 0x00008B8C
		public void add_SheetPivotTableUpdate(WorkbookEvents_SheetPivotTableUpdateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SheetPivotTableUpdateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FA0 RID: 16288 RVA: 0x00009C1C File Offset: 0x00008C1C
		public void remove_SheetPivotTableUpdate(WorkbookEvents_SheetPivotTableUpdateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SheetPivotTableUpdateDelegate != null && ((workbookEvents_SinkHelper.m_SheetPivotTableUpdateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FA1 RID: 16289 RVA: 0x00009D1C File Offset: 0x00008D1C
		public void add_SheetFollowHyperlink(WorkbookEvents_SheetFollowHyperlinkEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SheetFollowHyperlinkDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FA2 RID: 16290 RVA: 0x00009DAC File Offset: 0x00008DAC
		public void remove_SheetFollowHyperlink(WorkbookEvents_SheetFollowHyperlinkEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SheetFollowHyperlinkDelegate != null && ((workbookEvents_SinkHelper.m_SheetFollowHyperlinkDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FA3 RID: 16291 RVA: 0x00009EAC File Offset: 0x00008EAC
		public void add_SheetChange(WorkbookEvents_SheetChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SheetChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FA4 RID: 16292 RVA: 0x00009F3C File Offset: 0x00008F3C
		public void remove_SheetChange(WorkbookEvents_SheetChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SheetChangeDelegate != null && ((workbookEvents_SinkHelper.m_SheetChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FA5 RID: 16293 RVA: 0x0000A03C File Offset: 0x0000903C
		public void add_SheetCalculate(WorkbookEvents_SheetCalculateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SheetCalculateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FA6 RID: 16294 RVA: 0x0000A0CC File Offset: 0x000090CC
		public void remove_SheetCalculate(WorkbookEvents_SheetCalculateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SheetCalculateDelegate != null && ((workbookEvents_SinkHelper.m_SheetCalculateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FA7 RID: 16295 RVA: 0x0000A1CC File Offset: 0x000091CC
		public void add_SheetDeactivate(WorkbookEvents_SheetDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SheetDeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FA8 RID: 16296 RVA: 0x0000A25C File Offset: 0x0000925C
		public void remove_SheetDeactivate(WorkbookEvents_SheetDeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SheetDeactivateDelegate != null && ((workbookEvents_SinkHelper.m_SheetDeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FA9 RID: 16297 RVA: 0x0000A35C File Offset: 0x0000935C
		public void add_SheetActivate(WorkbookEvents_SheetActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SheetActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FAA RID: 16298 RVA: 0x0000A3EC File Offset: 0x000093EC
		public void remove_SheetActivate(WorkbookEvents_SheetActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SheetActivateDelegate != null && ((workbookEvents_SinkHelper.m_SheetActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FAB RID: 16299 RVA: 0x0000A4EC File Offset: 0x000094EC
		public void add_SheetBeforeRightClick(WorkbookEvents_SheetBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SheetBeforeRightClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FAC RID: 16300 RVA: 0x0000A57C File Offset: 0x0000957C
		public void remove_SheetBeforeRightClick(WorkbookEvents_SheetBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SheetBeforeRightClickDelegate != null && ((workbookEvents_SinkHelper.m_SheetBeforeRightClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FAD RID: 16301 RVA: 0x0000A67C File Offset: 0x0000967C
		public void add_SheetBeforeDoubleClick(WorkbookEvents_SheetBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SheetBeforeDoubleClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FAE RID: 16302 RVA: 0x0000A70C File Offset: 0x0000970C
		public void remove_SheetBeforeDoubleClick(WorkbookEvents_SheetBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SheetBeforeDoubleClickDelegate != null && ((workbookEvents_SinkHelper.m_SheetBeforeDoubleClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FAF RID: 16303 RVA: 0x0000A80C File Offset: 0x0000980C
		public void add_SheetSelectionChange(WorkbookEvents_SheetSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_SheetSelectionChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FB0 RID: 16304 RVA: 0x0000A89C File Offset: 0x0000989C
		public void remove_SheetSelectionChange(WorkbookEvents_SheetSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_SheetSelectionChangeDelegate != null && ((workbookEvents_SinkHelper.m_SheetSelectionChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FB1 RID: 16305 RVA: 0x0000A99C File Offset: 0x0000999C
		public void add_WindowDeactivate(WorkbookEvents_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_WindowDeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FB2 RID: 16306 RVA: 0x0000AA2C File Offset: 0x00009A2C
		public void remove_WindowDeactivate(WorkbookEvents_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_WindowDeactivateDelegate != null && ((workbookEvents_SinkHelper.m_WindowDeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FB3 RID: 16307 RVA: 0x0000AB2C File Offset: 0x00009B2C
		public void add_WindowActivate(WorkbookEvents_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_WindowActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FB4 RID: 16308 RVA: 0x0000ABBC File Offset: 0x00009BBC
		public void remove_WindowActivate(WorkbookEvents_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_WindowActivateDelegate != null && ((workbookEvents_SinkHelper.m_WindowActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FB5 RID: 16309 RVA: 0x0000ACBC File Offset: 0x00009CBC
		public void add_WindowResize(WorkbookEvents_WindowResizeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_WindowResizeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FB6 RID: 16310 RVA: 0x0000AD4C File Offset: 0x00009D4C
		public void remove_WindowResize(WorkbookEvents_WindowResizeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_WindowResizeDelegate != null && ((workbookEvents_SinkHelper.m_WindowResizeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FB7 RID: 16311 RVA: 0x0000AE4C File Offset: 0x00009E4C
		public void add_AddinUninstall(WorkbookEvents_AddinUninstallEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_AddinUninstallDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FB8 RID: 16312 RVA: 0x0000AEDC File Offset: 0x00009EDC
		public void remove_AddinUninstall(WorkbookEvents_AddinUninstallEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_AddinUninstallDelegate != null && ((workbookEvents_SinkHelper.m_AddinUninstallDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FB9 RID: 16313 RVA: 0x0000AFDC File Offset: 0x00009FDC
		public void add_AddinInstall(WorkbookEvents_AddinInstallEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_AddinInstallDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FBA RID: 16314 RVA: 0x0000B06C File Offset: 0x0000A06C
		public void remove_AddinInstall(WorkbookEvents_AddinInstallEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_AddinInstallDelegate != null && ((workbookEvents_SinkHelper.m_AddinInstallDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FBB RID: 16315 RVA: 0x0000B16C File Offset: 0x0000A16C
		public void add_NewSheet(WorkbookEvents_NewSheetEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_NewSheetDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FBC RID: 16316 RVA: 0x0000B1FC File Offset: 0x0000A1FC
		public void remove_NewSheet(WorkbookEvents_NewSheetEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_NewSheetDelegate != null && ((workbookEvents_SinkHelper.m_NewSheetDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FBD RID: 16317 RVA: 0x0000B2FC File Offset: 0x0000A2FC
		public void add_BeforePrint(WorkbookEvents_BeforePrintEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_BeforePrintDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FBE RID: 16318 RVA: 0x0000B38C File Offset: 0x0000A38C
		public void remove_BeforePrint(WorkbookEvents_BeforePrintEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_BeforePrintDelegate != null && ((workbookEvents_SinkHelper.m_BeforePrintDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FBF RID: 16319 RVA: 0x0000B48C File Offset: 0x0000A48C
		public void add_BeforeSave(WorkbookEvents_BeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_BeforeSaveDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FC0 RID: 16320 RVA: 0x0000B51C File Offset: 0x0000A51C
		public void remove_BeforeSave(WorkbookEvents_BeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_BeforeSaveDelegate != null && ((workbookEvents_SinkHelper.m_BeforeSaveDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FC1 RID: 16321 RVA: 0x0000B61C File Offset: 0x0000A61C
		public void add_BeforeClose(WorkbookEvents_BeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_BeforeCloseDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FC2 RID: 16322 RVA: 0x0000B6AC File Offset: 0x0000A6AC
		public void remove_BeforeClose(WorkbookEvents_BeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_BeforeCloseDelegate != null && ((workbookEvents_SinkHelper.m_BeforeCloseDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FC3 RID: 16323 RVA: 0x0000B7AC File Offset: 0x0000A7AC
		public void add_Deactivate(WorkbookEvents_DeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_DeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FC4 RID: 16324 RVA: 0x0000B83C File Offset: 0x0000A83C
		public void remove_Deactivate(WorkbookEvents_DeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_DeactivateDelegate != null && ((workbookEvents_SinkHelper.m_DeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FC5 RID: 16325 RVA: 0x0000B93C File Offset: 0x0000A93C
		public void add_Activate(WorkbookEvents_ActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_ActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FC6 RID: 16326 RVA: 0x0000B9CC File Offset: 0x0000A9CC
		public void remove_Activate(WorkbookEvents_ActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_ActivateDelegate != null && ((workbookEvents_SinkHelper.m_ActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FC7 RID: 16327 RVA: 0x0000BACC File Offset: 0x0000AACC
		public void add_Open(WorkbookEvents_OpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				WorkbookEvents_SinkHelper workbookEvents_SinkHelper = new WorkbookEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)workbookEvents_SinkHelper, out dwCookie);
				workbookEvents_SinkHelper.m_dwCookie = dwCookie;
				workbookEvents_SinkHelper.m_OpenDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)workbookEvents_SinkHelper);
			}
		}

		// Token: 0x06003FC8 RID: 16328 RVA: 0x0000BB5C File Offset: 0x0000AB5C
		public void remove_Open(WorkbookEvents_OpenEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					WorkbookEvents_SinkHelper workbookEvents_SinkHelper;
					for (;;)
					{
						workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (workbookEvents_SinkHelper.m_OpenDelegate != null && ((workbookEvents_SinkHelper.m_OpenDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FC9 RID: 16329 RVA: 0x0000BC5C File Offset: 0x0000AC5C
		public WorkbookEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x06003FCA RID: 16330 RVA: 0x0000BC84 File Offset: 0x0000AC84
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
								WorkbookEvents_SinkHelper workbookEvents_SinkHelper = (WorkbookEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(workbookEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003FCB RID: 16331 RVA: 0x0000BD48 File Offset: 0x0000AD48
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400072E RID: 1838
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x0400072F RID: 1839
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x04000730 RID: 1840
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
