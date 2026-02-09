using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x020000F2 RID: 242
	[TypeLibType(4112)]
	[Guid("00024412-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IWorkbookEvents
	{
		// Token: 0x0600071B RID: 1819
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open();

		// Token: 0x0600071C RID: 1820
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x0600071D RID: 1821
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Deactivate();

		// Token: 0x0600071E RID: 1822
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeforeClose([In] [Out] ref bool Cancel);

		// Token: 0x0600071F RID: 1823
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeforeSave([In] bool SaveAsUI, [In] [Out] ref bool Cancel);

		// Token: 0x06000720 RID: 1824
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeforePrint([In] [Out] ref bool Cancel);

		// Token: 0x06000721 RID: 1825
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NewSheet([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x06000722 RID: 1826
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddinInstall();

		// Token: 0x06000723 RID: 1827
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddinUninstall();

		// Token: 0x06000724 RID: 1828
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowResize([MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06000725 RID: 1829
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowActivate([MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06000726 RID: 1830
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowDeactivate([MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06000727 RID: 1831
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SheetSelectionChange([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);

		// Token: 0x06000728 RID: 1832
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SheetBeforeDoubleClick([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);

		// Token: 0x06000729 RID: 1833
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SheetBeforeRightClick([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);

		// Token: 0x0600072A RID: 1834
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SheetActivate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x0600072B RID: 1835
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SheetDeactivate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x0600072C RID: 1836
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SheetCalculate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x0600072D RID: 1837
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SheetChange([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);

		// Token: 0x0600072E RID: 1838
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SheetFollowHyperlink([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Hyperlink Target);

		// Token: 0x0600072F RID: 1839
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SheetPivotTableUpdate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);

		// Token: 0x06000730 RID: 1840
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PivotTableCloseConnection([MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);

		// Token: 0x06000731 RID: 1841
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PivotTableOpenConnection([MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);

		// Token: 0x06000732 RID: 1842
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Sync([In] MsoSyncEventType SyncEventType);

		// Token: 0x06000733 RID: 1843
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeforeXmlImport([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] bool IsRefresh, [In] [Out] ref bool Cancel);

		// Token: 0x06000734 RID: 1844
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AfterXmlImport([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [In] bool IsRefresh, [In] XlXmlImportResult Result);

		// Token: 0x06000735 RID: 1845
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeforeXmlExport([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] [Out] ref bool Cancel);

		// Token: 0x06000736 RID: 1846
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AfterXmlExport([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] XlXmlExportResult Result);
	}
}
