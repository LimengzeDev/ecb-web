using System;
using System.Security;
using System.Security.Permissions;
using Microsoft.Win32;

namespace System.Runtime.InteropServices
{
	// Token: 0x020003DB RID: 987
	[ComVisible(true)]
	public class StandardOleMarshalObject : MarshalByRefObject, UnsafeNativeMethods.IMarshal
	{
		// Token: 0x060025EE RID: 9710 RVA: 0x000B0077 File Offset: 0x000AE277
		protected StandardOleMarshalObject()
		{
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x000B0080 File Offset: 0x000AE280
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		private IntPtr GetStdMarshaler(ref Guid riid, int dwDestContext, int mshlflags)
		{
			IntPtr zero = IntPtr.Zero;
			IntPtr iunknownForObject = Marshal.GetIUnknownForObject(this);
			if (iunknownForObject != IntPtr.Zero)
			{
				try
				{
					if (UnsafeNativeMethods.CoGetStandardMarshal(ref riid, iunknownForObject, dwDestContext, IntPtr.Zero, mshlflags, out zero) == 0)
					{
						return zero;
					}
				}
				finally
				{
					Marshal.Release(iunknownForObject);
				}
			}
			throw new InvalidOperationException(SR.GetString("StandardOleMarshalObjectGetMarshalerFailed", new object[]
			{
				riid.ToString()
			}));
		}

		// Token: 0x060025F0 RID: 9712 RVA: 0x000B0100 File Offset: 0x000AE300
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		int UnsafeNativeMethods.IMarshal.GetUnmarshalClass(ref Guid riid, IntPtr pv, int dwDestContext, IntPtr pvDestContext, int mshlflags, out Guid pCid)
		{
			pCid = StandardOleMarshalObject.CLSID_StdMarshal;
			return 0;
		}

		// Token: 0x060025F1 RID: 9713 RVA: 0x000B0110 File Offset: 0x000AE310
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		unsafe int UnsafeNativeMethods.IMarshal.GetMarshalSizeMax(ref Guid riid, IntPtr pv, int dwDestContext, IntPtr pvDestContext, int mshlflags, out int pSize)
		{
			IntPtr stdMarshaler = this.GetStdMarshaler(ref riid, dwDestContext, mshlflags);
			int result;
			try
			{
				IntPtr intPtr = *(IntPtr*)stdMarshaler.ToPointer();
				IntPtr ptr = *(IntPtr*)((byte*)intPtr.ToPointer() + (IntPtr)4 * (IntPtr)sizeof(IntPtr));
				StandardOleMarshalObject.GetMarshalSizeMax_Delegate getMarshalSizeMax_Delegate = (StandardOleMarshalObject.GetMarshalSizeMax_Delegate)Marshal.GetDelegateForFunctionPointer(ptr, typeof(StandardOleMarshalObject.GetMarshalSizeMax_Delegate));
				result = getMarshalSizeMax_Delegate(stdMarshaler, ref riid, pv, dwDestContext, pvDestContext, mshlflags, out pSize);
			}
			finally
			{
				Marshal.Release(stdMarshaler);
			}
			return result;
		}

		// Token: 0x060025F2 RID: 9714 RVA: 0x000B0188 File Offset: 0x000AE388
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		unsafe int UnsafeNativeMethods.IMarshal.MarshalInterface(IntPtr pStm, ref Guid riid, IntPtr pv, int dwDestContext, IntPtr pvDestContext, int mshlflags)
		{
			IntPtr stdMarshaler = this.GetStdMarshaler(ref riid, dwDestContext, mshlflags);
			int result;
			try
			{
				IntPtr intPtr = *(IntPtr*)stdMarshaler.ToPointer();
				IntPtr ptr = *(IntPtr*)((byte*)intPtr.ToPointer() + (IntPtr)5 * (IntPtr)sizeof(IntPtr));
				StandardOleMarshalObject.MarshalInterface_Delegate marshalInterface_Delegate = (StandardOleMarshalObject.MarshalInterface_Delegate)Marshal.GetDelegateForFunctionPointer(ptr, typeof(StandardOleMarshalObject.MarshalInterface_Delegate));
				result = marshalInterface_Delegate(stdMarshaler, pStm, ref riid, pv, dwDestContext, pvDestContext, mshlflags);
			}
			finally
			{
				Marshal.Release(stdMarshaler);
			}
			return result;
		}

		// Token: 0x060025F3 RID: 9715 RVA: 0x000B0204 File Offset: 0x000AE404
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		int UnsafeNativeMethods.IMarshal.UnmarshalInterface(IntPtr pStm, ref Guid riid, out IntPtr ppv)
		{
			ppv = IntPtr.Zero;
			return -2147467263;
		}

		// Token: 0x060025F4 RID: 9716 RVA: 0x000B0212 File Offset: 0x000AE412
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		int UnsafeNativeMethods.IMarshal.ReleaseMarshalData(IntPtr pStm)
		{
			return -2147467263;
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x000B0219 File Offset: 0x000AE419
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		int UnsafeNativeMethods.IMarshal.DisconnectObject(int dwReserved)
		{
			return -2147467263;
		}

		// Token: 0x04002066 RID: 8294
		private static readonly Guid CLSID_StdMarshal = new Guid("00000017-0000-0000-c000-000000000046");

		// Token: 0x0200080E RID: 2062
		// (Invoke) Token: 0x060044CC RID: 17612
		[SuppressUnmanagedCodeSecurity]
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		private delegate int GetMarshalSizeMax_Delegate(IntPtr _this, ref Guid riid, IntPtr pv, int dwDestContext, IntPtr pvDestContext, int mshlflags, out int pSize);

		// Token: 0x0200080F RID: 2063
		// (Invoke) Token: 0x060044D0 RID: 17616
		[SuppressUnmanagedCodeSecurity]
		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		private delegate int MarshalInterface_Delegate(IntPtr _this, IntPtr pStm, ref Guid riid, IntPtr pv, int dwDestContext, IntPtr pvDestContext, int mshlflags);
	}
}
