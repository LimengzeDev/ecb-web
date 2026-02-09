using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Web
{
	// Token: 0x020000FD RID: 253
	internal class StringResourceManager
	{
		// Token: 0x06000F45 RID: 3909 RVA: 0x000031C1 File Offset: 0x000013C1
		private StringResourceManager()
		{
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x0002BD94 File Offset: 0x00029F94
		internal unsafe static string ResourceToString(IntPtr pv, int offset, int size)
		{
			return new string((sbyte*)((void*)pv), offset, size, Encoding.UTF8);
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x0002BDA8 File Offset: 0x00029FA8
		internal static SafeStringResource ReadSafeStringResource(Type t)
		{
			if (HttpRuntime.CodegenDirInternal != null)
			{
				InternalSecurityPermissions.PathDiscovery(HttpRuntime.CodegenDirInternal).Assert();
			}
			string fullyQualifiedName = t.Module.FullyQualifiedName;
			IntPtr intPtr = UnsafeNativeMethods.GetModuleHandle(fullyQualifiedName);
			if (intPtr == IntPtr.Zero)
			{
				intPtr = Marshal.GetHINSTANCE(t.Module);
				if (intPtr == IntPtr.Zero)
				{
					throw new HttpException(SR.GetString("Resource_problem", new object[]
					{
						"GetModuleHandle",
						HttpException.HResultFromLastError(Marshal.GetLastWin32Error()).ToString(CultureInfo.InvariantCulture)
					}));
				}
			}
			IntPtr intPtr2 = UnsafeNativeMethods.FindResource(intPtr, (IntPtr)101, (IntPtr)3771);
			if (intPtr2 == IntPtr.Zero)
			{
				throw new HttpException(SR.GetString("Resource_problem", new object[]
				{
					"FindResource",
					HttpException.HResultFromLastError(Marshal.GetLastWin32Error()).ToString(CultureInfo.InvariantCulture)
				}));
			}
			int num = UnsafeNativeMethods.SizeofResource(intPtr, intPtr2);
			IntPtr intPtr3 = UnsafeNativeMethods.LoadResource(intPtr, intPtr2);
			if (intPtr3 == IntPtr.Zero)
			{
				throw new HttpException(SR.GetString("Resource_problem", new object[]
				{
					"LoadResource",
					HttpException.HResultFromLastError(Marshal.GetLastWin32Error()).ToString(CultureInfo.InvariantCulture)
				}));
			}
			IntPtr intPtr4 = UnsafeNativeMethods.LockResource(intPtr3);
			if (intPtr4 == IntPtr.Zero)
			{
				throw new HttpException(SR.GetString("Resource_problem", new object[]
				{
					"LockResource",
					HttpException.HResultFromLastError(Marshal.GetLastWin32Error()).ToString(CultureInfo.InvariantCulture)
				}));
			}
			if (!UnsafeNativeMethods.IsValidResource(intPtr, intPtr4, num))
			{
				throw new InvalidOperationException();
			}
			return new SafeStringResource(intPtr4, num);
		}

		// Token: 0x040005D6 RID: 1494
		internal const int RESOURCE_TYPE = 3771;

		// Token: 0x040005D7 RID: 1495
		internal const int RESOURCE_ID = 101;
	}
}
