using System;
using System.Runtime.InteropServices;

namespace System.Web.Hosting
{
	// Token: 0x020007DA RID: 2010
	[Guid("9d98b251-453e-44f6-9cec-8b5aed970129")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IProcessHostIdleAndHealthCheck
	{
		// Token: 0x0600603E RID: 24638
		[return: MarshalAs(UnmanagedType.Bool)]
		bool IsIdle();

		// Token: 0x0600603F RID: 24639
		void Ping(IProcessPingCallback callback);
	}
}
