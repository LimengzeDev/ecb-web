using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Web
{
	// Token: 0x020000F1 RID: 241
	[ComVisible(false)]
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeNativeMethods
	{
		// Token: 0x06000E7D RID: 3709 RVA: 0x000031C1 File Offset: 0x000013C1
		private SafeNativeMethods()
		{
		}

		// Token: 0x06000E7E RID: 3710
		[DllImport("kernel32.dll")]
		internal static extern int GetCurrentProcessId();

		// Token: 0x06000E7F RID: 3711
		[DllImport("kernel32.dll")]
		internal static extern int GetCurrentThreadId();

		// Token: 0x06000E80 RID: 3712
		[DllImport("kernel32.dll")]
		internal static extern bool QueryPerformanceCounter([In] [Out] ref long lpPerformanceCount);

		// Token: 0x06000E81 RID: 3713
		[DllImport("kernel32.dll")]
		internal static extern bool QueryPerformanceFrequency([In] [Out] ref long lpFrequency);
	}
}
