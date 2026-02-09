using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000011 RID: 17
	[InterfaceType(2)]
	[Guid("0002E103-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface _dispVBProjectsEvents
	{
		// Token: 0x0600004B RID: 75
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ItemAdded([MarshalAs(UnmanagedType.Interface)] [In] VBProject VBProject);

		// Token: 0x0600004C RID: 76
		[DispId(2)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ItemRemoved([MarshalAs(UnmanagedType.Interface)] [In] VBProject VBProject);

		// Token: 0x0600004D RID: 77
		[DispId(3)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ItemRenamed([MarshalAs(UnmanagedType.Interface)] [In] VBProject VBProject, [MarshalAs(UnmanagedType.BStr)] [In] string OldName);

		// Token: 0x0600004E RID: 78
		[DispId(4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ItemActivated([MarshalAs(UnmanagedType.Interface)] [In] VBProject VBProject);
	}
}
