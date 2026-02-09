using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000316 RID: 790
	internal sealed class AppEvents_EventProvider : AppEvents_Event, IDisposable
	{
		// Token: 0x06003F09 RID: 16137 RVA: 0x00003FBC File Offset: 0x00002FBC
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				19,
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

		// Token: 0x06003F0A RID: 16138 RVA: 0x000040D0 File Offset: 0x000030D0
		public void add_WorkbookAfterXmlExport(AppEvents_WorkbookAfterXmlExportEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookAfterXmlExportDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F0B RID: 16139 RVA: 0x00004160 File Offset: 0x00003160
		public void remove_WorkbookAfterXmlExport(AppEvents_WorkbookAfterXmlExportEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookAfterXmlExportDelegate != null && ((appEvents_SinkHelper.m_WorkbookAfterXmlExportDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F0C RID: 16140 RVA: 0x00004260 File Offset: 0x00003260
		public void add_WorkbookBeforeXmlExport(AppEvents_WorkbookBeforeXmlExportEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookBeforeXmlExportDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F0D RID: 16141 RVA: 0x000042F0 File Offset: 0x000032F0
		public void remove_WorkbookBeforeXmlExport(AppEvents_WorkbookBeforeXmlExportEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookBeforeXmlExportDelegate != null && ((appEvents_SinkHelper.m_WorkbookBeforeXmlExportDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F0E RID: 16142 RVA: 0x000043F0 File Offset: 0x000033F0
		public void add_WorkbookAfterXmlImport(AppEvents_WorkbookAfterXmlImportEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookAfterXmlImportDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F0F RID: 16143 RVA: 0x00004480 File Offset: 0x00003480
		public void remove_WorkbookAfterXmlImport(AppEvents_WorkbookAfterXmlImportEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookAfterXmlImportDelegate != null && ((appEvents_SinkHelper.m_WorkbookAfterXmlImportDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F10 RID: 16144 RVA: 0x00004580 File Offset: 0x00003580
		public void add_WorkbookBeforeXmlImport(AppEvents_WorkbookBeforeXmlImportEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookBeforeXmlImportDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F11 RID: 16145 RVA: 0x00004610 File Offset: 0x00003610
		public void remove_WorkbookBeforeXmlImport(AppEvents_WorkbookBeforeXmlImportEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookBeforeXmlImportDelegate != null && ((appEvents_SinkHelper.m_WorkbookBeforeXmlImportDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F12 RID: 16146 RVA: 0x00004710 File Offset: 0x00003710
		public void add_WorkbookSync(AppEvents_WorkbookSyncEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookSyncDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F13 RID: 16147 RVA: 0x000047A0 File Offset: 0x000037A0
		public void remove_WorkbookSync(AppEvents_WorkbookSyncEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookSyncDelegate != null && ((appEvents_SinkHelper.m_WorkbookSyncDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F14 RID: 16148 RVA: 0x000048A0 File Offset: 0x000038A0
		public void add_WorkbookPivotTableOpenConnection(AppEvents_WorkbookPivotTableOpenConnectionEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookPivotTableOpenConnectionDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F15 RID: 16149 RVA: 0x00004930 File Offset: 0x00003930
		public void remove_WorkbookPivotTableOpenConnection(AppEvents_WorkbookPivotTableOpenConnectionEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookPivotTableOpenConnectionDelegate != null && ((appEvents_SinkHelper.m_WorkbookPivotTableOpenConnectionDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F16 RID: 16150 RVA: 0x00004A30 File Offset: 0x00003A30
		public void add_WorkbookPivotTableCloseConnection(AppEvents_WorkbookPivotTableCloseConnectionEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookPivotTableCloseConnectionDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F17 RID: 16151 RVA: 0x00004AC0 File Offset: 0x00003AC0
		public void remove_WorkbookPivotTableCloseConnection(AppEvents_WorkbookPivotTableCloseConnectionEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookPivotTableCloseConnectionDelegate != null && ((appEvents_SinkHelper.m_WorkbookPivotTableCloseConnectionDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F18 RID: 16152 RVA: 0x00004BC0 File Offset: 0x00003BC0
		public void add_SheetPivotTableUpdate(AppEvents_SheetPivotTableUpdateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_SheetPivotTableUpdateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F19 RID: 16153 RVA: 0x00004C50 File Offset: 0x00003C50
		public void remove_SheetPivotTableUpdate(AppEvents_SheetPivotTableUpdateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_SheetPivotTableUpdateDelegate != null && ((appEvents_SinkHelper.m_SheetPivotTableUpdateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F1A RID: 16154 RVA: 0x00004D50 File Offset: 0x00003D50
		public void add_SheetFollowHyperlink(AppEvents_SheetFollowHyperlinkEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_SheetFollowHyperlinkDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F1B RID: 16155 RVA: 0x00004DE0 File Offset: 0x00003DE0
		public void remove_SheetFollowHyperlink(AppEvents_SheetFollowHyperlinkEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_SheetFollowHyperlinkDelegate != null && ((appEvents_SinkHelper.m_SheetFollowHyperlinkDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F1C RID: 16156 RVA: 0x00004EE0 File Offset: 0x00003EE0
		public void add_WindowDeactivate(AppEvents_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WindowDeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F1D RID: 16157 RVA: 0x00004F70 File Offset: 0x00003F70
		public void remove_WindowDeactivate(AppEvents_WindowDeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WindowDeactivateDelegate != null && ((appEvents_SinkHelper.m_WindowDeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F1E RID: 16158 RVA: 0x00005070 File Offset: 0x00004070
		public void add_WindowActivate(AppEvents_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WindowActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F1F RID: 16159 RVA: 0x00005100 File Offset: 0x00004100
		public void remove_WindowActivate(AppEvents_WindowActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WindowActivateDelegate != null && ((appEvents_SinkHelper.m_WindowActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F20 RID: 16160 RVA: 0x00005200 File Offset: 0x00004200
		public void add_WindowResize(AppEvents_WindowResizeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WindowResizeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F21 RID: 16161 RVA: 0x00005290 File Offset: 0x00004290
		public void remove_WindowResize(AppEvents_WindowResizeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WindowResizeDelegate != null && ((appEvents_SinkHelper.m_WindowResizeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F22 RID: 16162 RVA: 0x00005390 File Offset: 0x00004390
		public void add_WorkbookAddinUninstall(AppEvents_WorkbookAddinUninstallEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookAddinUninstallDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F23 RID: 16163 RVA: 0x00005420 File Offset: 0x00004420
		public void remove_WorkbookAddinUninstall(AppEvents_WorkbookAddinUninstallEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookAddinUninstallDelegate != null && ((appEvents_SinkHelper.m_WorkbookAddinUninstallDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F24 RID: 16164 RVA: 0x00005520 File Offset: 0x00004520
		public void add_WorkbookAddinInstall(AppEvents_WorkbookAddinInstallEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookAddinInstallDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F25 RID: 16165 RVA: 0x000055B0 File Offset: 0x000045B0
		public void remove_WorkbookAddinInstall(AppEvents_WorkbookAddinInstallEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookAddinInstallDelegate != null && ((appEvents_SinkHelper.m_WorkbookAddinInstallDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F26 RID: 16166 RVA: 0x000056B0 File Offset: 0x000046B0
		public void add_WorkbookNewSheet(AppEvents_WorkbookNewSheetEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookNewSheetDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F27 RID: 16167 RVA: 0x00005740 File Offset: 0x00004740
		public void remove_WorkbookNewSheet(AppEvents_WorkbookNewSheetEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookNewSheetDelegate != null && ((appEvents_SinkHelper.m_WorkbookNewSheetDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F28 RID: 16168 RVA: 0x00005840 File Offset: 0x00004840
		public void add_WorkbookBeforePrint(AppEvents_WorkbookBeforePrintEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookBeforePrintDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F29 RID: 16169 RVA: 0x000058D0 File Offset: 0x000048D0
		public void remove_WorkbookBeforePrint(AppEvents_WorkbookBeforePrintEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookBeforePrintDelegate != null && ((appEvents_SinkHelper.m_WorkbookBeforePrintDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F2A RID: 16170 RVA: 0x000059D0 File Offset: 0x000049D0
		public void add_WorkbookBeforeSave(AppEvents_WorkbookBeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookBeforeSaveDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F2B RID: 16171 RVA: 0x00005A60 File Offset: 0x00004A60
		public void remove_WorkbookBeforeSave(AppEvents_WorkbookBeforeSaveEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookBeforeSaveDelegate != null && ((appEvents_SinkHelper.m_WorkbookBeforeSaveDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F2C RID: 16172 RVA: 0x00005B60 File Offset: 0x00004B60
		public void add_WorkbookBeforeClose(AppEvents_WorkbookBeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookBeforeCloseDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F2D RID: 16173 RVA: 0x00005BF0 File Offset: 0x00004BF0
		public void remove_WorkbookBeforeClose(AppEvents_WorkbookBeforeCloseEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookBeforeCloseDelegate != null && ((appEvents_SinkHelper.m_WorkbookBeforeCloseDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F2E RID: 16174 RVA: 0x00005CF0 File Offset: 0x00004CF0
		public void add_WorkbookDeactivate(AppEvents_WorkbookDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookDeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F2F RID: 16175 RVA: 0x00005D80 File Offset: 0x00004D80
		public void remove_WorkbookDeactivate(AppEvents_WorkbookDeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookDeactivateDelegate != null && ((appEvents_SinkHelper.m_WorkbookDeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F30 RID: 16176 RVA: 0x00005E80 File Offset: 0x00004E80
		public void add_WorkbookActivate(AppEvents_WorkbookActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F31 RID: 16177 RVA: 0x00005F10 File Offset: 0x00004F10
		public void remove_WorkbookActivate(AppEvents_WorkbookActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookActivateDelegate != null && ((appEvents_SinkHelper.m_WorkbookActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F32 RID: 16178 RVA: 0x00006010 File Offset: 0x00005010
		public void add_WorkbookOpen(AppEvents_WorkbookOpenEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_WorkbookOpenDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F33 RID: 16179 RVA: 0x000060A0 File Offset: 0x000050A0
		public void remove_WorkbookOpen(AppEvents_WorkbookOpenEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_WorkbookOpenDelegate != null && ((appEvents_SinkHelper.m_WorkbookOpenDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F34 RID: 16180 RVA: 0x000061A0 File Offset: 0x000051A0
		public void add_SheetChange(AppEvents_SheetChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_SheetChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F35 RID: 16181 RVA: 0x00006230 File Offset: 0x00005230
		public void remove_SheetChange(AppEvents_SheetChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_SheetChangeDelegate != null && ((appEvents_SinkHelper.m_SheetChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F36 RID: 16182 RVA: 0x00006330 File Offset: 0x00005330
		public void add_SheetCalculate(AppEvents_SheetCalculateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_SheetCalculateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F37 RID: 16183 RVA: 0x000063C0 File Offset: 0x000053C0
		public void remove_SheetCalculate(AppEvents_SheetCalculateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_SheetCalculateDelegate != null && ((appEvents_SinkHelper.m_SheetCalculateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F38 RID: 16184 RVA: 0x000064C0 File Offset: 0x000054C0
		public void add_SheetDeactivate(AppEvents_SheetDeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_SheetDeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F39 RID: 16185 RVA: 0x00006550 File Offset: 0x00005550
		public void remove_SheetDeactivate(AppEvents_SheetDeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_SheetDeactivateDelegate != null && ((appEvents_SinkHelper.m_SheetDeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F3A RID: 16186 RVA: 0x00006650 File Offset: 0x00005650
		public void add_SheetActivate(AppEvents_SheetActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_SheetActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F3B RID: 16187 RVA: 0x000066E0 File Offset: 0x000056E0
		public void remove_SheetActivate(AppEvents_SheetActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_SheetActivateDelegate != null && ((appEvents_SinkHelper.m_SheetActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F3C RID: 16188 RVA: 0x000067E0 File Offset: 0x000057E0
		public void add_SheetBeforeRightClick(AppEvents_SheetBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_SheetBeforeRightClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F3D RID: 16189 RVA: 0x00006870 File Offset: 0x00005870
		public void remove_SheetBeforeRightClick(AppEvents_SheetBeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_SheetBeforeRightClickDelegate != null && ((appEvents_SinkHelper.m_SheetBeforeRightClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F3E RID: 16190 RVA: 0x00006970 File Offset: 0x00005970
		public void add_SheetBeforeDoubleClick(AppEvents_SheetBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_SheetBeforeDoubleClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F3F RID: 16191 RVA: 0x00006A00 File Offset: 0x00005A00
		public void remove_SheetBeforeDoubleClick(AppEvents_SheetBeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_SheetBeforeDoubleClickDelegate != null && ((appEvents_SinkHelper.m_SheetBeforeDoubleClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F40 RID: 16192 RVA: 0x00006B00 File Offset: 0x00005B00
		public void add_SheetSelectionChange(AppEvents_SheetSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_SheetSelectionChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F41 RID: 16193 RVA: 0x00006B90 File Offset: 0x00005B90
		public void remove_SheetSelectionChange(AppEvents_SheetSelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_SheetSelectionChangeDelegate != null && ((appEvents_SinkHelper.m_SheetSelectionChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F42 RID: 16194 RVA: 0x00006C90 File Offset: 0x00005C90
		public void add_NewWorkbook(AppEvents_NewWorkbookEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				AppEvents_SinkHelper appEvents_SinkHelper = new AppEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)appEvents_SinkHelper, out dwCookie);
				appEvents_SinkHelper.m_dwCookie = dwCookie;
				appEvents_SinkHelper.m_NewWorkbookDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)appEvents_SinkHelper);
			}
		}

		// Token: 0x06003F43 RID: 16195 RVA: 0x00006D20 File Offset: 0x00005D20
		public void remove_NewWorkbook(AppEvents_NewWorkbookEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					AppEvents_SinkHelper appEvents_SinkHelper;
					for (;;)
					{
						appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (appEvents_SinkHelper.m_NewWorkbookDelegate != null && ((appEvents_SinkHelper.m_NewWorkbookDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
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
					this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F44 RID: 16196 RVA: 0x00006E20 File Offset: 0x00005E20
		public AppEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x06003F45 RID: 16197 RVA: 0x00006E48 File Offset: 0x00005E48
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
								AppEvents_SinkHelper appEvents_SinkHelper = (AppEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(appEvents_SinkHelper.m_dwCookie);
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

		// Token: 0x06003F46 RID: 16198 RVA: 0x00006F0C File Offset: 0x00005F0C
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x040006FD RID: 1789
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x040006FE RID: 1790
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x040006FF RID: 1791
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
