using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000AC RID: 172
	[DefaultMember("Item")]
	[Guid("000C0365-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface FileDialogFilters : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x060006C0 RID: 1728
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x060006C1 RID: 1729
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x060006C2 RID: 1730
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060006C3 RID: 1731
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x060006C4 RID: 1732
		[DispId(1610809346)]
		int Count { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060006C5 RID: 1733
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FileDialogFilter Item([In] int Index);

		// Token: 0x060006C6 RID: 1734
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object filter);

		// Token: 0x060006C7 RID: 1735
		[DispId(1610809349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();

		// Token: 0x060006C8 RID: 1736
		[DispId(1610809350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		FileDialogFilter Add([MarshalAs(UnmanagedType.BStr)] [In] string Description, [MarshalAs(UnmanagedType.BStr)] [In] string Extensions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position);
	}
}
