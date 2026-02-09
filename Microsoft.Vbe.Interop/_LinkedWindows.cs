using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x0200000C RID: 12
	[DefaultMember("Item")]
	[TypeLibType(4160)]
	[Guid("0002E16C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _LinkedWindows : IEnumerable
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600003A RID: 58
		[DispId(1)]
		VBE VBE { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600003B RID: 59
		[DispId(2)]
		Window Parent { [TypeLibFunc(64)] [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600003C RID: 60
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600003D RID: 61
		[DispId(201)]
		int Count { [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600003E RID: 62
		[DispId(-4)]
		[TypeLibFunc(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x0600003F RID: 63
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Interface)] [In] Window Window);

		// Token: 0x06000040 RID: 64
		[DispId(203)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] Window Window);
	}
}
