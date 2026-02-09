using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000055 RID: 85
	[Guid("CDDE3804-2064-11CF-867F-00AA005FF34A")]
	[DefaultMember("ItemAdded")]
	[TypeLibType(4240)]
	[InterfaceType(2)]
	[ComImport]
	public interface _dispReferences_Events
	{
		// Token: 0x060001C3 RID: 451
		[DispId(0)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ItemAdded([MarshalAs(UnmanagedType.Interface)] Reference Reference);

		// Token: 0x060001C4 RID: 452
		[DispId(1)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ItemRemoved([MarshalAs(UnmanagedType.Interface)] Reference Reference);
	}
}
