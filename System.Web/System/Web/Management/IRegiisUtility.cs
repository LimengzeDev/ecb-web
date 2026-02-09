using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Web.Management
{
	// Token: 0x02000172 RID: 370
	[Guid("c84f668a-cc3f-11d7-b79e-505054503030")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IRegiisUtility
	{
		// Token: 0x0600148B RID: 5259
		void ProtectedConfigAction(long actionToPerform, [MarshalAs(UnmanagedType.LPWStr)] [In] string firstArgument, [MarshalAs(UnmanagedType.LPWStr)] [In] string secondArgument, [MarshalAs(UnmanagedType.LPWStr)] [In] string providerName, [MarshalAs(UnmanagedType.LPWStr)] [In] string appPath, [MarshalAs(UnmanagedType.LPWStr)] [In] string site, [MarshalAs(UnmanagedType.LPWStr)] [In] string cspOrLocation, int keySize, out IntPtr exception);

		// Token: 0x0600148C RID: 5260
		void RegisterSystemWebAssembly(int doReg, out IntPtr exception);

		// Token: 0x0600148D RID: 5261
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		void RegisterAsnetMmcAssembly(int doReg, [MarshalAs(UnmanagedType.LPWStr)] [In] string assemblyName, [MarshalAs(UnmanagedType.LPWStr)] [In] string binaryDirectory, out IntPtr exception);

		// Token: 0x0600148E RID: 5262
		void RemoveBrowserCaps(out IntPtr exception);
	}
}
