using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002CC RID: 716
	// (Invoke) Token: 0x06003B18 RID: 15128
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void AppEvents_WorkbookBeforeXmlExportEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] [Out] ref bool Cancel);
}
