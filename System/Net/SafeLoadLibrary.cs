using System;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x020001F4 RID: 500
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeLoadLibrary : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06001302 RID: 4866 RVA: 0x00064114 File Offset: 0x00062314
		static SafeLoadLibrary()
		{
			try
			{
				IntPtr moduleHandleW = UnsafeNclNativeMethods.SafeNetHandles.GetModuleHandleW("kernel32.dll");
				if (moduleHandleW != IntPtr.Zero && UnsafeNclNativeMethods.GetProcAddress(moduleHandleW, "AddDllDirectory") != IntPtr.Zero)
				{
					SafeLoadLibrary._flags = 2048U;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x00064180 File Offset: 0x00062380
		private SafeLoadLibrary() : base(true)
		{
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x00064189 File Offset: 0x00062389
		private SafeLoadLibrary(bool ownsHandle) : base(ownsHandle)
		{
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x00064194 File Offset: 0x00062394
		public static SafeLoadLibrary LoadLibraryEx(string library)
		{
			SafeLoadLibrary safeLoadLibrary = UnsafeNclNativeMethods.SafeNetHandles.LoadLibraryExW(library, null, SafeLoadLibrary._flags);
			if (safeLoadLibrary.IsInvalid)
			{
				safeLoadLibrary.SetHandleAsInvalid();
			}
			return safeLoadLibrary;
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x000641C0 File Offset: 0x000623C0
		public bool HasFunction(string functionName)
		{
			IntPtr procAddress = UnsafeNclNativeMethods.GetProcAddress(this, functionName);
			return procAddress != IntPtr.Zero;
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x000641E0 File Offset: 0x000623E0
		protected override bool ReleaseHandle()
		{
			return UnsafeNclNativeMethods.SafeNetHandles.FreeLibrary(this.handle);
		}

		// Token: 0x04001526 RID: 5414
		private const string KERNEL32 = "kernel32.dll";

		// Token: 0x04001527 RID: 5415
		private const string AddDllDirectory = "AddDllDirectory";

		// Token: 0x04001528 RID: 5416
		private const uint LOAD_LIBRARY_SEARCH_SYSTEM32 = 2048U;

		// Token: 0x04001529 RID: 5417
		public static readonly SafeLoadLibrary Zero = new SafeLoadLibrary(false);

		// Token: 0x0400152A RID: 5418
		private static uint _flags = 0U;
	}
}
