using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x020001DD RID: 477
	[InterfaceType(2)]
	[Guid("00024412-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface WorkbookEvents
	{
		// Token: 0x0600220F RID: 8719
		[DispId(1923)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Open();

		// Token: 0x06002210 RID: 8720
		[DispId(304)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x06002211 RID: 8721
		[DispId(1530)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Deactivate();

		// Token: 0x06002212 RID: 8722
		[DispId(1546)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforeClose([In] [Out] ref bool Cancel);

		// Token: 0x06002213 RID: 8723
		[DispId(1547)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforeSave([In] bool SaveAsUI, [In] [Out] ref bool Cancel);

		// Token: 0x06002214 RID: 8724
		[DispId(1549)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforePrint([In] [Out] ref bool Cancel);

		// Token: 0x06002215 RID: 8725
		[DispId(1550)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void NewSheet([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x06002216 RID: 8726
		[DispId(1552)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AddinInstall();

		// Token: 0x06002217 RID: 8727
		[DispId(1553)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AddinUninstall();

		// Token: 0x06002218 RID: 8728
		[DispId(1554)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowResize([MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06002219 RID: 8729
		[DispId(1556)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowActivate([MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x0600221A RID: 8730
		[DispId(1557)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowDeactivate([MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x0600221B RID: 8731
		[DispId(1558)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetSelectionChange([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);

		// Token: 0x0600221C RID: 8732
		[DispId(1559)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetBeforeDoubleClick([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);

		// Token: 0x0600221D RID: 8733
		[DispId(1560)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetBeforeRightClick([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);

		// Token: 0x0600221E RID: 8734
		[DispId(1561)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetActivate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x0600221F RID: 8735
		[DispId(1562)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetDeactivate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x06002220 RID: 8736
		[DispId(1563)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetCalculate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh);

		// Token: 0x06002221 RID: 8737
		[DispId(1564)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetChange([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Range Target);

		// Token: 0x06002222 RID: 8738
		[DispId(1854)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetFollowHyperlink([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] Hyperlink Target);

		// Token: 0x06002223 RID: 8739
		[DispId(2157)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SheetPivotTableUpdate([MarshalAs(UnmanagedType.IDispatch)] [In] object Sh, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);

		// Token: 0x06002224 RID: 8740
		[DispId(2158)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PivotTableCloseConnection([MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);

		// Token: 0x06002225 RID: 8741
		[DispId(2159)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PivotTableOpenConnection([MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);

		// Token: 0x06002226 RID: 8742
		[DispId(2266)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Sync([In] MsoSyncEventType SyncEventType);

		// Token: 0x06002227 RID: 8743
		[DispId(2283)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforeXmlImport([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] bool IsRefresh, [In] [Out] ref bool Cancel);

		// Token: 0x06002228 RID: 8744
		[DispId(2285)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AfterXmlImport([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [In] bool IsRefresh, [In] XlXmlImportResult Result);

		// Token: 0x06002229 RID: 8745
		[DispId(2287)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforeXmlExport([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] [Out] ref bool Cancel);

		// Token: 0x0600222A RID: 8746
		[DispId(2288)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AfterXmlExport([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] XlXmlExportResult Result);
	}
}
