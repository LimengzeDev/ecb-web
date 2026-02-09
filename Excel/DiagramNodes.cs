using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Excel
{
	// Token: 0x0200000D RID: 13
	[Guid("000C036E-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface DiagramNodes : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060000D9 RID: 217
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060000DA RID: 218
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060000DB RID: 219
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060000DC RID: 220
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060000DD RID: 221
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAll();

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060000DE RID: 222
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060000DF RID: 223
		[DispId(101)]
		int Count { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
