using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000189 RID: 393
	// (Invoke) Token: 0x06001531 RID: 5425
	[TypeLibType(16)]
	[ComVisible(false)]
	public delegate void ApplicationEvents2_NewDocumentEventHandler([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);
}
