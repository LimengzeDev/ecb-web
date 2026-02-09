using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x020001C8 RID: 456
	[TypeLibType(4112)]
	[InterfaceType(2)]
	[Guid("00024413-0000-0000-C000-000000000046")]
	[ComImport]
	public interface AppEvents
	{
		// Token: 0x06001F6B RID: 8043
		[DispId(1565)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void NewWorkbook([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);

		// Token: 0x06001F6C RID: 8044
		[DispId(1558)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetSelectionChange([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);

		// Token: 0x06001F6D RID: 8045
		[DispId(1559)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetBeforeDoubleClick([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);

		// Token: 0x06001F6E RID: 8046
		[DispId(1560)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetBeforeRightClick([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);

		// Token: 0x06001F6F RID: 8047
		[DispId(1561)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetActivate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x06001F70 RID: 8048
		[DispId(1562)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetDeactivate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x06001F71 RID: 8049
		[DispId(1563)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetCalculate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x06001F72 RID: 8050
		[DispId(1564)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetChange([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);

		// Token: 0x06001F73 RID: 8051
		[DispId(1567)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookOpen([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);

		// Token: 0x06001F74 RID: 8052
		[DispId(1568)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookActivate([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);

		// Token: 0x06001F75 RID: 8053
		[DispId(1569)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookDeactivate([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);

		// Token: 0x06001F76 RID: 8054
		[DispId(1570)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookBeforeClose([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [In] [Out] ref bool Cancel);

		// Token: 0x06001F77 RID: 8055
		[DispId(1571)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookBeforeSave([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [In] bool SaveAsUI, [In] [Out] ref bool Cancel);

		// Token: 0x06001F78 RID: 8056
		[DispId(1572)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookBeforePrint([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [In] [Out] ref bool Cancel);

		// Token: 0x06001F79 RID: 8057
		[DispId(1573)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookNewSheet([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x06001F7A RID: 8058
		[DispId(1574)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookAddinInstall([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);

		// Token: 0x06001F7B RID: 8059
		[DispId(1575)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookAddinUninstall([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb);

		// Token: 0x06001F7C RID: 8060
		[DispId(1554)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowResize([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001F7D RID: 8061
		[DispId(1556)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowActivate([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001F7E RID: 8062
		[DispId(1557)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowDeactivate([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001F7F RID: 8063
		[DispId(1854)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetFollowHyperlink([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Hyperlink Target);

		// Token: 0x06001F80 RID: 8064
		[DispId(2157)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetPivotTableUpdate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);

		// Token: 0x06001F81 RID: 8065
		[DispId(2160)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookPivotTableCloseConnection([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);

		// Token: 0x06001F82 RID: 8066
		[DispId(2161)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookPivotTableOpenConnection([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);

		// Token: 0x06001F83 RID: 8067
		[DispId(2289)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookSync([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [In] MsoSyncEventType SyncEventType);

		// Token: 0x06001F84 RID: 8068
		[DispId(2290)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookBeforeXmlImport([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] bool IsRefresh, [In] [Out] ref bool Cancel);

		// Token: 0x06001F85 RID: 8069
		[DispId(2291)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookAfterXmlImport([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [In] bool IsRefresh, [In] XlXmlImportResult Result);

		// Token: 0x06001F86 RID: 8070
		[DispId(2292)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookBeforeXmlExport([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] [Out] ref bool Cancel);

		// Token: 0x06001F87 RID: 8071
		[DispId(2293)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WorkbookAfterXmlExport([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] XlXmlExportResult Result);
	}
}
