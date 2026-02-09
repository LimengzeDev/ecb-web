using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002B0 RID: 688
	[ComEventInterface(typeof(AppEvents\u0000), typeof(AppEvents_EventProvider\u0000))]
	[TypeLibType(16)]
	[ComVisible(false)]
	public interface AppEvents_Event
	{
		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06003AA7 RID: 15015
		// (remove) Token: 0x06003AA8 RID: 15016
		event AppEvents_NewWorkbookEventHandler NewWorkbook;

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06003AA9 RID: 15017
		// (remove) Token: 0x06003AAA RID: 15018
		event AppEvents_SheetSelectionChangeEventHandler SheetSelectionChange;

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x06003AAB RID: 15019
		// (remove) Token: 0x06003AAC RID: 15020
		event AppEvents_SheetBeforeDoubleClickEventHandler SheetBeforeDoubleClick;

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06003AAD RID: 15021
		// (remove) Token: 0x06003AAE RID: 15022
		event AppEvents_SheetBeforeRightClickEventHandler SheetBeforeRightClick;

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x06003AAF RID: 15023
		// (remove) Token: 0x06003AB0 RID: 15024
		event AppEvents_SheetActivateEventHandler SheetActivate;

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x06003AB1 RID: 15025
		// (remove) Token: 0x06003AB2 RID: 15026
		event AppEvents_SheetDeactivateEventHandler SheetDeactivate;

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x06003AB3 RID: 15027
		// (remove) Token: 0x06003AB4 RID: 15028
		event AppEvents_SheetCalculateEventHandler SheetCalculate;

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x06003AB5 RID: 15029
		// (remove) Token: 0x06003AB6 RID: 15030
		event AppEvents_SheetChangeEventHandler SheetChange;

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06003AB7 RID: 15031
		// (remove) Token: 0x06003AB8 RID: 15032
		event AppEvents_WorkbookOpenEventHandler WorkbookOpen;

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x06003AB9 RID: 15033
		// (remove) Token: 0x06003ABA RID: 15034
		event AppEvents_WorkbookActivateEventHandler WorkbookActivate;

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x06003ABB RID: 15035
		// (remove) Token: 0x06003ABC RID: 15036
		event AppEvents_WorkbookDeactivateEventHandler WorkbookDeactivate;

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06003ABD RID: 15037
		// (remove) Token: 0x06003ABE RID: 15038
		event AppEvents_WorkbookBeforeCloseEventHandler WorkbookBeforeClose;

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x06003ABF RID: 15039
		// (remove) Token: 0x06003AC0 RID: 15040
		event AppEvents_WorkbookBeforeSaveEventHandler WorkbookBeforeSave;

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06003AC1 RID: 15041
		// (remove) Token: 0x06003AC2 RID: 15042
		event AppEvents_WorkbookBeforePrintEventHandler WorkbookBeforePrint;

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x06003AC3 RID: 15043
		// (remove) Token: 0x06003AC4 RID: 15044
		event AppEvents_WorkbookNewSheetEventHandler WorkbookNewSheet;

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x06003AC5 RID: 15045
		// (remove) Token: 0x06003AC6 RID: 15046
		event AppEvents_WorkbookAddinInstallEventHandler WorkbookAddinInstall;

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x06003AC7 RID: 15047
		// (remove) Token: 0x06003AC8 RID: 15048
		event AppEvents_WorkbookAddinUninstallEventHandler WorkbookAddinUninstall;

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x06003AC9 RID: 15049
		// (remove) Token: 0x06003ACA RID: 15050
		event AppEvents_WindowResizeEventHandler WindowResize;

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x06003ACB RID: 15051
		// (remove) Token: 0x06003ACC RID: 15052
		event AppEvents_WindowActivateEventHandler WindowActivate;

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x06003ACD RID: 15053
		// (remove) Token: 0x06003ACE RID: 15054
		event AppEvents_WindowDeactivateEventHandler WindowDeactivate;

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x06003ACF RID: 15055
		// (remove) Token: 0x06003AD0 RID: 15056
		event AppEvents_SheetFollowHyperlinkEventHandler SheetFollowHyperlink;

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x06003AD1 RID: 15057
		// (remove) Token: 0x06003AD2 RID: 15058
		event AppEvents_SheetPivotTableUpdateEventHandler SheetPivotTableUpdate;

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x06003AD3 RID: 15059
		// (remove) Token: 0x06003AD4 RID: 15060
		event AppEvents_WorkbookPivotTableCloseConnectionEventHandler WorkbookPivotTableCloseConnection;

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x06003AD5 RID: 15061
		// (remove) Token: 0x06003AD6 RID: 15062
		event AppEvents_WorkbookPivotTableOpenConnectionEventHandler WorkbookPivotTableOpenConnection;

		// Token: 0x1400003A RID: 58
		// (add) Token: 0x06003AD7 RID: 15063
		// (remove) Token: 0x06003AD8 RID: 15064
		event AppEvents_WorkbookSyncEventHandler WorkbookSync;

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x06003AD9 RID: 15065
		// (remove) Token: 0x06003ADA RID: 15066
		event AppEvents_WorkbookBeforeXmlImportEventHandler WorkbookBeforeXmlImport;

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x06003ADB RID: 15067
		// (remove) Token: 0x06003ADC RID: 15068
		event AppEvents_WorkbookAfterXmlImportEventHandler WorkbookAfterXmlImport;

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x06003ADD RID: 15069
		// (remove) Token: 0x06003ADE RID: 15070
		event AppEvents_WorkbookBeforeXmlExportEventHandler WorkbookBeforeXmlExport;

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x06003ADF RID: 15071
		// (remove) Token: 0x06003AE0 RID: 15072
		event AppEvents_WorkbookAfterXmlExportEventHandler WorkbookAfterXmlExport;
	}
}
