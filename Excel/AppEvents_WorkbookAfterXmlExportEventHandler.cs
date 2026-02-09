using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020002CD RID: 717
	// (Invoke) Token: 0x06003B1A RID: 15130
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void AppEvents_WorkbookAfterXmlExportEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Workbook Wb, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] XlXmlExportResult Result);
}
