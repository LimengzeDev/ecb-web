using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x020001EB RID: 491
	[TypeLibType(4096)]
	[Guid("00020873-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface PivotTables
	{
		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x060023D9 RID: 9177
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x060023DA RID: 9178
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x060023DB RID: 9179
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x060023DC RID: 9180
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x060023DD RID: 9181
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotTable Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060023DE RID: 9182
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060023DF RID: 9183
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotTable Add([MarshalAs(UnmanagedType.Interface)] [In] PivotCache PivotCache, [MarshalAs(UnmanagedType.Struct)] [In] object TableDestination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DefaultVersion);
	}
}
