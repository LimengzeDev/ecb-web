using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Excel
{
	// Token: 0x02000291 RID: 657
	[TypeLibType(4096)]
	[Guid("00024468-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface PivotItemList
	{
		// Token: 0x17001BE5 RID: 7141
		// (get) Token: 0x0600378B RID: 14219
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001BE6 RID: 7142
		// (get) Token: 0x0600378C RID: 14220
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001BE7 RID: 7143
		// (get) Token: 0x0600378D RID: 14221
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001BE8 RID: 7144
		// (get) Token: 0x0600378E RID: 14222
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600378F RID: 14223
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotItem Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x17001BE9 RID: 7145
		[DispId(0)]
		[IndexerName("_Default")]
		PivotItem this[[MarshalAs(UnmanagedType.Struct)] [In] object Field]
		{
			[DispId(0)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06003791 RID: 14225
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
