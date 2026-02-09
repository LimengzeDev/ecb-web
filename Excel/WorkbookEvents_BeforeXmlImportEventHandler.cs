using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000307 RID: 775
	// (Invoke) Token: 0x06003E70 RID: 15984
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_BeforeXmlImportEventHandler([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] bool IsRefresh, [In] [Out] ref bool Cancel);
}
