using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002CA RID: 714
	// (Invoke) Token: 0x06003B14 RID: 15124
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WorkbookBeforeXmlImportEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] bool IsRefresh, [In] [Out] ref bool Cancel);
}
