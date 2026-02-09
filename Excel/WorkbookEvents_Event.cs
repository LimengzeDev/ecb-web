using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002EE RID: 750
	[ComVisible(false)]
	[ComEventInterface(typeof(WorkbookEvents\u0000), typeof(WorkbookEvents_EventProvider\u0000))]
	[TypeLibType(16)]
	public interface WorkbookEvents_Event
	{
		// Token: 0x14000087 RID: 135
		// (add) Token: 0x06003E07 RID: 15879
		// (remove) Token: 0x06003E08 RID: 15880
		event WorkbookEvents_OpenEventHandler Open;

		// Token: 0x14000088 RID: 136
		// (add) Token: 0x06003E09 RID: 15881
		// (remove) Token: 0x06003E0A RID: 15882
		event WorkbookEvents_ActivateEventHandler Activate;

		// Token: 0x14000089 RID: 137
		// (add) Token: 0x06003E0B RID: 15883
		// (remove) Token: 0x06003E0C RID: 15884
		event WorkbookEvents_DeactivateEventHandler Deactivate;

		// Token: 0x1400008A RID: 138
		// (add) Token: 0x06003E0D RID: 15885
		// (remove) Token: 0x06003E0E RID: 15886
		event WorkbookEvents_BeforeCloseEventHandler BeforeClose;

		// Token: 0x1400008B RID: 139
		// (add) Token: 0x06003E0F RID: 15887
		// (remove) Token: 0x06003E10 RID: 15888
		event WorkbookEvents_BeforeSaveEventHandler BeforeSave;

		// Token: 0x1400008C RID: 140
		// (add) Token: 0x06003E11 RID: 15889
		// (remove) Token: 0x06003E12 RID: 15890
		event WorkbookEvents_BeforePrintEventHandler BeforePrint;

		// Token: 0x1400008D RID: 141
		// (add) Token: 0x06003E13 RID: 15891
		// (remove) Token: 0x06003E14 RID: 15892
		event WorkbookEvents_NewSheetEventHandler NewSheet;

		// Token: 0x1400008E RID: 142
		// (add) Token: 0x06003E15 RID: 15893
		// (remove) Token: 0x06003E16 RID: 15894
		event WorkbookEvents_AddinInstallEventHandler AddinInstall;

		// Token: 0x1400008F RID: 143
		// (add) Token: 0x06003E17 RID: 15895
		// (remove) Token: 0x06003E18 RID: 15896
		event WorkbookEvents_AddinUninstallEventHandler AddinUninstall;

		// Token: 0x14000090 RID: 144
		// (add) Token: 0x06003E19 RID: 15897
		// (remove) Token: 0x06003E1A RID: 15898
		event WorkbookEvents_WindowResizeEventHandler WindowResize;

		// Token: 0x14000091 RID: 145
		// (add) Token: 0x06003E1B RID: 15899
		// (remove) Token: 0x06003E1C RID: 15900
		event WorkbookEvents_WindowActivateEventHandler WindowActivate;

		// Token: 0x14000092 RID: 146
		// (add) Token: 0x06003E1D RID: 15901
		// (remove) Token: 0x06003E1E RID: 15902
		event WorkbookEvents_WindowDeactivateEventHandler WindowDeactivate;

		// Token: 0x14000093 RID: 147
		// (add) Token: 0x06003E1F RID: 15903
		// (remove) Token: 0x06003E20 RID: 15904
		event WorkbookEvents_SheetSelectionChangeEventHandler SheetSelectionChange;

		// Token: 0x14000094 RID: 148
		// (add) Token: 0x06003E21 RID: 15905
		// (remove) Token: 0x06003E22 RID: 15906
		event WorkbookEvents_SheetBeforeDoubleClickEventHandler SheetBeforeDoubleClick;

		// Token: 0x14000095 RID: 149
		// (add) Token: 0x06003E23 RID: 15907
		// (remove) Token: 0x06003E24 RID: 15908
		event WorkbookEvents_SheetBeforeRightClickEventHandler SheetBeforeRightClick;

		// Token: 0x14000096 RID: 150
		// (add) Token: 0x06003E25 RID: 15909
		// (remove) Token: 0x06003E26 RID: 15910
		event WorkbookEvents_SheetActivateEventHandler SheetActivate;

		// Token: 0x14000097 RID: 151
		// (add) Token: 0x06003E27 RID: 15911
		// (remove) Token: 0x06003E28 RID: 15912
		event WorkbookEvents_SheetDeactivateEventHandler SheetDeactivate;

		// Token: 0x14000098 RID: 152
		// (add) Token: 0x06003E29 RID: 15913
		// (remove) Token: 0x06003E2A RID: 15914
		event WorkbookEvents_SheetCalculateEventHandler SheetCalculate;

		// Token: 0x14000099 RID: 153
		// (add) Token: 0x06003E2B RID: 15915
		// (remove) Token: 0x06003E2C RID: 15916
		event WorkbookEvents_SheetChangeEventHandler SheetChange;

		// Token: 0x1400009A RID: 154
		// (add) Token: 0x06003E2D RID: 15917
		// (remove) Token: 0x06003E2E RID: 15918
		event WorkbookEvents_SheetFollowHyperlinkEventHandler SheetFollowHyperlink;

		// Token: 0x1400009B RID: 155
		// (add) Token: 0x06003E2F RID: 15919
		// (remove) Token: 0x06003E30 RID: 15920
		event WorkbookEvents_SheetPivotTableUpdateEventHandler SheetPivotTableUpdate;

		// Token: 0x1400009C RID: 156
		// (add) Token: 0x06003E31 RID: 15921
		// (remove) Token: 0x06003E32 RID: 15922
		event WorkbookEvents_PivotTableCloseConnectionEventHandler PivotTableCloseConnection;

		// Token: 0x1400009D RID: 157
		// (add) Token: 0x06003E33 RID: 15923
		// (remove) Token: 0x06003E34 RID: 15924
		event WorkbookEvents_PivotTableOpenConnectionEventHandler PivotTableOpenConnection;

		// Token: 0x1400009E RID: 158
		// (add) Token: 0x06003E35 RID: 15925
		// (remove) Token: 0x06003E36 RID: 15926
		event WorkbookEvents_SyncEventHandler Sync;

		// Token: 0x1400009F RID: 159
		// (add) Token: 0x06003E37 RID: 15927
		// (remove) Token: 0x06003E38 RID: 15928
		event WorkbookEvents_BeforeXmlImportEventHandler BeforeXmlImport;

		// Token: 0x140000A0 RID: 160
		// (add) Token: 0x06003E39 RID: 15929
		// (remove) Token: 0x06003E3A RID: 15930
		event WorkbookEvents_AfterXmlImportEventHandler AfterXmlImport;

		// Token: 0x140000A1 RID: 161
		// (add) Token: 0x06003E3B RID: 15931
		// (remove) Token: 0x06003E3C RID: 15932
		event WorkbookEvents_BeforeXmlExportEventHandler BeforeXmlExport;

		// Token: 0x140000A2 RID: 162
		// (add) Token: 0x06003E3D RID: 15933
		// (remove) Token: 0x06003E3E RID: 15934
		event WorkbookEvents_AfterXmlExportEventHandler AfterXmlExport;
	}
}
