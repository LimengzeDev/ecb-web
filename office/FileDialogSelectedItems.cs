using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000AA RID: 170
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("000C0363-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FileDialogSelectedItems : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x060006B5 RID: 1717
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x060006B6 RID: 1718
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x060006B7 RID: 1719
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060006B8 RID: 1720
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x060006B9 RID: 1721
		[DispId(1610809346)]
		int Count { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060006BA RID: 1722
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Item([In] int Index);
	}
}
