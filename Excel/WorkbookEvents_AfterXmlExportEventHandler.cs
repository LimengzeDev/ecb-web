using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x0200030A RID: 778
	// (Invoke) Token: 0x06003E76 RID: 15990
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_AfterXmlExportEventHandler([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] XlXmlExportResult Result);
}
