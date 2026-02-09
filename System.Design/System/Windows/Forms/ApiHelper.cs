using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x0200028C RID: 652
	internal static class ApiHelper
	{
		// Token: 0x060018E6 RID: 6374 RVA: 0x0008BB88 File Offset: 0x00089D88
		public static bool IsApiAvailable(string libName, string procName)
		{
			bool flag = false;
			if (!string.IsNullOrEmpty(libName) && !string.IsNullOrEmpty(procName))
			{
				Tuple<string, string> key = new Tuple<string, string>(libName, procName);
				if (ApiHelper.availableApis.TryGetValue(key, out flag))
				{
					return flag;
				}
				IntPtr intPtr = CommonUnsafeNativeMethods.LoadLibraryFromSystemPathIfAvailable(libName);
				if (intPtr != IntPtr.Zero)
				{
					IntPtr procAddress = CommonUnsafeNativeMethods.GetProcAddress(new HandleRef(flag, intPtr), procName);
					if (procAddress != IntPtr.Zero)
					{
						flag = true;
					}
				}
				CommonUnsafeNativeMethods.FreeLibrary(new HandleRef(flag, intPtr));
				ApiHelper.availableApis[key] = flag;
			}
			return flag;
		}

		// Token: 0x0400154D RID: 5453
		private static ConcurrentDictionary<Tuple<string, string>, bool> availableApis = new ConcurrentDictionary<Tuple<string, string>, bool>();
	}
}
