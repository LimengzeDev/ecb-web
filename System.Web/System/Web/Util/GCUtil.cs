using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Web.Util
{
	// Token: 0x020001E2 RID: 482
	[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
	internal static class GCUtil
	{
		// Token: 0x060017C2 RID: 6082 RVA: 0x0004A7A0 File Offset: 0x000489A0
		public static IntPtr RootObject(object obj)
		{
			if (obj == null)
			{
				return IntPtr.Zero;
			}
			return (IntPtr)GCHandle.Alloc(obj);
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x0004A7B8 File Offset: 0x000489B8
		public static object UnrootObject(IntPtr pointer)
		{
			if (pointer != IntPtr.Zero)
			{
				GCHandle gchandle = (GCHandle)pointer;
				if (gchandle.IsAllocated)
				{
					object target = gchandle.Target;
					gchandle.Free();
					return target;
				}
			}
			return null;
		}
	}
}
