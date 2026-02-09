using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002CB RID: 715
	// (Invoke) Token: 0x06003B16 RID: 15126
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WorkbookAfterXmlImportEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [In] bool IsRefresh, [In] XlXmlImportResult Result);
}
