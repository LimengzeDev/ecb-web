using System;
using System.Runtime.InteropServices;

namespace System.Web
{
	// Token: 0x02000071 RID: 113
	// (Invoke) Token: 0x0600069B RID: 1691
	internal delegate void NativeFileChangeNotification(FileAction action, [MarshalAs(UnmanagedType.LPWStr)] [In] string fileName, long ticks);
}
