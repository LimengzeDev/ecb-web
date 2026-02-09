using System;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000309 RID: 777
	// (Invoke) Token: 0x06003E74 RID: 15988
	[ComVisible(false)]
	[TypeLibType(16)]
	public delegate void WorkbookEvents_BeforeXmlExportEventHandler([MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [In] [Out] ref bool Cancel);
}
