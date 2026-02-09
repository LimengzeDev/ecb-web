using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000319 RID: 793
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class WorkbookEvents_SinkHelper : WorkbookEvents
	{
		// Token: 0x06003F73 RID: 16243 RVA: 0x000088D8 File Offset: 0x000078D8
		public void AfterXmlExport(XmlMap A_1, string A_2, XlXmlExportResult A_3)
		{
			if (this.m_AfterXmlExportDelegate != null)
			{
				this.m_AfterXmlExportDelegate(A_1, A_2, A_3);
				return;
			}
		}

		// Token: 0x06003F74 RID: 16244 RVA: 0x00008910 File Offset: 0x00007910
		public void BeforeXmlExport(XmlMap A_1, string A_2, ref bool A_3)
		{
			if (this.m_BeforeXmlExportDelegate != null)
			{
				this.m_BeforeXmlExportDelegate(A_1, A_2, ref A_3);
				return;
			}
		}

		// Token: 0x06003F75 RID: 16245 RVA: 0x00008948 File Offset: 0x00007948
		public void AfterXmlImport(XmlMap A_1, bool A_2, XlXmlImportResult A_3)
		{
			if (this.m_AfterXmlImportDelegate != null)
			{
				this.m_AfterXmlImportDelegate(A_1, A_2, A_3);
				return;
			}
		}

		// Token: 0x06003F76 RID: 16246 RVA: 0x00008980 File Offset: 0x00007980
		public void BeforeXmlImport(XmlMap A_1, string A_2, bool A_3, ref bool A_4)
		{
			if (this.m_BeforeXmlImportDelegate != null)
			{
				this.m_BeforeXmlImportDelegate(A_1, A_2, A_3, ref A_4);
				return;
			}
		}

		// Token: 0x06003F77 RID: 16247 RVA: 0x000089BC File Offset: 0x000079BC
		public void Sync(MsoSyncEventType A_1)
		{
			if (this.m_SyncDelegate != null)
			{
				this.m_SyncDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003F78 RID: 16248 RVA: 0x000089EC File Offset: 0x000079EC
		public void PivotTableOpenConnection(PivotTable A_1)
		{
			if (this.m_PivotTableOpenConnectionDelegate != null)
			{
				this.m_PivotTableOpenConnectionDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003F79 RID: 16249 RVA: 0x00008A1C File Offset: 0x00007A1C
		public void PivotTableCloseConnection(PivotTable A_1)
		{
			if (this.m_PivotTableCloseConnectionDelegate != null)
			{
				this.m_PivotTableCloseConnectionDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003F7A RID: 16250 RVA: 0x00008A4C File Offset: 0x00007A4C
		public void SheetPivotTableUpdate(object A_1, PivotTable A_2)
		{
			if (this.m_SheetPivotTableUpdateDelegate != null)
			{
				this.m_SheetPivotTableUpdateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06003F7B RID: 16251 RVA: 0x00008A80 File Offset: 0x00007A80
		public void SheetFollowHyperlink(object A_1, Hyperlink A_2)
		{
			if (this.m_SheetFollowHyperlinkDelegate != null)
			{
				this.m_SheetFollowHyperlinkDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06003F7C RID: 16252 RVA: 0x00008AB4 File Offset: 0x00007AB4
		public void SheetChange(object A_1, Range A_2)
		{
			if (this.m_SheetChangeDelegate != null)
			{
				this.m_SheetChangeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06003F7D RID: 16253 RVA: 0x00008AE8 File Offset: 0x00007AE8
		public void SheetCalculate(object A_1)
		{
			if (this.m_SheetCalculateDelegate != null)
			{
				this.m_SheetCalculateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003F7E RID: 16254 RVA: 0x00008B18 File Offset: 0x00007B18
		public void SheetDeactivate(object A_1)
		{
			if (this.m_SheetDeactivateDelegate != null)
			{
				this.m_SheetDeactivateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003F7F RID: 16255 RVA: 0x00008B48 File Offset: 0x00007B48
		public void SheetActivate(object A_1)
		{
			if (this.m_SheetActivateDelegate != null)
			{
				this.m_SheetActivateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003F80 RID: 16256 RVA: 0x00008B78 File Offset: 0x00007B78
		public void SheetBeforeRightClick(object A_1, Range A_2, ref bool A_3)
		{
			if (this.m_SheetBeforeRightClickDelegate != null)
			{
				this.m_SheetBeforeRightClickDelegate(A_1, A_2, ref A_3);
				return;
			}
		}

		// Token: 0x06003F81 RID: 16257 RVA: 0x00008BB0 File Offset: 0x00007BB0
		public void SheetBeforeDoubleClick(object A_1, Range A_2, ref bool A_3)
		{
			if (this.m_SheetBeforeDoubleClickDelegate != null)
			{
				this.m_SheetBeforeDoubleClickDelegate(A_1, A_2, ref A_3);
				return;
			}
		}

		// Token: 0x06003F82 RID: 16258 RVA: 0x00008BE8 File Offset: 0x00007BE8
		public void SheetSelectionChange(object A_1, Range A_2)
		{
			if (this.m_SheetSelectionChangeDelegate != null)
			{
				this.m_SheetSelectionChangeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06003F83 RID: 16259 RVA: 0x00008C1C File Offset: 0x00007C1C
		public void WindowDeactivate(Window A_1)
		{
			if (this.m_WindowDeactivateDelegate != null)
			{
				this.m_WindowDeactivateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003F84 RID: 16260 RVA: 0x00008C4C File Offset: 0x00007C4C
		public void WindowActivate(Window A_1)
		{
			if (this.m_WindowActivateDelegate != null)
			{
				this.m_WindowActivateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003F85 RID: 16261 RVA: 0x00008C7C File Offset: 0x00007C7C
		public void WindowResize(Window A_1)
		{
			if (this.m_WindowResizeDelegate != null)
			{
				this.m_WindowResizeDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003F86 RID: 16262 RVA: 0x00008CAC File Offset: 0x00007CAC
		public void AddinUninstall()
		{
			if (this.m_AddinUninstallDelegate != null)
			{
				this.m_AddinUninstallDelegate();
				return;
			}
		}

		// Token: 0x06003F87 RID: 16263 RVA: 0x00008CD8 File Offset: 0x00007CD8
		public void AddinInstall()
		{
			if (this.m_AddinInstallDelegate != null)
			{
				this.m_AddinInstallDelegate();
				return;
			}
		}

		// Token: 0x06003F88 RID: 16264 RVA: 0x00008D04 File Offset: 0x00007D04
		public void NewSheet(object A_1)
		{
			if (this.m_NewSheetDelegate != null)
			{
				this.m_NewSheetDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003F89 RID: 16265 RVA: 0x00008D34 File Offset: 0x00007D34
		public void BeforePrint(ref bool A_1)
		{
			if (this.m_BeforePrintDelegate != null)
			{
				this.m_BeforePrintDelegate(ref A_1);
				return;
			}
		}

		// Token: 0x06003F8A RID: 16266 RVA: 0x00008D64 File Offset: 0x00007D64
		public void BeforeSave(bool A_1, ref bool A_2)
		{
			if (this.m_BeforeSaveDelegate != null)
			{
				this.m_BeforeSaveDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06003F8B RID: 16267 RVA: 0x00008D98 File Offset: 0x00007D98
		public void BeforeClose(ref bool A_1)
		{
			if (this.m_BeforeCloseDelegate != null)
			{
				this.m_BeforeCloseDelegate(ref A_1);
				return;
			}
		}

		// Token: 0x06003F8C RID: 16268 RVA: 0x00008DC8 File Offset: 0x00007DC8
		public void Deactivate()
		{
			if (this.m_DeactivateDelegate != null)
			{
				this.m_DeactivateDelegate();
				return;
			}
		}

		// Token: 0x06003F8D RID: 16269 RVA: 0x00008DF4 File Offset: 0x00007DF4
		public void Activate()
		{
			if (this.m_ActivateDelegate != null)
			{
				this.m_ActivateDelegate();
				return;
			}
		}

		// Token: 0x06003F8E RID: 16270 RVA: 0x00008E20 File Offset: 0x00007E20
		public void Open()
		{
			if (this.m_OpenDelegate != null)
			{
				this.m_OpenDelegate();
				return;
			}
		}

		// Token: 0x06003F8F RID: 16271 RVA: 0x00008E4C File Offset: 0x00007E4C
		internal WorkbookEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_AfterXmlExportDelegate = null;
			this.m_BeforeXmlExportDelegate = null;
			this.m_AfterXmlImportDelegate = null;
			this.m_BeforeXmlImportDelegate = null;
			this.m_SyncDelegate = null;
			this.m_PivotTableOpenConnectionDelegate = null;
			this.m_PivotTableCloseConnectionDelegate = null;
			this.m_SheetPivotTableUpdateDelegate = null;
			this.m_SheetFollowHyperlinkDelegate = null;
			this.m_SheetChangeDelegate = null;
			this.m_SheetCalculateDelegate = null;
			this.m_SheetDeactivateDelegate = null;
			this.m_SheetActivateDelegate = null;
			this.m_SheetBeforeRightClickDelegate = null;
			this.m_SheetBeforeDoubleClickDelegate = null;
			this.m_SheetSelectionChangeDelegate = null;
			this.m_WindowDeactivateDelegate = null;
			this.m_WindowActivateDelegate = null;
			this.m_WindowResizeDelegate = null;
			this.m_AddinUninstallDelegate = null;
			this.m_AddinInstallDelegate = null;
			this.m_NewSheetDelegate = null;
			this.m_BeforePrintDelegate = null;
			this.m_BeforeSaveDelegate = null;
			this.m_BeforeCloseDelegate = null;
			this.m_DeactivateDelegate = null;
			this.m_ActivateDelegate = null;
			this.m_OpenDelegate = null;
		}

		// Token: 0x04000711 RID: 1809
		public WorkbookEvents_AfterXmlExportEventHandler m_AfterXmlExportDelegate;

		// Token: 0x04000712 RID: 1810
		public WorkbookEvents_BeforeXmlExportEventHandler m_BeforeXmlExportDelegate;

		// Token: 0x04000713 RID: 1811
		public WorkbookEvents_AfterXmlImportEventHandler m_AfterXmlImportDelegate;

		// Token: 0x04000714 RID: 1812
		public WorkbookEvents_BeforeXmlImportEventHandler m_BeforeXmlImportDelegate;

		// Token: 0x04000715 RID: 1813
		public WorkbookEvents_SyncEventHandler m_SyncDelegate;

		// Token: 0x04000716 RID: 1814
		public WorkbookEvents_PivotTableOpenConnectionEventHandler m_PivotTableOpenConnectionDelegate;

		// Token: 0x04000717 RID: 1815
		public WorkbookEvents_PivotTableCloseConnectionEventHandler m_PivotTableCloseConnectionDelegate;

		// Token: 0x04000718 RID: 1816
		public WorkbookEvents_SheetPivotTableUpdateEventHandler m_SheetPivotTableUpdateDelegate;

		// Token: 0x04000719 RID: 1817
		public WorkbookEvents_SheetFollowHyperlinkEventHandler m_SheetFollowHyperlinkDelegate;

		// Token: 0x0400071A RID: 1818
		public WorkbookEvents_SheetChangeEventHandler m_SheetChangeDelegate;

		// Token: 0x0400071B RID: 1819
		public WorkbookEvents_SheetCalculateEventHandler m_SheetCalculateDelegate;

		// Token: 0x0400071C RID: 1820
		public WorkbookEvents_SheetDeactivateEventHandler m_SheetDeactivateDelegate;

		// Token: 0x0400071D RID: 1821
		public WorkbookEvents_SheetActivateEventHandler m_SheetActivateDelegate;

		// Token: 0x0400071E RID: 1822
		public WorkbookEvents_SheetBeforeRightClickEventHandler m_SheetBeforeRightClickDelegate;

		// Token: 0x0400071F RID: 1823
		public WorkbookEvents_SheetBeforeDoubleClickEventHandler m_SheetBeforeDoubleClickDelegate;

		// Token: 0x04000720 RID: 1824
		public WorkbookEvents_SheetSelectionChangeEventHandler m_SheetSelectionChangeDelegate;

		// Token: 0x04000721 RID: 1825
		public WorkbookEvents_WindowDeactivateEventHandler m_WindowDeactivateDelegate;

		// Token: 0x04000722 RID: 1826
		public WorkbookEvents_WindowActivateEventHandler m_WindowActivateDelegate;

		// Token: 0x04000723 RID: 1827
		public WorkbookEvents_WindowResizeEventHandler m_WindowResizeDelegate;

		// Token: 0x04000724 RID: 1828
		public WorkbookEvents_AddinUninstallEventHandler m_AddinUninstallDelegate;

		// Token: 0x04000725 RID: 1829
		public WorkbookEvents_AddinInstallEventHandler m_AddinInstallDelegate;

		// Token: 0x04000726 RID: 1830
		public WorkbookEvents_NewSheetEventHandler m_NewSheetDelegate;

		// Token: 0x04000727 RID: 1831
		public WorkbookEvents_BeforePrintEventHandler m_BeforePrintDelegate;

		// Token: 0x04000728 RID: 1832
		public WorkbookEvents_BeforeSaveEventHandler m_BeforeSaveDelegate;

		// Token: 0x04000729 RID: 1833
		public WorkbookEvents_BeforeCloseEventHandler m_BeforeCloseDelegate;

		// Token: 0x0400072A RID: 1834
		public WorkbookEvents_DeactivateEventHandler m_DeactivateDelegate;

		// Token: 0x0400072B RID: 1835
		public WorkbookEvents_ActivateEventHandler m_ActivateDelegate;

		// Token: 0x0400072C RID: 1836
		public WorkbookEvents_OpenEventHandler m_OpenDelegate;

		// Token: 0x0400072D RID: 1837
		public int m_dwCookie;
	}
}
