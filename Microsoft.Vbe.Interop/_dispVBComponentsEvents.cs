using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000013 RID: 19
	[TypeLibType(4096)]
	[Guid("0002E116-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface _dispVBComponentsEvents
	{
		// Token: 0x0600004F RID: 79
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ItemAdded([MarshalAs(UnmanagedType.Interface)] [In] VBComponent VBComponent);

		// Token: 0x06000050 RID: 80
		[DispId(2)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ItemRemoved([MarshalAs(UnmanagedType.Interface)] [In] VBComponent VBComponent);

		// Token: 0x06000051 RID: 81
		[DispId(3)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ItemRenamed([MarshalAs(UnmanagedType.Interface)] [In] VBComponent VBComponent, [MarshalAs(UnmanagedType.BStr)] [In] string OldName);

		// Token: 0x06000052 RID: 82
		[DispId(4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ItemSelected([MarshalAs(UnmanagedType.Interface)] [In] VBComponent VBComponent);

		// Token: 0x06000053 RID: 83
		[DispId(5)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ItemActivated([MarshalAs(UnmanagedType.Interface)] [In] VBComponent VBComponent);

		// Token: 0x06000054 RID: 84
		[DispId(6)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ItemReloaded([MarshalAs(UnmanagedType.Interface)] [In] VBComponent VBComponent);
	}
}
