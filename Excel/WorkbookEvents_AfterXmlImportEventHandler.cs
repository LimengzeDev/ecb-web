using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000308 RID: 776
	// (Invoke) Token: 0x06003E72 RID: 15986
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_AfterXmlImportEventHandler([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [In] bool IsRefresh, [In] XlXmlImportResult Result);
}
