using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x02000315 RID: 789
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class AppEvents_SinkHelper : AppEvents
	{
		// Token: 0x06003EEB RID: 16107 RVA: 0x00003884 File Offset: 0x00002884
		public void WorkbookAfterXmlExport(Workbook A_1, XmlMap A_2, string A_3, XlXmlExportResult A_4)
		{
			if (this.m_WorkbookAfterXmlExportDelegate != null)
			{
				this.m_WorkbookAfterXmlExportDelegate(A_1, A_2, A_3, A_4);
				return;
			}
		}

		// Token: 0x06003EEC RID: 16108 RVA: 0x000038C0 File Offset: 0x000028C0
		public void WorkbookBeforeXmlExport(Workbook A_1, XmlMap A_2, string A_3, ref bool A_4)
		{
			if (this.m_WorkbookBeforeXmlExportDelegate != null)
			{
				this.m_WorkbookBeforeXmlExportDelegate(A_1, A_2, A_3, ref A_4);
				return;
			}
		}

		// Token: 0x06003EED RID: 16109 RVA: 0x000038FC File Offset: 0x000028FC
		public void WorkbookAfterXmlImport(Workbook A_1, XmlMap A_2, bool A_3, XlXmlImportResult A_4)
		{
			if (this.m_WorkbookAfterXmlImportDelegate != null)
			{
				this.m_WorkbookAfterXmlImportDelegate(A_1, A_2, A_3, A_4);
				return;
			}
		}

		// Token: 0x06003EEE RID: 16110 RVA: 0x00003938 File Offset: 0x00002938
		public void WorkbookBeforeXmlImport(Workbook A_1, XmlMap A_2, string A_3, bool A_4, ref bool A_5)
		{
			if (this.m_WorkbookBeforeXmlImportDelegate != null)
			{
				this.m_WorkbookBeforeXmlImportDelegate(A_1, A_2, A_3, A_4, ref A_5);
				return;
			}
		}

		// Token: 0x06003EEF RID: 16111 RVA: 0x00003978 File Offset: 0x00002978
		public void WorkbookSync(Workbook A_1, MsoSyncEventType A_2)
		{
			if (this.m_WorkbookSyncDelegate != null)
			{
				this.m_WorkbookSyncDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06003EF0 RID: 16112 RVA: 0x000039AC File Offset: 0x000029AC
		public void WorkbookPivotTableOpenConnection(Workbook A_1, PivotTable A_2)
		{
			if (this.m_WorkbookPivotTableOpenConnectionDelegate != null)
			{
				this.m_WorkbookPivotTableOpenConnectionDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06003EF1 RID: 16113 RVA: 0x000039E0 File Offset: 0x000029E0
		public void WorkbookPivotTableCloseConnection(Workbook A_1, PivotTable A_2)
		{
			if (this.m_WorkbookPivotTableCloseConnectionDelegate != null)
			{
				this.m_WorkbookPivotTableCloseConnectionDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06003EF2 RID: 16114 RVA: 0x00003A14 File Offset: 0x00002A14
		public void SheetPivotTableUpdate(object A_1, PivotTable A_2)
		{
			if (this.m_SheetPivotTableUpdateDelegate != null)
			{
				this.m_SheetPivotTableUpdateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06003EF3 RID: 16115 RVA: 0x00003A48 File Offset: 0x00002A48
		public void SheetFollowHyperlink(object A_1, Hyperlink A_2)
		{
			if (this.m_SheetFollowHyperlinkDelegate != null)
			{
				this.m_SheetFollowHyperlinkDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06003EF4 RID: 16116 RVA: 0x00003A7C File Offset: 0x00002A7C
		public void WindowDeactivate(Workbook A_1, Window A_2)
		{
			if (this.m_WindowDeactivateDelegate != null)
			{
				this.m_WindowDeactivateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06003EF5 RID: 16117 RVA: 0x00003AB0 File Offset: 0x00002AB0
		public void WindowActivate(Workbook A_1, Window A_2)
		{
			if (this.m_WindowActivateDelegate != null)
			{
				this.m_WindowActivateDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06003EF6 RID: 16118 RVA: 0x00003AE4 File Offset: 0x00002AE4
		public void WindowResize(Workbook A_1, Window A_2)
		{
			if (this.m_WindowResizeDelegate != null)
			{
				this.m_WindowResizeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06003EF7 RID: 16119 RVA: 0x00003B18 File Offset: 0x00002B18
		public void WorkbookAddinUninstall(Workbook A_1)
		{
			if (this.m_WorkbookAddinUninstallDelegate != null)
			{
				this.m_WorkbookAddinUninstallDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003EF8 RID: 16120 RVA: 0x00003B48 File Offset: 0x00002B48
		public void WorkbookAddinInstall(Workbook A_1)
		{
			if (this.m_WorkbookAddinInstallDelegate != null)
			{
				this.m_WorkbookAddinInstallDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003EF9 RID: 16121 RVA: 0x00003B78 File Offset: 0x00002B78
		public void WorkbookNewSheet(Workbook A_1, object A_2)
		{
			if (this.m_WorkbookNewSheetDelegate != null)
			{
				this.m_WorkbookNewSheetDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06003EFA RID: 16122 RVA: 0x00003BAC File Offset: 0x00002BAC
		public void WorkbookBeforePrint(Workbook A_1, ref bool A_2)
		{
			if (this.m_WorkbookBeforePrintDelegate != null)
			{
				this.m_WorkbookBeforePrintDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06003EFB RID: 16123 RVA: 0x00003BE0 File Offset: 0x00002BE0
		public void WorkbookBeforeSave(Workbook A_1, bool A_2, ref bool A_3)
		{
			if (this.m_WorkbookBeforeSaveDelegate != null)
			{
				this.m_WorkbookBeforeSaveDelegate(A_1, A_2, ref A_3);
				return;
			}
		}

		// Token: 0x06003EFC RID: 16124 RVA: 0x00003C18 File Offset: 0x00002C18
		public void WorkbookBeforeClose(Workbook A_1, ref bool A_2)
		{
			if (this.m_WorkbookBeforeCloseDelegate != null)
			{
				this.m_WorkbookBeforeCloseDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x06003EFD RID: 16125 RVA: 0x00003C4C File Offset: 0x00002C4C
		public void WorkbookDeactivate(Workbook A_1)
		{
			if (this.m_WorkbookDeactivateDelegate != null)
			{
				this.m_WorkbookDeactivateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003EFE RID: 16126 RVA: 0x00003C7C File Offset: 0x00002C7C
		public void WorkbookActivate(Workbook A_1)
		{
			if (this.m_WorkbookActivateDelegate != null)
			{
				this.m_WorkbookActivateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003EFF RID: 16127 RVA: 0x00003CAC File Offset: 0x00002CAC
		public void WorkbookOpen(Workbook A_1)
		{
			if (this.m_WorkbookOpenDelegate != null)
			{
				this.m_WorkbookOpenDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003F00 RID: 16128 RVA: 0x00003CDC File Offset: 0x00002CDC
		public void SheetChange(object A_1, Range A_2)
		{
			if (this.m_SheetChangeDelegate != null)
			{
				this.m_SheetChangeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06003F01 RID: 16129 RVA: 0x00003D10 File Offset: 0x00002D10
		public void SheetCalculate(object A_1)
		{
			if (this.m_SheetCalculateDelegate != null)
			{
				this.m_SheetCalculateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003F02 RID: 16130 RVA: 0x00003D40 File Offset: 0x00002D40
		public void SheetDeactivate(object A_1)
		{
			if (this.m_SheetDeactivateDelegate != null)
			{
				this.m_SheetDeactivateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003F03 RID: 16131 RVA: 0x00003D70 File Offset: 0x00002D70
		public void SheetActivate(object A_1)
		{
			if (this.m_SheetActivateDelegate != null)
			{
				this.m_SheetActivateDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003F04 RID: 16132 RVA: 0x00003DA0 File Offset: 0x00002DA0
		public void SheetBeforeRightClick(object A_1, Range A_2, ref bool A_3)
		{
			if (this.m_SheetBeforeRightClickDelegate != null)
			{
				this.m_SheetBeforeRightClickDelegate(A_1, A_2, ref A_3);
				return;
			}
		}

		// Token: 0x06003F05 RID: 16133 RVA: 0x00003DD8 File Offset: 0x00002DD8
		public void SheetBeforeDoubleClick(object A_1, Range A_2, ref bool A_3)
		{
			if (this.m_SheetBeforeDoubleClickDelegate != null)
			{
				this.m_SheetBeforeDoubleClickDelegate(A_1, A_2, ref A_3);
				return;
			}
		}

		// Token: 0x06003F06 RID: 16134 RVA: 0x00003E10 File Offset: 0x00002E10
		public void SheetSelectionChange(object A_1, Range A_2)
		{
			if (this.m_SheetSelectionChangeDelegate != null)
			{
				this.m_SheetSelectionChangeDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x06003F07 RID: 16135 RVA: 0x00003E44 File Offset: 0x00002E44
		public void NewWorkbook(Workbook A_1)
		{
			if (this.m_NewWorkbookDelegate != null)
			{
				this.m_NewWorkbookDelegate(A_1);
				return;
			}
		}

		// Token: 0x06003F08 RID: 16136 RVA: 0x00003E74 File Offset: 0x00002E74
		internal AppEvents_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_WorkbookAfterXmlExportDelegate = null;
			this.m_WorkbookBeforeXmlExportDelegate = null;
			this.m_WorkbookAfterXmlImportDelegate = null;
			this.m_WorkbookBeforeXmlImportDelegate = null;
			this.m_WorkbookSyncDelegate = null;
			this.m_WorkbookPivotTableOpenConnectionDelegate = null;
			this.m_WorkbookPivotTableCloseConnectionDelegate = null;
			this.m_SheetPivotTableUpdateDelegate = null;
			this.m_SheetFollowHyperlinkDelegate = null;
			this.m_WindowDeactivateDelegate = null;
			this.m_WindowActivateDelegate = null;
			this.m_WindowResizeDelegate = null;
			this.m_WorkbookAddinUninstallDelegate = null;
			this.m_WorkbookAddinInstallDelegate = null;
			this.m_WorkbookNewSheetDelegate = null;
			this.m_WorkbookBeforePrintDelegate = null;
			this.m_WorkbookBeforeSaveDelegate = null;
			this.m_WorkbookBeforeCloseDelegate = null;
			this.m_WorkbookDeactivateDelegate = null;
			this.m_WorkbookActivateDelegate = null;
			this.m_WorkbookOpenDelegate = null;
			this.m_SheetChangeDelegate = null;
			this.m_SheetCalculateDelegate = null;
			this.m_SheetDeactivateDelegate = null;
			this.m_SheetActivateDelegate = null;
			this.m_SheetBeforeRightClickDelegate = null;
			this.m_SheetBeforeDoubleClickDelegate = null;
			this.m_SheetSelectionChangeDelegate = null;
			this.m_NewWorkbookDelegate = null;
		}

		// Token: 0x040006DF RID: 1759
		public AppEvents_WorkbookAfterXmlExportEventHandler m_WorkbookAfterXmlExportDelegate;

		// Token: 0x040006E0 RID: 1760
		public AppEvents_WorkbookBeforeXmlExportEventHandler m_WorkbookBeforeXmlExportDelegate;

		// Token: 0x040006E1 RID: 1761
		public AppEvents_WorkbookAfterXmlImportEventHandler m_WorkbookAfterXmlImportDelegate;

		// Token: 0x040006E2 RID: 1762
		public AppEvents_WorkbookBeforeXmlImportEventHandler m_WorkbookBeforeXmlImportDelegate;

		// Token: 0x040006E3 RID: 1763
		public AppEvents_WorkbookSyncEventHandler m_WorkbookSyncDelegate;

		// Token: 0x040006E4 RID: 1764
		public AppEvents_WorkbookPivotTableOpenConnectionEventHandler m_WorkbookPivotTableOpenConnectionDelegate;

		// Token: 0x040006E5 RID: 1765
		public AppEvents_WorkbookPivotTableCloseConnectionEventHandler m_WorkbookPivotTableCloseConnectionDelegate;

		// Token: 0x040006E6 RID: 1766
		public AppEvents_SheetPivotTableUpdateEventHandler m_SheetPivotTableUpdateDelegate;

		// Token: 0x040006E7 RID: 1767
		public AppEvents_SheetFollowHyperlinkEventHandler m_SheetFollowHyperlinkDelegate;

		// Token: 0x040006E8 RID: 1768
		public AppEvents_WindowDeactivateEventHandler m_WindowDeactivateDelegate;

		// Token: 0x040006E9 RID: 1769
		public AppEvents_WindowActivateEventHandler m_WindowActivateDelegate;

		// Token: 0x040006EA RID: 1770
		public AppEvents_WindowResizeEventHandler m_WindowResizeDelegate;

		// Token: 0x040006EB RID: 1771
		public AppEvents_WorkbookAddinUninstallEventHandler m_WorkbookAddinUninstallDelegate;

		// Token: 0x040006EC RID: 1772
		public AppEvents_WorkbookAddinInstallEventHandler m_WorkbookAddinInstallDelegate;

		// Token: 0x040006ED RID: 1773
		public AppEvents_WorkbookNewSheetEventHandler m_WorkbookNewSheetDelegate;

		// Token: 0x040006EE RID: 1774
		public AppEvents_WorkbookBeforePrintEventHandler m_WorkbookBeforePrintDelegate;

		// Token: 0x040006EF RID: 1775
		public AppEvents_WorkbookBeforeSaveEventHandler m_WorkbookBeforeSaveDelegate;

		// Token: 0x040006F0 RID: 1776
		public AppEvents_WorkbookBeforeCloseEventHandler m_WorkbookBeforeCloseDelegate;

		// Token: 0x040006F1 RID: 1777
		public AppEvents_WorkbookDeactivateEventHandler m_WorkbookDeactivateDelegate;

		// Token: 0x040006F2 RID: 1778
		public AppEvents_WorkbookActivateEventHandler m_WorkbookActivateDelegate;

		// Token: 0x040006F3 RID: 1779
		public AppEvents_WorkbookOpenEventHandler m_WorkbookOpenDelegate;

		// Token: 0x040006F4 RID: 1780
		public AppEvents_SheetChangeEventHandler m_SheetChangeDelegate;

		// Token: 0x040006F5 RID: 1781
		public AppEvents_SheetCalculateEventHandler m_SheetCalculateDelegate;

		// Token: 0x040006F6 RID: 1782
		public AppEvents_SheetDeactivateEventHandler m_SheetDeactivateDelegate;

		// Token: 0x040006F7 RID: 1783
		public AppEvents_SheetActivateEventHandler m_SheetActivateDelegate;

		// Token: 0x040006F8 RID: 1784
		public AppEvents_SheetBeforeRightClickEventHandler m_SheetBeforeRightClickDelegate;

		// Token: 0x040006F9 RID: 1785
		public AppEvents_SheetBeforeDoubleClickEventHandler m_SheetBeforeDoubleClickDelegate;

		// Token: 0x040006FA RID: 1786
		public AppEvents_SheetSelectionChangeEventHandler m_SheetSelectionChangeDelegate;

		// Token: 0x040006FB RID: 1787
		public AppEvents_NewWorkbookEventHandler m_NewWorkbookDelegate;

		// Token: 0x040006FC RID: 1788
		public int m_dwCookie;
	}
}
