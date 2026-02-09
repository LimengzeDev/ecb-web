using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Vbe.Interop
{
	// Token: 0x02000052 RID: 82
	[Guid("0002E17A-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[DefaultMember("Item")]
	[ComImport]
	public interface _References : IEnumerable
	{
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060001B0 RID: 432
		[DispId(1610743808)]
		VBProject Parent { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060001B1 RID: 433
		[DispId(1610743809)]
		VBE VBE { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060001B2 RID: 434
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Reference Item([MarshalAs(UnmanagedType.Struct)] [In] object index);

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060001B3 RID: 435
		[DispId(1610743811)]
		int Count { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060001B4 RID: 436
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060001B5 RID: 437
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Reference AddFromGuid([MarshalAs(UnmanagedType.BStr)] [In] string Guid, [In] int Major, [In] int Minor);

		// Token: 0x060001B6 RID: 438
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Reference AddFromFile([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x060001B7 RID: 439
		[DispId(1610743815)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Interface)] [In] Reference Reference);
	}
}
