using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001C4 RID: 452
	// (Invoke) Token: 0x0600160B RID: 5643
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents4_EPostageInsertExEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] int cpDeliveryAddrStart, [In] int cpDeliveryAddrEnd, [In] int cpReturnAddrStart, [In] int cpReturnAddrEnd, [In] int xaWidth, [In] int yaHeight, [MarshalAs(UnmanagedType.BStr)] [In] string bstrPrinterName, [MarshalAs(UnmanagedType.BStr)] [In] string bstrPaperFeed, [In] bool fPrint, [In] [Out] ref bool fCancel);
}
